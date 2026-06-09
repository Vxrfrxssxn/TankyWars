# CLAUDE.md — AI agent guidance for Tanky Wars

This is a Unity (URP, C#) game project — **Tanky Wars**. This file tells an AI
coding agent how to work in this repo **safely**.

The full, tool-agnostic onboarding lives in **AGENTS.md** — read it before doing anything:

@AGENTS.md

## Context

- Unity **`6000.0.76f1` (LTS)**. **Do not suggest upgrading the Unity version.**
- 3D mission-based tank game, **school project**. **Third-party assets are allowed**
  (Unity Asset Store, CC0/CC-BY models, maps, audio, VFX) **when the license permits
  the use and the source is credited in `CREDITS.md`.** Prefer the team's **own
  gameplay code** — it's a programming course; the learning and grade are in the code.
  Verify each asset's license before importing; no unlicensed/uncredited copying; never
  commit an asset whose license forbids redistribution into a shared repo.
- Authors are **beginners** (Unity Junior Programmer Pathway ~Unit 4). Write
  **simple, readable, well-commented** C#. Explain the "why" of any new concept
  (events, ScriptableObjects, state machines). Do not introduce advanced patterns,
  DI frameworks, async, or heavy abstractions unless the plan calls for them.
- This is a **two-person, mixed-OS (macOS + Windows)** project synced via Git + Git LFS.

## What you may do

- Write/modify C# scripts under `Assets/Scripts/` following the conventions below.
- Propose prefab/script structures and explain in-editor wiring steps (you cannot
  perform Inspector wiring — give clear, numbered manual steps for a human).
- Suggest greybox setups using Unity primitives.
- Help debug errors, write small tests for pure C# logic, and review diffs.

## What you must NOT touch / do

- **Do not hand-edit `.unity` scene, `.prefab`, or `.meta` files** — Unity owns their
  YAML and hand-edits cause corruption and merge conflicts. Describe changes for a
  human to apply in the editor instead. Always commit a `.meta` with its asset.
- Do not commit or generate `Library/`, `Temp/`, `Build/`, `Logs/`, `UserSettings/`.
- External assets are allowed with a permissive license + a `CREDITS.md` entry; verify
  the license before importing. Gameplay code should be the team's own.
- Do not switch the render pipeline, input system, or Unity version without the
  team explicitly deciding so in the plan.
- Do not add networking, NavMesh, save systems, or other out-of-scope features
  (see `docs/GAME_DESIGN.md` non-goals).
- Do not refactor across many files in one change — keep diffs small and reviewable.
- Do not `git push --force`; use feature branches + PRs. Never commit secrets.

## Code conventions

- One responsibility per script; files 200–400 lines (800 max); functions < ~50 lines.
- Movement: Rigidbody `MovePosition`/`MoveRotation` in `FixedUpdate`.
- Firing: projectile shells (Rigidbody + `OnCollisionEnter`); raycast only as
  documented fallback.
- Damage via direct `Health.TakeDamage(int)`; game-state signals via C# `event`
  (`OnDied`, `OnGameWon`, `OnGameLost`) — subscribe in `OnEnable`, unsubscribe in `OnDisable`.
- Enemy AI is a hand-rolled `enum`-based state machine (`switch` in `Update`). No NavMesh.
- New binary asset types must be added to `.gitattributes` (LFS) before committing.
- No hardcoded paths; match asset filename casing exactly (macOS vs Windows).
- No leftover `Debug.Log` spam in committed code.

## Core scripts (intended responsibilities)

| Script | Responsibility |
|---|---|
| `TankController` | Hull drive/rotate from input (Rigidbody). |
| `TurretAim` | Rotate turret child toward aim point. |
| `WeaponSystem` | Spawn projectile from muzzle with cooldown. |
| `Projectile` | Move, detect hit, apply damage, self-destruct. |
| `Health` | HP, `TakeDamage`, `OnDied` event, hit feedback. |
| `EnemyAI` | State machine: patrol → detect → aim → fire. |
| `MissionManager` | Track objective progress, decide win. |
| `GameManager` | Game state, scene loading, win/lose events. |
| `HUD` | Health bar, objective text, win/lose panels (event-driven). |
| `MissionData` (SO) | Mission config asset (Phase 5+). |

## Build / verify steps

- Verification is **in-editor Play mode**, not a CLI build, during development.
- After a code change, instruct the human to: enter Play mode, reproduce the phase's
  acceptance check (see plan in README / GAME_DESIGN), confirm no console errors.
- Platform builds: macOS (Apple Silicon) built/tested by Viktor; Windows by Andreas.
  Each only trusts a build run on their own OS.

## Git

- Branch per feature (`feature/<name>`), small conventional commits
  (`feat:`, `fix:`, etc.), PR reviewed by the other person. Never self-merge to `main`.
- Always commit `.meta` with its asset. Big binaries via LFS. Game vision + scope:
  **docs/GAME_DESIGN.md** — prefer the MVP scope; ask before exceeding it.

## When unsure

State the assumption, recommend a beginner-friendly default, and ask. Prefer the
smallest change that's verifiable in-editor. Teach as you go.
