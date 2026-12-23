# Yemen Driving Simulator

An Android-focused Unity driving simulator following the route from Hajjah city, through Aqabat Al-Aman, to Abs District.

## Project baseline

- Unity 2022.3 LTS (`2022.3.20f1` baseline)
- Universal Render Pipeline (URP) 14
- C# runtime code under `Assets/YemenDrivingSimulator`
- Android is the target platform; no APK is checked in or produced by this milestone.

## Milestone 1: project and vehicle-physics foundation

This repository currently contains the initial project architecture and a functional WheelCollider-based vehicle controller, with a keyboard input source for Editor playtesting. The controller applies steering, drive torque, service brakes, and handbrake torque to configured axles, and reduces steering authority as speed rises. `VehicleInput` is independently tested for safe input normalization.

## Milestone 2: playable vehicle prototype

Open `Assets/YemenDrivingSimulator/Scenes/VehicleTestScene.unity` and press Play. Its scene bootstrap creates a flat test area, bounded road, lights, primitive rear-wheel-drive car, WheelColliders, a chase camera, and telemetry HUD. The configured vehicle controller uses the drivetrain component for wheel torque and continues to own axle steering/brakes. Vehicle and road materials are created at runtime to keep this temporary prototype self-contained; no imported model or prefab is required.

Controls: **W/S** throttle/brake, **A/D** steering, **Space** handbrake, **Left Shift** clutch, **M** automatic/manual mode, **R/N/F** reverse/neutral/drive. In manual mode use **E/Q** to shift up/down while holding the clutch. Reverse is selected only below 3 km/h. The default transmission is automatic.

The scene and wiring are committed, but Unity is not available in the authoring environment, so opening the scene, running EditMode tests, and checking play behavior still require Unity `2022.3.20f1`. The vehicle is a physics prototype, not a validated real-car tune. Mobile controls, the Yemen route, traffic, cockpit/external view switching, and Android release configuration remain planned work; no geographic data is fabricated here.

## Getting started

1. Open this folder with Unity `2022.3.20f1` and allow Package Manager to resolve URP.
2. Open `VehicleTestScene` from `Assets/YemenDrivingSimulator/Scenes` and press Play.
3. Run the `YemenDrivingSimulator.Tests` EditMode tests with Unity Test Runner.

The prototype uses the legacy Input Manager (`Horizontal` and `Vertical` axes). `VehicleDrivetrain` owns engine RPM, torque-curve evaluation, forward/reverse ratios, mode, and gear selection; `WheelColliderVehicleController` distributes the resulting wheel torque across driven wheels and applies braking/steering.

See [`Docs/IMPLEMENTATION_PLAN.md`](Docs/IMPLEMENTATION_PLAN.md) for architecture, milestone boundaries, and completion criteria.
