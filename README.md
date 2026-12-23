# Yemen Driving Simulator

An Android-focused Unity driving simulator following the route from Hajjah city, through Aqabat Al-Aman, to Abs District.

## Project baseline

- Unity 2022.3 LTS (`2022.3.20f1` baseline)
- Universal Render Pipeline (URP) 14
- C# runtime code under `Assets/YemenDrivingSimulator`
- Android is the target platform; no APK is checked in or produced by this milestone.

## Milestone 1: project and vehicle-physics foundation

This repository currently contains the initial project architecture and a functional WheelCollider-based vehicle controller, with a keyboard input source for Editor playtesting. The controller applies steering, drive torque, service brakes, and handbrake torque to configured axles, and reduces steering authority as speed rises. `VehicleInput` is independently tested for safe input normalization.

This milestone does **not** include a configured playable scene, a finished vehicle model, transmission/clutch behavior, mobile controls, the Yemen route/environment, traffic, or camera modes. Those are planned below; no geographic route data is fabricated here.

## Getting started

1. Open this folder with Unity `2022.3.20f1` or a compatible 2022.3 LTS editor and allow Package Manager to resolve URP.
2. Create a test scene and a vehicle root with a `Rigidbody`, `KeyboardVehicleInputSource`, and `WheelColliderVehicleController`.
3. Configure the controller's axle references and WheelCollider suspension/tire settings in the Inspector. Use wheel colliders with matching left/right placement and assign steering, drive, service-brake, and handbrake roles per axle.
4. Ensure the project has the legacy Input Manager available for the keyboard adapter (`Horizontal`, `Vertical`, and Space).
5. Run the `YemenDrivingSimulator` EditMode tests with Unity Test Runner.

`maxMotorTorque` is the total drive torque budget, distributed evenly over all configured driven wheels. The project's vehicle setup should tune WheelCollider friction curves, suspension, center of mass, and torque against a measured vehicle reference before treating handling as realistic.

See [`Docs/IMPLEMENTATION_PLAN.md`](Docs/IMPLEMENTATION_PLAN.md) for architecture, milestone boundaries, and completion criteria.
