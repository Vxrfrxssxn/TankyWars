# Phase 5 — Content: 2–3 Short Missions + Mission System

**Effort:** ~1.5–2 weeks · **Gate to start:** Phase 4 vertical slice fun & stable · **Owner:** Andreas (`Level_02`), Viktor (`Level_03` + `MissionData` plumbing)

## Goal
Add two more levels and a **clean, data-driven** way to define missions, so missions are content (data) rather than code — and so each person can author a mission without touching shared scenes.

## Deliverables
- **`Level_02`** (Andreas) and **`Level_03`** (Viktor): two new greybox levels with different layouts and objectives. Each scene is owned by one person → no scene-merge conflicts.
- **Second objective type:** "destroy the target structure" (a depot/radar prop with a `Health`). Combined with "destroy all enemies", that's enough variety for three missions.
- **`MissionData` (ScriptableObject):** a data asset per mission holding `objectiveType`, `targetCount` (or target reference), `sceneName`, and `introText`.
- **`MissionManager` updated** to read the current `MissionData` and decide win conditions from it (no hardcoded per-level logic).
- **Level-to-level progression:** win mission 1 → load mission 2 → 3 → end screen.

## Definition of done
- Player completes mission **1 → 2 → 3** with different objectives and layouts.
- Missions are defined as **data assets in `Assets/Missions/`**, not hardcoded in scripts.
- Adding a (future) mission means creating one new `MissionData` asset + one new owned `Level_0X` scene — touching no existing scene.

## New concept(s) taught — one, and it earns its place
**ScriptableObjects.** Taught as: *"a data container you create and edit in the Inspector like a config file, that lives as its own `.asset` file."* Why it's worth the new concept here specifically:
- Without it, each mission's config gets hardcoded into scripts or duplicated across scenes — brittle and **merge-hostile**.
- With it, each mission is a separate asset file → **zero scene-merge conflicts**, clean ownership, and you can tweak a mission's objective/text without recompiling.

This is the one "advanced" concept in the whole project that **directly pays for itself in collaboration**, which is exactly why we introduce it now and not earlier.

> **Commit to 2, build for 3.** The 3rd mission is the **first thing to cut** if the deadline tightens — and that's fine, because the mission *system* (the ScriptableObject plumbing) is the real deliverable; a third level is just one more data asset. Don't invent a third objective type unless it's nearly free; two objective types across three layouts already feels like a real campaign.
