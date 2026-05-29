using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace FFBuddy.FfbLogger
{
    // Reflection-based vJoy integration helper.
    // Loads vJoyInterfaceWrap.dll at runtime if present, enumerates exposed members,
    // and attempts a few safe calls (diagnostics, acquire/release) without requiring
    // a compile-time dependency.
    internal class VJoyIntegration
    {
        private readonly TextWriter _log;
        private readonly string _asmPath;
        private Assembly? _asm;
        private Type? _vjoyType;
        private object? _vjoyInstance;

        public bool Available => _asm != null && _vjoyType != null && _vjoyInstance != null;

        public VJoyIntegration(TextWriter log)
        {
            _log = log ?? Console.Out;
            _asmPath = Path.Combine(AppContext.BaseDirectory, "vJoyInterfaceWrap.dll");

            if (!File.Exists(_asmPath))
            {
                _log.WriteLine("vJoy wrapper not found. Place vJoyInterfaceWrap.dll in the exe folder to enable vJoy support.");
                return;
            }

            try
            {
                _asm = Assembly.LoadFrom(_asmPath);
                _log.WriteLine($"Loaded vJoy wrapper: {_asm.FullName}");

                // Try to find a vJoy class type
                _vjoyType = _asm.GetTypes().FirstOrDefault(t => t.Name.IndexOf("vJoy", StringComparison.OrdinalIgnoreCase) >= 0 || t.Name.Equals("vJoy", StringComparison.Ordinal));

                if (_vjoyType == null)
                {
                    _log.WriteLine("Could not find a vJoy type in the wrapper assembly.");
                    _asm = null;
                    return;
                }

                // Try to create an instance
                _vjoyInstance = Activator.CreateInstance(_vjoyType!);
                if (_vjoyInstance == null)
                {
                    _log.WriteLine("Failed to create vJoy instance via reflection.");
                    _asm = null;
                    _vjoyType = null;
                    return;
                }

                _log.WriteLine($"vJoy type: {_vjoyType.FullName}");
            }
            catch (Exception ex)
            {
                _log.WriteLine($"Failed to load vJoy wrapper: {ex.Message}");
                _asm = null;
                _vjoyType = null;
                _vjoyInstance = null;
            }
        }

        public void StartListening()
        {
            if (!Available)
            {
                _log.WriteLine("vJoy integration disabled (wrapper missing or failed to initialize).");
                return;
            }

            try
            {
                // List available public methods/properties for diagnostics
                var methods = _vjoyType!.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                    .Select(m => m.Name).Distinct().OrderBy(n => n).ToArray();
                var props = _vjoyType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Select(p => p.Name).Distinct().OrderBy(n => n).ToArray();

                _log.WriteLine($"vJoy methods: {string.Join(", ", methods)}");
                _log.WriteLine($"vJoy props  : {string.Join(", ", props)}");

                // Try common diagnostic calls if present
                InvokeIfExists("vJoyEnabled");
                InvokeIfExists("GetvJoyVersion");
                InvokeIfExists("GetVJDStatus", 1);
                InvokeIfExists("AcquireVJD", 1);
                InvokeIfExists("RelinquishVJD", 1);

                _log.WriteLine("Reflection-based vJoy diagnostics complete.");
            }
            catch (Exception ex)
            {
                _log.WriteLine($"vJoy integration error: {ex.Message}");
            }
        }

        private void InvokeIfExists(string methodName, params object[] args)
        {
            try
            {
                var mi = _vjoyType!.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance);
                if (mi == null)
                {
                    _log.WriteLine($"vJoy: method '{methodName}' not found.");
                    return;
                }

                var result = mi.Invoke(_vjoyInstance, args);
                _log.WriteLine($"vJoy: {methodName}({string.Join(",", args)}) => {result?.ToString() ?? "(null)"}");
            }
            catch (TargetInvocationException tie)
            {
                _log.WriteLine($"vJoy: {methodName} threw: {tie.InnerException?.Message ?? tie.Message}");
            }
            catch (Exception ex)
            {
                _log.WriteLine($"vJoy: {methodName} failed: {ex.Message}");
            }
        }
    }
}
