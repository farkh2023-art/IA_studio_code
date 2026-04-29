# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

A Unity drone simulation game built with a clean, layered architecture that decouples game logic from the Unity engine. The goal is that the core drone physics and flight model can be unit-tested without opening Unity.

## Architecture

The project follows a layered structure under `Assets/_Project/`:

- **Core/Runtime/** — Pure C# game logic. All physics state, input, and flight model interfaces live here. These types can be tested in isolation.
- **MonoBehaviours (Presenter layer)** — Unity-specific components that bridge Core logic to the engine (Rigidbody, input system, etc.). **[Planned — not yet created]**

---

## Currently Implemented

### Existing Files

```
Assets/_Project/Core/Runtime/Drone/
├── DroneInputFrame.cs      — DroneInputFrame + DroneTelemetry (two structs, one file)
├── DronePhysicsState.cs    — Full internal physics state
├── DroneTuning.cs          — Per-drone physics parameters
├── IFlightModel.cs         — Flight model interface
└── SimplifiedFlightModel.cs — First flight model implementation (Euler integration)
```

### Key Design Decisions

**Immutable structs for data** — All state and input types are `readonly struct` to avoid accidental mutation and reduce GC pressure:
- `DroneInputFrame` — one frame of pilot input (Throttle, Pitch, Roll, Yaw, Boost)
- `DroneTelemetry` — observable drone state (Position, Rotation, Velocity, Speed)
- `DronePhysicsState` — full internal physics state (Position, Rotation, LinearVelocity, AngularVelocity)
- `DroneTuning` — per-drone physics parameters (Mass, MaxThrust, TorqueStrength, LinearDrag, AngularDrag, GravityMultiplier)

**`IFlightModel` interface** — Flight models implement a single `Step(in DronePhysicsState, in DroneInputFrame, in DroneTuning, float deltaTime) → DronePhysicsState` method. Use `in` parameters on large structs to avoid stack copies.

**`SimplifiedFlightModel`** — First implementation using Euler integration. Thrust along local up axis, linear drag, gravity, and direct angular input mapping. Stable and readable; not yet physically accurate.

---

## Planned (Not Yet Implemented)

- **MonoBehaviours layer** — Presenter components connecting Core logic to Unity's Rigidbody and Input System.
- **`IDroneAssist` decorator pattern** — Transforms input before it reaches the flight model (e.g., stabilization, altitude hold).
- **Additional flight modes** — Acro, Stabilized, Altitude Hold as new `IFlightModel` implementations.
- **Unit tests** — NUnit test project targeting the Core layer without opening Unity.

---

## Unity Setup

This is a Unity project. Open it with the Unity Editor. There is no separate build script — use Unity's Build menu or `UnityEditor.BuildPipeline` for automated builds.

## Testing

Core logic (structs and flight model) can be tested with NUnit outside Unity using the Unity Test Framework or a standalone C# test runner, since there are no MonoBehaviour dependencies in the Core layer.
