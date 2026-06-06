# Phase 1 — Tank Hull Movement (greybox, flat ground)

**Effort:** ~0.5–1 week · **Gate to start:** Phase 0 done · **Owner:** Viktor

## Goal
Drive a cube-and-cylinder "tank" around a flat plane with satisfying **tank-style controls** (forward/back drives the hull; left/right rotates the hull). This is gameplay pillar #1 — a controllable tank unblocks everything else.

## Deliverables
- A `Plane` ground object (greybox, no art).
- A **player-tank prefab** built from primitives: a box hull, a cylinder/box turret base (turret aiming comes in Phase 2), a `Rigidbody`, and a collider.
- `TankController.cs`:
  - Reads input in `Update` (cache it), applies movement in **`FixedUpdate`**.
  - Drives with `Rigidbody.MovePosition` (forward/back along the hull's facing).
  - Rotates with `Rigidbody.MoveRotation` (left/right yaw).
  - Tunables exposed as `[SerializeField] private float moveSpeed; turnSpeed;`.

## Definition of done
- WASD (or arrows) drives forward/back and rotates the hull smoothly and predictably.
- No jitter, no tunneling through the ground, no fighting the physics engine.
- Feels controllable to *both* members; runs identically on Mac and Windows.

## New concept(s) taught
**Physics-based movement with Rigidbody** (`MovePosition`/`MoveRotation` in `FixedUpdate`) and *why* you read input in `Update` but move in `FixedUpdate`. The key lesson: **don't write `transform.position` on an object with a Rigidbody + collider** — it causes the classic beginner tunneling/jitter bug. Move *through* the physics engine, not around it.

> **Why Rigidbody and not a CharacterController or raw transform?** Our shells and collisions use physics anyway, and mixing transform-movement with physics colliders is the #1 beginner movement bug. A `CharacterController` is built for humanoids and complicates projectile physics. Rigidbody `MovePosition`/`MoveRotation` is the boring, correct, beginner-safe choice. If physics genuinely fights us later, transform movement is the documented fallback — but try it the right way first.
