using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using SharpDX.DirectInput;

namespace FFBuddy.FfbLogger
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("FFBuddy FFB Logger - Phase 2\n");

            var logPath = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(logPath);
            var logFile = Path.Combine(logPath, $"ffb_{DateTime.Now:yyyyMMdd_HHmmss}.log");

            using var writer = new StreamWriter(logFile) { AutoFlush = true };

            void Log(string s)
            {
                var line = $"[{DateTime.Now:HH:mm:ss}] {s}";
                Console.WriteLine(line);
                writer.WriteLine(line);
            }

            var directInput = new DirectInput();
            var devices = directInput.GetDevices(DeviceClass.GameControl, DeviceEnumerationFlags.AllDevices);

            if (devices.Count == 0)
            {
                Log("No game controllers found via DirectInput.");
                return;
            }

            var joysticks = new List<Joystick>();

            foreach (var dev in devices)
            {
                Log("----------------------------------------");
                Log($"Instance Name: {dev.InstanceName}");
                Log($"Product Name : {dev.ProductName ?? "(unknown)"}");
                Log($"Product GUID : {dev.ProductGuid}");
                Log($"Instance GUID: {dev.InstanceGuid}");
                Log($"Flags        : {dev.Flags}");

                try
                {
                    var joystick = new Joystick(directInput, dev.InstanceGuid);
                    joysticks.Add(joystick);

                    var caps = joystick.Capabilities;
                    Log($"Axes         : {caps.AxeCount}");
                    Log($"Buttons      : {caps.ButtonCount}");
                    Log($"POVs         : {caps.PovCount}");
                    Log($"FFB Support  : {caps.ForceFeedbackSupport}");

                    try
                    {
                        var effects = joystick.GetEffects();
                        Log($"Effect types : {effects.Length}");
                        foreach (var eff in effects)
                            Log($" - {eff.Name}");
                    }
                    catch { }

                    joystick.Properties.BufferSize = 128;
                    joystick.Acquire();
                }
                catch (Exception ex)
                {
                    Log($"Could not open device: {ex.Message}");
                }
            }

            // Initialize optional vJoy integration (requires vJoyInterfaceWrap.dll from the vJoy SDK)
            var vjoy = new VJoyIntegration(Console.Out);
            vjoy.StartListening();

            Log("Starting polling loop; press ESC to stop.");

            var previousStates = new Dictionary<Guid, JoystickState>();

            while (true)
            {
                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape)
                    break;

                foreach (var js in joysticks.ToList())
                {
                    try
                    {
                        js.Poll();
                        var state = js.GetCurrentState();
                        var id = js.Properties.InterfacePath != null ? js.Properties.InterfacePath.GetHashCode() : js.Information.InstanceGuid;

                        if (!previousStates.TryGetValue(js.Information.InstanceGuid, out var prev))
                        {
                            previousStates[js.Information.InstanceGuid] = state;
                            Log($"Initial state for {js.Information.InstanceName}");
                            continue;
                        }

                        // Compare axes and buttons for changes
                        var axesChanged = false;
                        var axisValues = state.Axis;
                        var prevAxes = prev.Axis;
                        if (axisValues != null && prevAxes != null)
                        {
                            for (int i = 0; i < Math.Min(axisValues.Length, prevAxes.Length); i++)
                            {
                                if (axisValues[i] != prevAxes[i])
                                {
                                    Log($"{js.Information.InstanceName} Axis[{i}] changed: {prevAxes[i]} -> {axisValues[i]}");
                                    axesChanged = true;
                                }
                            }
                        }

                        var buttons = state.Buttons ?? Array.Empty<bool>();
                        var prevButtons = prev.Buttons ?? Array.Empty<bool>();
                        for (int i = 0; i < Math.Min(buttons.Length, prevButtons.Length); i++)
                        {
                            if (buttons[i] != prevButtons[i])
                                Log($"{js.Information.InstanceName} Button[{i}] {(buttons[i] ? "Pressed" : "Released")}");
                        }

                        previousStates[js.Information.InstanceGuid] = state;
                    }
                    catch (SharpDX.SharpDXException)
                    {
                        // Device lost or removed; attempt reacquire
                        try { js.Acquire(); } catch { }
                    }
                    catch (Exception ex)
                    {
                        Log($"Error polling {js.Information.InstanceName}: {ex.Message}");
                    }
                }

                Thread.Sleep(100);
            }

            Log("Shutting down polling loop and releasing devices.");

            foreach (var js in joysticks)
            {
                try
                {
                    js.Unacquire();
                    js.Dispose();
                }
                catch { }
            }

            Log($"Logs written to: {logFile}");
        }
    }
}
