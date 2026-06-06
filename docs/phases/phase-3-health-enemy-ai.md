# Phase 3 — Health/Damage + One Enemy with Simple AI

**Effort:** ~1.5–2 weeks (the heaviest learning phase — budget the most slack) · **Gate to start:** Phase 2 done · **Owner:** Viktor (Health + events), Andreas (EnemyAI). Pair-program this one.

## Goal
Add a reusable **health/damage system** and **one enemy tank** that patrols, detects the player, aims, and fires back. After this phase, combat is a real two-way fight.

## Deliverables
- `Health.cs` (lives on anything destructible — player, enemy, target):
  - `int currentHP`, `maxHP`; `TakeDamage(int amount)`.
  - A C# event `public event Action OnDied;` raised at zero HP.
  - Simple **hit feedback** (brief color flash / scale pop).
- `Projectile.cs` updated: on hit, find a `Health` on the thing it struck and call `TakeDamage(...)` (instead of just destroying it). Friendly fire decision: shells damage anything with `Health` that isn't their owner.
- **Enemy tank prefab**: reuses `TurretAim` and `WeaponSystem` from Phase 2 (proof the prefab/component design pays off).
- `EnemyAI.cs`: a hand-rolled state machine —
  - `enum State { Patrol, Engage }` with a `switch` in `Update`.
  - **Patrol:** idle, or `MoveTowards` between two hand-placed waypoint transforms.
  - **Detect:** if player within `detectRange` → `Engage`.
  - **Aim:** rotate the enemy turret toward the player (reuse `TurretAim` logic with a target instead of the mouse).
  - **Fire:** shoot on cooldown while roughly aimed; return to `Patrol` if the player escapes range.

## Definition of done
- Player can destroy the enemy; the enemy can damage and kill the player.
- Enemy detects the player within range, aims its turret, and fires back; disengages when the player leaves range.
- Both player and enemy deaths fire `OnDied`; the game does *something* visible on each (e.g. enemy despawns, player death will hook into lose state in Phase 4).
- `Health` is generic enough to drop onto a target, a tank, or a future depot with no code changes.

## New concept(s) taught — two, deliberately
1. **C# events / delegates.** Taught with the concrete *why*: `Health` needs to **announce** "I died" without knowing who cares (the HUD? the mission manager? both?). `public event Action OnDied;` + subscribe in `OnEnable`, **unsubscribe in `OnDisable`** (so destroyed objects don't leave dangling handlers). This replaces the beginner anti-pattern of every script reaching across the scene with `GetComponent`.
2. **A hand-rolled state machine.** "Enemy AI" demystified: it's an `enum` state variable and a `switch` you re-evaluate each frame. No framework, no NavMesh.

> **No NavMesh — on purpose.** The enemy either sits still (a free "stationary turret" variant: same script, movement disabled) or walks between two hand-placed waypoints with `MoveTowards`. NavMesh adds real difficulty and our levels don't need pathfinding around obstacles. Defer it; probably never add it. **This phase is where the project's learning curve peaks** — events and state machines are both new. Pair-program it, keep `Health` and `EnemyAI` in separate files (clean ownership split), and treat the code review as a teaching session.
