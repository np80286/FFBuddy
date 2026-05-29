# FFBuddy DirectInput Inspector

Prototype Phase 1: enumerates DirectInput devices and reports properties useful for FFB research.

Requirements:
- .NET 6 SDK
- Internet connection to restore NuGet packages (SharpDX.DirectInput)

Run:

```powershell
cd src\inspector
dotnet restore
dotnet run --project FFBuddy.Inspector.csproj
```

What it reports:
- Instance/Product names and GUIDs
- Axis/Button/POV counts
- Force-feedback support and available effect types (where exposed)
