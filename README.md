# Forza 6 Buddy Research Notes

## Project Goal

Build a tool that allows us to observe, understand, and eventually control the force feedback path between Forza and an older Logitech wheel such as the G25.

Long-term goals:

* Monitor force feedback output
* Detect clipping
* Log force feedback events
* Potentially modify or scale force feedback
* Potentially route force feedback through a virtual wheel layer
* Support older wheels that may not be fully supported by modern games

---

# Current Hardware

Test System:

* Windows 10
* Logitech G25 wheel
* Logitech G27 pedals via Leo Bodnar USB adapter
* Logitech Gaming Software 5.10
* vJoy 2.1.9
* Forza Horizon 6

Connected Devices:

* Logitech G25 Racing Wheel USB
* Logitech G25 Pedals (Leo Bodnar adapter)
* vJoy Device

---

# Major Discovery #1

Forza does NOT completely ignore vJoy.

Initial testing suggested Forza only recognized the G25.

Further testing showed that Forza can see and bind vJoy inputs when using a custom wheel profile.

Results:

* G25 detected as Device 3 Axis 1
* vJoy detected as Device 1 Axis 1
* Forza accepts steering input from vJoy
* Forza accepts pedal input from Bodnar adapter
* Multiple devices can be bound simultaneously

This proves:

```text
Forza
    <- vJoy steering
    <- Bodnar pedals
```

is already working.

---

# Major Discovery #2

Force Feedback Still Targets G25

Observed behavior:

* Steering assigned to vJoy
* Car responds correctly
* G25 still receives force feedback on impacts and curbs

This strongly suggests:

```text
Input:
vJoy -> Forza

Pedals:
Bodnar -> Forza

Force Feedback:
Forza -> G25
```

Current evidence suggests Forza is treating the G25 as the primary force feedback device.

---

# Major Discovery #3

vJoy Does Not Show Obvious FFB Activity

Tests performed:

* Opened joy.cpl
* Opened vJoy properties page
* Drove vehicle
* Hit walls
* Hit curbs

Observed:

* No visible movement
* No visible activity
* No axis changes

Result:

No obvious evidence that Forza is sending force feedback to vJoy.

This does NOT prove that FFB is absent.

It only proves that the Windows controller test page does not expose it.

---

# Current Theory

Most likely architecture:

```text
Input Devices
-------------
vJoy
Bodnar Pedals
G25

FFB Device
----------
G25
```

Forza appears to prefer the G25 for force feedback because:

* Known wheel profile
* Known Vendor ID
* Known Product ID
* Known wheel capabilities
* Supported force feedback implementation

Meanwhile:

```text
vJoy
```

appears to function primarily as a steering/input device.

---

# Long-Term Target Architecture

Ideal future state:

```text
Forza
    ↓
Virtual Wheel
    ↓
FFBuddy
    ↓
Physical G25
```

Possible benefits:

* Monitor FFB traffic
* Visual FFB meter
* Clipping detection
* Gain scaling
* Custom filters
* Per-game profiles

---

# Research Direction

## Phase 1 - Device Inspection

Build a small DirectInput inspection tool.

Display:

* Device Name
* Vendor ID
* Product ID
* Device Type
* Number of Axes
* Number of Buttons
* Force Feedback Support
* Supported Effect Types

Compare:

* G25
* vJoy
* Bodnar Pedals

Goal:

Understand how DirectInput classifies these devices.

---

## Phase 2 - FFB Logger

Build a minimal console application.

Goals:

* Register for vJoy FFB callbacks
* Log effect types
* Log effect magnitudes
* Log start/stop events

Output example:

```text
Constant Force
Magnitude: 8000

Spring Effect
Magnitude: 4000
```

Goal:

Determine whether Forza sends any FFB packets to vJoy.

---

## Phase 3 - Device Routing Research

Investigate methods to separate:

```text
Forza View
```

from

```text
FFBuddy View
```

Potential tools:

* HidHide
* HIDGuardian
* Device filtering
* DirectInput routing

Goal:

Allow Forza to target a virtual wheel while FFBuddy maintains access to the G25.

---

## Phase 4 - Wheel Identity Research

Investigate whether a virtual device can appear more wheel-like.

Research:

* vJoy capabilities
* VID/PID presentation
* DirectInput classification
* Virtual wheel projects
* ViGEm alternatives
* Custom HID devices

Goal:

Determine whether a virtual device can be presented to Forza as a more complete wheel implementation.

---

# Immediate Next Step

Build a DirectInput Inspector.

Reason:

Before writing any FFB code we need to understand:

```text
How DirectInput sees:
- G25
- vJoy
- Bodnar Pedals
```

That information will determine whether we:

* Improve vJoy
* Wrap vJoy
* Hide G25
* Clone G25 capabilities
* Intercept DirectInput traffic

---

# Current Status

Successes:

* Forza accepts vJoy steering
* Forza accepts Bodnar pedals
* G25 remains active
* Multiple devices coexist

Unknowns:

* Is Forza sending FFB to vJoy?
* Can vJoy be classified as a wheel?
* Can a virtual wheel be made to resemble a G25?
* Can FFB be intercepted without modifying Forza?

Overall project status:

Promising.

The virtual wheel path is still alive.
