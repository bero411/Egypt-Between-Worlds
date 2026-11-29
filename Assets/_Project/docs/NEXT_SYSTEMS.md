# Gameplay Systems — Prototype Integration

This repository is being developed in layers. These systems are foundations and still require Unity scene integration and Play Mode testing.

## New systems in this pass

- **Vehicle exit:** while seated in a vehicle, press F to exit at the configured ExitPoint. E remains the enter interaction.
- **Traffic waypoint vehicle:** a simple route-following prototype for traffic placeholders. It is not a traffic simulation and does not avoid other vehicles yet.
- **Building doorway:** moves the player between authored inside/outside markers. This is a doorway prototype, not an interior streaming system.
- **Objective sequence:** reusable event-driven sequence for missions, jobs and activities. It has no mission UI or world triggers yet.

## Recommended test scene wiring

- Add TrafficWaypointVehicle to a placeholder car and assign a loop of route waypoint Transforms.
- Add BuildingDoor to a doorway interaction object. Assign two empty marker Transforms, one on each side.
- Add ObjectiveSequence to a mission manager object and author a few objective descriptions in its Inspector.
- Subscribe future trigger and interaction components to ObjectiveChanged and SequenceCompleted.

## Known limitations

Traffic vehicles do not use lane graphs, traffic lights, obstacle avoidance, pedestrian awareness or vehicle physics. BuildingDoor does not load or unload scenes. ObjectiveSequence does not persist progress yet.
