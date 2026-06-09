# Tanky Wars — Game Design

> Source of truth for the game vision and scope. Mirrors the Linear project overview so it's
> available in-repo (e.g. for AI agents without Linear access). Keep this updated as design firms up.

## Vision

A 3D, mission-based tank-combat game set on a battlefield — a self-built homage to the
classic mission-based tank shooter genre (*Desert Thunder* is **inspiration and
reference only**). You drive a tank, aim an independently-rotating turret, destroy
enemy tanks and targets, and complete mission objectives across a handful of short
levels.

**This is a school project — a programming course, so the gameplay code is our own.**
Third-party **assets** (Asset Store, CC0/CC-BY models, maps, audio, VFX) are allowed
when the license permits it and the source is credited in [CREDITS.md](../CREDITS.md).
No unlicensed or uncredited copying.

We are two beginners (Unity Learn Junior Programmer Pathway, ~Unit 4). The design
is deliberately small so we actually finish. We optimize for *learning* and
*shipping*, not for scope.

## Core loop

```
Spawn in level → read objective → drive + aim + shoot, avoid damage
→ complete objective → WIN screen → next mission
(player health hits zero → LOSE screen → retry)
```

## The tank (player)

- **Hull**: drives forward/back; rotates left/right (tank-style controls).
- **Turret**: a child object that aims independently of the hull, toward where the
  mouse points (raycast onto the ground). This decoupled turret is the signature
  feel of the genre and the mechanic we must nail.
- **Cannon**: fires a shell on click, with a short cooldown (reload).
- **Health**: visible on the HUD; takes damage from enemy fire; death = lose.

### Movement & firing approach

- **Movement:** Rigidbody-based (`MovePosition` / `MoveRotation` in `FixedUpdate`).
  Consistent with physics-based projectiles; avoids beginner tunneling/jitter bugs.
  We do not simulate real tracks — we fake convincing tank movement.
- **Firing:** physical projectile shells (Rigidbody + `OnCollisionEnter`), not
  hitscan raycast. Visible, dodgeable shells are the whole feel. Raycast is a
  documented fallback if projectile collisions prove unreliable.

## Enemies

- **MVP:** one enemy tank type, driven by a small hand-rolled state machine:
  - **Patrol** — idle or move between two hand-placed waypoints.
  - **Detect** — player within range → switch to engage.
  - **Aim** — rotate turret toward the player.
  - **Fire** — shoot on cooldown while aimed; return to patrol if player escapes.
- **Free variant:** a stationary turret (same script, movement disabled) gives a
  second "enemy type" with almost no extra work.
- **No NavMesh** in the MVP. Enemies move via simple `MoveTowards` between
  waypoints. NavMesh is only considered if a later mission genuinely needs smart
  obstacle navigation (default: never).

## Objectives, win & lose

- Objective types: **"Destroy all enemies"** and **"Destroy the target structure"**
  (a depot/radar prop). Enough variety for three missions.
- **Win:** objective complete → win panel → next mission or menu.
- **Lose:** player health ≤ 0 → lose panel → retry.

## The setting

Low-poly greenery: gentle terrain, blocky trees, rocks, and a few structures (huts,
depot, sandbags) used as cover. The setting is *visual flavor and cover*, not a
physics playground. **All gameplay is built and validated in greybox (primitives)
first**; the environment art arrives only in the art phase. Art never blocks gameplay.

## The vertical slice (first playable milestone)

The first milestone we commit to:

- One player tank, one enemy tank.
- One small greybox level (~60×60 units) with a few cover blocks.
- One objective: destroy the enemy.
- Working shoot / damage / death.
- Win and lose panels.
- A HUD showing health and objective text.

If that is fun for ~30 seconds, the game works. Everything else builds on it.

## Content target

- **Commit:** vertical slice + 2 additional short missions (3 levels total).
- **Stretch:** a 4th mission, a 2nd enemy type, audio/VFX, a polished menu.
- Missions are defined as **ScriptableObject data assets** (objective type, target
  count, scene name, intro text) so each can be authored without touching shared
  scenes.

## Technical architecture

Small, single-responsibility scripts. Direct method calls for damage; C# events for
game-state signals (death, win, lose).

### Scene structure (additive — to reduce merge conflicts)

- `Bootstrap` — loads `Persistent` + a level scene. Tiny.
- `Persistent` — `GameManager`, `MissionManager`, HUD canvas, audio. Loaded once,
  never unloaded. **Owned by Viktor.**
- `Level_01`, `Level_02`, `Level_03` — geometry, spawn points, enemy placements,
  objective markers. **Each level owned by one person at a time.**

