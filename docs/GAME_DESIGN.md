# Jungle Tank Wars — Game Design Brief

> Source of truth for the game vision and scope. Mirrors the Linear project overview so it's
> available in-repo (e.g. for AI agents without Linear access). Keep this updated as design firms up.

## Concept
A 3D tank-combat game built in **Unity** for school. You command a single battle tank fighting
through a series of **jungle missions**: push through choke points, destroy enemy armour and
emplacements, and complete objectives while managing your hull and ammo. It's deliberate, weighty
tank combat — aim, lead your shots, use cover and terrain — **not** a twitch shooter.

It's a jungle-set, **built-from-scratch** homage to the classic mission-based tank shooter
*Desert Thunder*. That game is **inspiration and reference only** — all code, art, levels, and
systems are our own work for the assignment.

## What we take from Desert Thunder
- **Single-tank, mission-based campaign** — discrete objectives: briefing → fight → clear.
- **Weighty tank handling** — momentum, turret traverse independent from the hull, a satisfying
  main-gun shot.
- **Arcade-leaning realism** — readable damage and combat, not a hardcore simulator.

## What makes it ours
- **Jungle theme** instead of desert — dense foliage, rivers, bridges, ambush-friendly cover.
- Our own levels, models, audio, UI, and gameplay code in Unity/C#.
- Scope tuned to a school timeline (below).

## Core gameplay pillars
1. **Drive** — tank movement: hull motion + independent turret aiming.
2. **Fight** — main cannon (with reload), enemy tanks/turrets, destructible-ish targets.
3. **Survive** — health/armour, ammo, simple pickups.
4. **Progress** — a handful of handcrafted jungle missions with clear objectives.

> Build order suggestion: pillar **1 (Drive)** first — a controllable tank unblocks everything else.

## Scope

### In scope (MVP — what we must ship)
- One playable tank: working **drive + aim + shoot + reload**.
- **Basic enemy AI** (e.g. stationary turrets, then simple chasing/firing tanks).
- **2–3 jungle missions** with clear objectives and a win condition.
- **HUD**: health/armour, ammo, current objective.
- **Flow**: main menu → play → win/lose → back to menu.
- **Audio**: engine, cannon fire, hits, basic ambience.
- One polished **PC standalone build** for submission.

### Stretch (only if time allows)
- More enemy types; multiple player tanks or upgrades.
- A boss encounter.
- Simple local split-screen or versus.

### Out of scope
- Online multiplayer.
- Large open world.
- Deep physics/simulation.
- Mobile/console builds.

## Tech
- **Engine:** Unity `6000.0.76f1` LTS, **URP**. **Language:** C#.
- **Platform:** PC (Windows) standalone; runs in-editor on macOS too.
- **Source control:** Git + Git LFS (`github.com/1mp3ctz/JungleTankWars`, private).
- **Assets:** mix of self-made and royalty-free/CC where the assignment allows — track licences.

## Open decisions (fill in as we go)
- Camera: chase-cam vs top-down vs over-the-shoulder?
- Control scheme: WASD + mouse aim (recommended for PC) — confirm.
- Art direction: stylised low-poly vs more realistic? (Low-poly is faster to produce for school.)
- Mission count and themes.
