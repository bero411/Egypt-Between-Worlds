# First Playable Slice — Assembly Guide

This guide describes how to assemble the first Unity test scene after the project owner is ready to install Unity. The repository currently contains source code, not a built scene or executable.

## Target

A small test block in the fictional coastal city of Marsa Bay. The first scene is a systems test, not yet the full city:
- Controllable player with first-/third-person cameras
- One drivable vehicle with enter/exit
- Interactable doorway and property purchase point
- Prototype cash, job payout and objective sequence
- Day/night clock and weather states
- Basic pedestrian and traffic waypoint routes
- Save/load of player position, world time and cash

## Project settings

- Unity 6 LTS
- 3D URP template
- Active Input Handling: Input Manager (Old) or Both
- Create a ground plane with a collider and a few simple test buildings
- Keep the test scene small while profiling

The current scripts use UnityEngine.Input and the default axes/buttons:
- Horizontal / Vertical
- Mouse X / Mouse Y
- Jump

## Player hierarchy

Create this hierarchy:

```text
Player
├── CameraPivot
│   ├── FirstPersonCameraRoot
│   │   └── FirstPersonCamera
│   └── ThirdPersonCameraRoot
│       └── ThirdPersonCamera
└── (CharacterController, PlayerController, PlayerLook,
    PlayerInteractor, CameraModeSwitcher, PlayerWallet)
```

Recommended initial CharacterController values:
- Height: 1.8
- Radius: 0.35
- Center: (0, 0.9, 0)

Assign CameraPivot to PlayerLook. Assign the active camera to PlayerInteractor. Put both camera roots under the player, then assign them to CameraModeSwitcher. The first-person camera should sit at eye height. Add ThirdPersonCameraFollow to the third-person camera root and assign Player as its target. The third-person camera root should not be parented under a rotating camera pivot; it should follow the player root independently.

## Vehicle hierarchy

Create a vehicle root with:
- Rigidbody (not kinematic)
- Collider(s) sized to the vehicle body
- ArcadeVehicleController
- VehicleSeat
- A child DriverSeat transform
- A child ExitPoint transform beside the vehicle
- A child VehicleCameraRoot containing a camera
- A child GroundCheck close to the underside

Assign all references in VehicleSeat and ArcadeVehicleController. The vehicle collider must not block the player interaction ray from reaching the VehicleSeat component; put VehicleSeat on the collider's object or a parent.

Initial Rigidbody guidance:
- Mass: around 1,200
- Interpolate: enabled (the script also sets this)
- Collision Detection: Continuous
- Freeze rotation X and Z only if the vehicle tips too easily; avoid freezing Y

The arcade controller is intentionally simple. It is a first driving prototype, not final vehicle simulation. Press E to enter and F to exit.

## World systems

Create an empty object named WorldSystems:
- Add WorldClock and assign a directional Light as Sun
- Add WeatherController and optionally assign a rain ParticleSystem and the same Sun
- Add SaveGameManager and assign Player, WorldClock and PlayerWallet
- Add PrototypeWorldHUD and assign the clock, player interactor, vehicle controller and wallet
- Add MarsaBayBlockoutGenerator to an empty object and use its context menu to generate placeholder geometry

## Economy and activities

- Add PlayerWallet to Player.
- Add PropertyPurchasePoint to an interactable property sign/door and set its price.
- Add ObjectiveSequence to a job manager and author objective descriptions.
- Add JobPayout to the job payout object and assign the sequence and wallet.
- Add pedestrian waypoint transforms and assign them to PedestrianWaypointWalker.
- Add traffic route waypoint transforms and assign them to TrafficWaypointVehicle.

## Controls

- WASD: walk / drive
- Left Shift: run
- Space: jump on foot / brake in vehicle
- Mouse: look
- V: first-/third-person mode
- E: interact / enter vehicle / use doorway
- F: exit vehicle
- Escape: unlock mouse
- F5: save
- F9: load

## Important implementation notes

- Vehicle entry disables on-foot movement and look, hides the player camera root, and enables the vehicle camera.
- Vehicle exit requires an assigned ExitPoint.
- Save data covers player position/yaw, world time and cash only. It does not yet save vehicles, property ownership, job state, inventory or NPC state.
- Traffic vehicles do not avoid obstacles or obey traffic signals.
- Pedestrians follow authored waypoints and do not avoid each other.
- BuildingDoor moves the player between two markers; it does not stream interior scenes.
- The procedural city generator uses primitive placeholder blocks, not final art.
- Compile and test every script in Unity before calling this milestone playable.