Why additive: only one person edits a given level scene, and shared systems live in
a separate scene that rarely changes. Two people almost never touch the same
`.unity` file. This is the single most important collaboration decision.

### Core scripts

| Script | Responsibility | Lives on |
|---|---|---|
| `TankController` | Hull movement: read input, drive/rotate the hull (Rigidbody). | Player tank prefab |
| `TurretAim` | Rotate turret child toward aim point (mouse ray / target). | Player + enemy tank prefabs |
| `WeaponSystem` | Spawn projectile from muzzle, enforce fire cooldown. | Player + enemy tank prefabs |
| `Projectile` | Move forward, detect hit, apply damage, destroy self. | Shell prefab |
| `Health` | Track HP, take damage, fire `OnDied` event, hit feedback. | Anything destructible |
| `EnemyAI` | State machine: patrol→detect→aim→fire. Drives TurretAim + WeaponSystem. | Enemy tank prefab |
| `MissionManager` | Knows the current objective, tracks progress, decides win. | Persistent scene |
| `GameManager` | Game state (Playing/Won/Lost), scene loading, pause. | Persistent scene |
| `HUD` | Show health, objective text, win/lose panels (event-driven). | Persistent canvas |
| `MissionData` (ScriptableObject, Phase 5) | Designer data: objective type, target count, scene name, intro text. | Asset files |

### How they communicate

- **Input → movement:** `TankController` and `TurretAim` read Unity Input each
  frame. No events needed.
- **Damage:** `Projectile` finds a `Health` on what it hit and calls
  `health.TakeDamage(n)`. Direct call — simple and robust.
- **Death/win/lose:** `Health` raises a C# `event` (`OnDied`). `MissionManager`
  listens for enemy deaths and the player's death; when the objective is met it
  tells `GameManager`, which raises `OnGameWon`/`OnGameLost`; `HUD` listens and
  shows panels. Events here prevent tight coupling between unrelated systems.

```
            Input (keyboard/mouse)
                    |
         +----------+-----------+
         v                      v
   TankController          TurretAim ---> aims muzzle
   (hull drive/rotate)         |
                               v
                        WeaponSystem --(spawn)--> Projectile
                                                     |
                                          (on hit) calls TakeDamage()
                                                     v
                                                  Health
                                                     | OnDied (event)
                        +----------------------------+
                        v
                  MissionManager  --(objective met)--> GameManager
                  (counts enemies)                        |
                                                  OnGameWon/OnGameLost (events)
                                                          v
                                                        HUD (panels, health bar)

  Scenes:  [Persistent: GameManager, MissionManager, HUD]  +additive+  [Level_0X geometry]
```

## Tech

- **Engine:** Unity `6000.0.76f1` LTS, **URP**. **Language:** C#.
- **Platform:** PC standalone (Windows for submission); also builds/runs on macOS
  (Apple Silicon).
- **Input (MVP):** old Input Manager (already known, fewer new concepts). Revisit
  only if we hit a wall.
- **Source control:** Git + Git LFS (`github.com/1mp3ctz/TankyWars`, private).
- **Packages:** keep minimal — TextMeshPro (HUD) ships with Unity; no NavMesh
  package unless Phase 5 forces it.

## Out of scope (we say no now)

Multiplayer/networking, NavMesh (unless proven necessary), save/load, settings
menus, cutscenes/story/dialogue, procedural generation, destructible terrain,
realistic tank physics, mobile/console builds, inventory/upgrades/multiple weapons.

## Cut order (under deadline pressure)

1. Drop the 3rd mission → ship 2 missions.
2. Shrink the art pass to "nice materials on greybox."
3. **Never cut the vertical slice (Phase 4).**

## Open decisions (confirm as we go — defaults recommended)

1. **Render pipeline:** URP (default — modern, good low-poly look). Decide once, never switch.
2. **Input:** old Input Manager (default — simpler, known).
3. **Movement:** Rigidbody `MovePosition`/`MoveRotation` (default).
4. **Firing:** projectile shells (default); raycast is the fallback.
5. **Mission count:** build for 3, commit to 2.
6. **Objective types:** "destroy all enemies" + "destroy the depot."
7. **NavMesh:** NO for MVP.
8. **Audio/VFX:** nice-to-have in Phase 6, cuttable.
9. **Main menu:** minimal (title + Start + Quit).
10. **Art lead:** whoever's more interested in visuals; the other holds gameplay bug-fixing.
11. **School deadline:** *must be confirmed* — the whole phase→calendar mapping and cut
    decisions depend on it.
12. **Weekly hours each:** assumed ~6–10 hrs/week part-time; confirm.
