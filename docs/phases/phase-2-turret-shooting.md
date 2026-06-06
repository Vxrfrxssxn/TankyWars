# Phase 2 — Turret Aim + Shooting + Destructible Target

**Effort:** ~1–1.5 weeks · **Gate to start:** Phase 1 done · **Owner:** Andreas (Viktor reviews)

## Goal
Give the tank an **independently-aiming turret** that fires **physical shells** which destroy a dummy target. This is the signature feel of the genre — the turret must aim separately from where the hull is pointing.

## Deliverables
- `TurretAim.cs`: the turret is a **child object** of the hull; it rotates **only on Y** toward an aim point. The aim point is found by raycasting from the camera through the mouse onto the ground plane. The hull's rotation does **not** drag the turret.
- A `muzzle` empty transform at the end of the barrel (spawn point + forward direction for shells).
- `WeaponSystem.cs`: on click, instantiate a shell at the muzzle and launch it forward; enforce a **fire cooldown** (a simple timer field).
- `Projectile.cs` + a **shell prefab**: a `Rigidbody` shell that moves forward, self-destructs after a few seconds (so shells don't pile up), and (this phase) destroys a target on `OnCollisionEnter`.
- A **destructible target**: a greybox cube that `Destroy()`s itself (or despawns) when a shell hits it.

## Definition of done
- The turret tracks the mouse independently of which way the hull faces.
- Left-click fires a shell **from the muzzle**, in the turret's facing direction.
- A shell hits and destroys the target cube.
- The fire cooldown prevents machine-gun spamming.

## New concept(s) taught
1. **Decoupled child-transform rotation** — rotating a child object on a single axis toward a world point (mouse-ray → ground), independent of its parent.
2. **Instantiate-and-launch projectiles** — extending the `Instantiate`/`Destroy` they already know by giving the spawned object forward velocity, a lifetime, and collision behavior.

> **Why projectiles instead of raycast hitscan?** Hitscan is simpler and never misses due to travel time — but visible, dodgeable shells *are* the whole feel of a tank game, and they teach the collision handling we need for damage in Phase 3. Projectiles are only marginally harder. If shell collisions prove flaky for beginners (fast shells tunneling through thin colliders), the documented fallback is raycast firing — but build it as projectiles first. Expect this phase to be where you hit your first real *"I pressed fire and nothing happened"* debugging session; that's normal and it's where you level up.
