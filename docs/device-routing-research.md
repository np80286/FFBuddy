# Phase 3 — Device Routing Research

## Goal
Identify practical, reliable methods on Windows to present a virtual wheel device to Forza while retaining access to the physical Logitech G25 so FFB can be observed, modified, and forwarded by FFBuddy.

## Primary questions
- Can we make Forza target a virtual device while FFBBuddy keeps access to the G25?
- Can a virtual device be presented with enough wheel-like characteristics (VID/PID, capabilities, effects) to behave as a native wheel to Forza?
- What tooling/driver-level changes are required (HidHide/HIDGuardian, vJoy, ViGEm, custom HID)?

## Candidate approaches

1) HidHide / HIDGuardian + vJoy or custom virtual HID
- Hide the physical G25 from specific processes (Forza) using HidHide/HIDGuardian so the game cannot enumerate it.
- Present a virtual wheel (vJoy or custom HID) to the system and let Forza bind to it.
- FFBuddy opens the physical G25 directly (not hidden) and receives FFB from Forza targeting the virtual device if the virtual driver supports FFB or if FFB can be forwarded.
- Pros: Non-invasive, uses existing tooling. Cons: May need careful ordering; HidHide sometimes requires signed drivers and admin.

2) vJoy-based improvement
- Use vJoy to present a virtual joystick/wheel. vJoy supports force feedback callbacks (via vJoyInterfaceWrap) for some versions.
- Investigate whether vJoy can both appear to Forza as a wheel with expected capabilities and receive FFB that we can intercept.
- Pros: vJoy is mature and widely used. Cons: vJoy's HID presentation may be limited (not full wheel descriptor); Forza may still prefer a recognized VID/PID.

3) ViGEm / Custom HID
- ViGEm exposes virtual Xbox-style devices; not a wheel but may help for controller emulation. Not ideal for DirectInput/FFB.
- Custom virtual HID (driver + descriptor) that emulates the G25's HID descriptors and capabilities. This can claim the same VID/PID and feature set.
- Pros: Most flexible; can fully emulate G25 including capabilities. Cons: Requires driver work and possibly signing; higher development cost.

4) DirectInput interception / hooking
- Intercept DirectInput calls by injecting a shim into Forza's process or by creating a system-level filter (complex and fragile).
- Pros: Full control. Cons: Stability, legality, anti-cheat concerns, and maintenance risk.

## Experiments to run (ordered)
1. Verify current behavior with tools already built (inspector + logger) while running Forza. Confirm whether FFB goes to vJoy and/or G25.
2. Install HidHide, hide the G25 from Forza, present vJoy as the steering device, and observe whether Forza sends FFB to vJoy when G25 is hidden.
3. Test vJoy's FFB capabilities: copy `vJoyInterfaceWrap.dll`, run the logger and use reflection diagnostics to call `GetVJDStatus` and `AcquireVJD`. Try to get FFB callbacks.
4. If vJoy does not suffice, prototype a custom HID descriptor using a virtual HID driver framework (e.g., ViGEmBus-style or custom kernel driver) to emulate G25 descriptors.
5. As alternative low-risk path: research HIDGuardian configuration and whether it can be combined with a user-mode virtual HID library to present desired descriptors without kernel changes.

## Tools and dependencies
- vJoy (driver + SDK): https://github.com/shauleiz/vJoy
- HidHide: https://github.com/ViGEm/HidHide
- HIDGuardian (part of ViGEm/HidHide family) for process-based hiding
- ViGEm (virtual gamepad driver) for Xbox emulation
- Windows Driver Kit (WDK) if writing kernel-mode virtual HID drivers
- SharpDX/DirectInput or native DirectInput for device inspection

## Security and practical notes
- Kernel drivers and driver signing: on modern Windows, unsigned kernel drivers are blocked; driver signing or test-signing required.
- Anti-cheat / Forza: injecting or hooking Forza may trigger anti-cheat; prefer non-intrusive methods (HidHide/vJoy) first.
- Admin privileges: installing drivers/tools and hiding devices will often require admin rights.

## Recommended next steps (concrete)
1. Run the inspector + logger while performing a HidHide experiment (hide/unhide G25) and capture logs.
2. Experiment with the vJoy SDK and wrapper to see whether FFB callbacks surface to a user-mode process.
3. If vJoy reports no FFB, capture DirectInput enumeration when G25 is hidden to see what Forza binds to.
4. If experiments fail to produce FFB on vJoy, plan a minimal custom HID prototype to emulate G25 descriptors (proof-of-concept user-mode virtual HID or driver-level if needed).

## Deliverables for Phase 3
- `docs/device-routing-research.md` (this file)
- A small experiment script or README documenting how to use HidHide + vJoy and capture logs with the existing logger
- Decision record: which approach (vJoy, custom HID, interception) to take for Phase 4
