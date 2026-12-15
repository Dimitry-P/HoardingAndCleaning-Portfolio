# Hoarding and Cleaning — Unity Developer Portfolio

A portfolio showcase of my contributions to the Unity project "Hoarding and Cleaning", a casual 3D cleaning simulator developed at GOLTECH STUDIO.

## My Contributions

### Player Vertical Movement

**Component:** `VerticalVelocity.cs`

Implemented a vertical movement component for a Unity `CharacterController`.

- Applied gravity over time using `Time.deltaTime`.
- Added grounded-state handling to maintain stable contact with the ground.
- Used `CharacterController.Move()` to apply vertical displacement.
- Exposed gravity and grounded force as Inspector-configurable serialized fields.
- Required the `CharacterController` component via `RequireComponent`.

**Technologies:** Unity, C#, CharacterController, MonoBehaviour.

## Project Status

This repository is a curated portfolio showcase of selected work, not a complete copy of the original game project.

### Cart Setup and Animation

Worked on configuring and refining the cart-related gameplay assets in Unity.

**Animation Clips**
- Adjusted the `GarbageCart_Open` animation.
- Adjusted the `GarbageCart_Close` animation, including animation keyframe timing and curve tangent settings.
- Adjusted the `GarbageCart_Get` animation.
- Worked with Unity Animation Clips and serialized animation data.

**Prefab Configuration**
- Worked with the `Cart` gameplay prefab.
- Adjusted the visual cart prefab and its presentation.
- Refined cart lid and shadow settings.

**Movement and Gameplay Verification**
- Adjusted cart movement speed for smoother delivery movement.
- Inspected the cart delivery workflow and its configured path.
- Verified cart spawning, movement along the configured path, and destruction after reaching its destination.
- Investigated the relationship between the delivery cart prefab and the separate `Carry0` scene object.

**Technologies and Tools:** Unity, C#, Prefabs, Animation Clips, Inspector, Git.

### Day 2 — Trash Generation Zones

Configured trash generation areas in the Day 2 scene using Unity ProBuilder `PolyShape` objects and the existing trash generation system.

**Generation Zone Setup**
- Added and configured multiple `PolyShape` objects to define areas where trash can spawn.
- Assigned trash prefabs to the corresponding generation zones.
- Configured generation parameters for individual zones, including:
  - `_amountPerVolume` — amount of trash generated within a zone.
  - `_minimumDistance` — minimum spacing between generated objects.
  - `_candidatesPerPoint` — number of candidate positions evaluated per point.
  - `_seed` — random generation seed.
- Updated an existing generation zone by changing its generation amount from `100` to `2732`, adjusting its minimum distance from `1.5` to `0.5`, and assigning a trash prefab.
- Configured different minimum-distance values for different zones to support their individual spawn layouts.

**Scope of Work**

Focused on scene-level configuration of existing trash generation functionality: setting up spawn areas, tuning generation parameters, and assigning the appropriate prefabs. The underlying trash generation system was already part of the project.

**Technologies and Tools:** Unity, ProBuilder, PolyShape, Prefabs, Inspector, Scene Configuration, Git.
