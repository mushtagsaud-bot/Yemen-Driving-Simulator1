# Yemen Driving Simulator — architecture and implementation plan

## Product goal

Deliver an Android 3D driving simulator with a tuned, believable vehicle and a continuous road journey from Hajjah city, through Aqabat Al-Aman, to Abs District. The route and its elevation/road geometry must be based on verified mapping or survey data; the project must not invent coordinates, gradients, or roadside details and present them as real.

## Technical baseline

- Unity 2022.3 LTS, C#, URP 14; Android is the release target.
- Keep runtime code under `Assets/YemenDrivingSimulator`, divided by feature and compiled through the runtime assembly definition.
- Keep vehicle simulation on Unity physics fixed steps. Input devices produce normalized commands; vehicle, transmission, camera, and UI systems consume those commands through narrow component boundaries.
- Use URP/mobile-friendly materials, lighting, LODs, and baked/streamed environment content. Profile on representative Android hardware before selecting quality defaults.
- Do not add runtime dependencies until the feature requiring them is scheduled. Avoid committing generated Unity caches or build outputs.

## Runtime architecture

```text
Input adapters (keyboard / wheel / buttons / tilt)
                    │ normalized VehicleInput
                    ▼
             VehicleController ──► WheelColliders + Rigidbody
                    │ telemetry
                    ├─────────────► HUD / audio
                    └─────────────► camera rig

Route data ──► road/terrain segments ──► traffic and signage
```

- **Vehicle input:** device-specific `VehicleInputSource` implementations expose a normalized command value. The vehicle simulation is not coupled to a particular UI or input device.
- **Vehicle physics:** `WheelColliderVehicleController` owns per-axle steering/torque/braking application and speed-sensitive steering; a later drivetrain component will own gear selection, engine RPM, clutch, and torque curves.
- **Presentation:** camera, HUD, audio, and vehicle visuals read vehicle state instead of controlling physics directly.
- **World:** route geometry/data, terrain, traffic, and signs are separate systems so a validated road dataset can be replaced without rewriting vehicle behavior.

## Milestones

### 1. Project and vehicle-physics foundation — implemented

- Establish Unity project folders, package baseline, assembly definitions, README, and this plan.
- Implement normalized vehicle commands, an Editor keyboard adapter, axle configuration, and a WheelCollider/Rigidbody controller.
- Add focused EditMode tests for input normalization.
- **Acceptance:** project opens under the declared Unity baseline; test scene can be assembled with documented references and driven with keyboard input; EditMode tests pass.
- **Current limits:** no checked-in driving scene or configured vehicle asset, no tune claiming realism, and no route/gameplay systems yet.

### 2. Vehicle and drivetrain vertical slice

- Add vehicle configuration data (mass, axle geometry, wheel/tire, suspension, engine torque curve, braking, steering, and drivetrain ratios) based on a selected reference vehicle.
- Implement automatic and manual transmissions with clutch engagement, neutral/reverse, RPM/gear telemetry, and safe shift behavior.
- Add wheel visual synchronization, a basic HUD, and a camera rig with cockpit, chase, and orbit/external views.
- **Acceptance:** repeatable acceleration, braking, shifting, and turning tests against documented reference targets; no WheelCollider setup warnings; camera switching does not affect vehicle simulation.

### 3. Mobile controls and Android input

- Implement steering wheel, pedal/gear buttons, and phone tilt as independent input adapters using the same normalized command contract.
- Add control-mode selection, calibration/dead zones, touch-safe UI layout, pause/focus behavior, and device capability checks.
- **Acceptance:** all three control modes can operate the same vehicle, mode switching is explicit, tilt can be calibrated, and touch controls work across supported aspect ratios.

### 4. Verified Hajjah–Aqabat Al-Aman–Abs route

- Research/obtain permitted map, road, and elevation sources; record provenance, coverage, coordinate reference system, and uncertainty.
- Build a route centerline and elevation profile, validate the Hajjah → Aqabat Al-Aman → Abs order and road continuity, then generate segmented road mesh/colliders and terrain.
- Author local environmental assets and roadside signs from verified references; clearly label any artistic approximation.
- **Acceptance:** route checkpoints and elevations are traceable to sources; a continuous drivable route has collision coverage, grades and curves are reviewable, and content streams by segment on target hardware.

### 5. Traffic, signs, and world interaction

- Implement lane/route-aware traffic agents with bounded speed, following distance, junction behavior, and deterministic spawn/despawn regions.
- Add a data-driven road-sign catalog and place signs from reviewed route data.
- **Acceptance:** agents remain on drivable lanes, avoid obvious collisions at target density, and signs match the authored route data.

### 6. Mobile optimization, QA, and release

- Profile CPU/GPU/memory, physics cost, draw calls, thermal behavior, and loading on representative Android devices.
- Tune URP renderer/quality tiers, LODs, shadows, occlusion, texture budgets, and physics frequency based on measurements.
- Add automated checks for route data and vehicle configuration, device smoke tests, save/settings behavior, and a release checklist.
- **Acceptance:** documented frame-time/memory targets are met on named devices; Android build settings, signing, permissions, and release artifacts are configured and tested in a Unity Android build environment.

## First implementation slice

Milestone 1 intentionally delivers the reusable simulation foundation rather than a false claim of a finished simulator. To exercise it, create a scene with a Rigidbody body, a `KeyboardVehicleInputSource`, and a `WheelColliderVehicleController`; configure paired WheelColliders in `VehicleAxle` entries. The controller distributes its total torque budget over driven wheels, applies service and handbrake torque by axle role, uses a lower steering angle at speed, and configures the Rigidbody center of mass. Future control adapters can inherit `VehicleInputSource` without changing the physics component.

## Risks and decisions to resolve during implementation

- **Route accuracy and licensing:** route/elevation sources and rights must be chosen before building geographic content.
- **Vehicle reference:** select a representative vehicle and obtain defensible mass, gearing, torque, wheel, and suspension data before drivetrain/handling tuning.
- **Android device floor:** define minimum Android API/device/GPU and frame-rate targets before selecting quality presets.
- **Input framework:** current keyboard adapter uses Unity's legacy Input Manager; choose a project-wide input package before implementing touch and tilt controls, and keep that choice behind `VehicleInputSource`.
- **URP configuration:** URP is the package baseline; pipeline asset, renderer settings, and quality tiers must be created and profiled as part of the scene/device vertical slice rather than claiming they are already tuned.
