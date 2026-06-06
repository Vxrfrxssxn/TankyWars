# Phase 4 — VERTICAL SLICE (one fun level, objective, win/lose, HUD)

**Effort:** ~1.5–2 weeks · **Gate to start:** Phase 3 done · **Owner:** Viktor owns `Persistent`/managers, Andreas owns `Level_01`; integrate in a short pairing session.

## Goal
Turn the pieces into a **genuinely playable 30–60 second mission**. This is the project's **make-or-break milestone**: if we hit it, we have a gradeable, shippable game even if everything after slips.

## Deliverables
- **`Level_01` greybox scene** (Andreas): ~60×60 units, a few cover blocks, player spawn point, one enemy, an objective marker. Geometry only — no managers in here.
- **`Persistent` scene** (Viktor), loaded additively and never unloaded:
  - `GameManager.cs`: holds game state (`enum GameState { Playing, Won, Lost }`), loads/reloads scenes, raises `OnGameWon` / `OnGameLost`.
  - `MissionManager.cs`: knows the current objective ("destroy all enemies"), counts living enemies by subscribing to their `Health.OnDied`, subscribes to the player's death; tells `GameManager` when the objective is met or the player dies.
  - `HUD` Canvas: health bar, objective text, win panel, lose panel — all driven by **subscribing to events** (no per-frame polling of other scripts).
- **Additive scene loading**: a `Bootstrap` (or `GameManager`) loads `Persistent` + `Level_01` together.

## Definition of done
- Launch → play → **win** when the enemy dies, **or lose** when the player dies → the matching panel appears → you can **restart**.
- The HUD shows live health and the current objective text.
- **Both members confirm it's fun-ish and bug-free on their own OS.**
- No console errors across a full play-win and play-lose cycle.

## New concept(s) taught
1. **Additive scene loading** (`SceneManager.LoadScene(..., LoadSceneMode.Additive)`) — and why splitting "persistent systems" from "level geometry" is what lets two people work without scene conflicts.
2. **UI / Canvas driven by events** — the HUD *subscribes* to `OnGameWon`/`OnGameLost`/health-changed instead of reaching into the managers every frame. This is the events lesson from Phase 3 paying off in the UI layer.

> **This is the milestone that matters most — protect it.** Do not start Phase 5 content or any art until the slice is fun and stable. If the deadline tightens, *everything else can be cut but this*. The integration (Andreas's level meeting Viktor's managers) is the one place you'll both touch shared wiring — do it together in one sitting, on one branch, with a clear hand-off, rather than poking at it in parallel.
