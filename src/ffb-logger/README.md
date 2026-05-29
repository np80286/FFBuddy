# FFBuddy FFB Logger

Prototype Phase 2: basic logger that enumerates DirectInput devices, polls their states, and writes changes to a timestamped log file in `logs/`.

Requirements:
- .NET 6 SDK
- SharpDX.DirectInput (restored via `dotnet restore`)
- (Optional) vJoy installed if you want to experiment with virtual joysticks and their SDK.

vJoy integration
----------------

This prototype includes a lightweight vJoy integration stub. To enable real vJoy FFB callbacks:

1. Download and install vJoy: https://github.com/shauleiz/vJoy or official project page.
2. Install the vJoy SDK and copy `vJoyInterfaceWrap.dll` (managed wrapper) to the inspector/runner output folder (next to the executable).
3. Rebuild and run the logger; it will detect the wrapper and enable the integration stub.

To fully implement FFB handling you'll need to either:

- Add a project reference to `vJoyInterfaceWrap.dll` and call its APIs to register for FFB events, or
- Use P/Invoke to call native vJoy functions from the vJoy DLL (advanced).

Be aware: working with virtual device drivers may require administrator privileges and driver signing depending on your system.


Run:

```powershell
cd src\ffb-logger
dotnet restore
dotnet run --project FFBuddy.FfbLogger.csproj
```

Notes:
- This prototype logs axis/button changes and lists effect types exposed by DirectInput devices.
- Integration with vJoy-specific FFB callbacks requires the vJoy SDK and is planned for a follow-up patch.
