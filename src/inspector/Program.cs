using System;
using SharpDX.DirectInput;

namespace FFBuddy.Inspector
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("FFBuddy DirectInput Inspector - Phase 1\n");

            var directInput = new DirectInput();

            var devices = directInput.GetDevices(DeviceClass.GameControl, DeviceEnumerationFlags.AllDevices);

            if (devices.Count == 0)
            {
                Console.WriteLine("No game controllers found via DirectInput.");
                return;
            }

            foreach (var deviceInstance in devices)
            {
                Console.WriteLine("----------------------------------------");
                Console.WriteLine($"Instance Name: {deviceInstance.InstanceName}");
                Console.WriteLine($"Product Name : {deviceInstance.ProductName ?? "(unknown)"}");
                Console.WriteLine($"Product GUID : {deviceInstance.ProductGuid}");
                Console.WriteLine($"Instance GUID: {deviceInstance.InstanceGuid}");
                Console.WriteLine($"Instance ID  : {deviceInstance.InstanceId}");
                Console.WriteLine($"Flags        : {deviceInstance.Flags}");

                try
                {
                    using var joystick = new Joystick(directInput, deviceInstance.InstanceGuid);

                    var caps = joystick.Capabilities;
                    Console.WriteLine($"Axes         : {caps.AxeCount}");
                    Console.WriteLine($"Buttons      : {caps.ButtonCount}");
                    Console.WriteLine($"POVs         : {caps.PovCount}");
                    Console.WriteLine($"FFB Support  : {caps.ForceFeedbackSupport}");

                    // Attempt to enumerate supported effects where possible
                    try
                    {
                        var effects = joystick.GetEffects();
                        Console.WriteLine($"Effect types : {effects.Length}");
                        foreach (var eff in effects)
                        {
                            Console.WriteLine($" - {eff.Name} (Type: {eff.Guid})");
                        }
                    }
                    catch { /* non-fatal */ }

                    joystick.Unacquire();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Could not open device: {ex.Message}");
                }
            }

            Console.WriteLine("\nInspector complete. Next: build FFB logger to monitor vJoy/DirectInput.");
        }
    }
}
