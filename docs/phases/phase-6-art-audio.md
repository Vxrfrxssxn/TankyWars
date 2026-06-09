# Phase 6 — Art Pass: Low-Poly Environment + Tank + Audio (time-boxed)

**Effort:** ~1–2 weeks, **hard time-boxed** · **Gate to start:** all gameplay done & fun in greybox (Phases 4–5) · **Owner:** whoever is the stronger/more-interested visual person leads; the other keeps fixing gameplay bugs.

## Goal
Make the game *look* like a finished tank game without changing how it *plays*. Replace greybox primitives with self-made or licensed low-poly art and add light audio/VFX — credit any third-party assets in [CREDITS.md](../../CREDITS.md); gameplay code stays our own.

## Deliverables
- **Low-poly tank model(s)** — realistically just stretched boxes + cylinders with good materials; a tank does not need to be a sculpt.
- A **small prop kit (3–5 props max, reused everywhere):** e.g. tree, rock, hut/depot, sandbag/crate. Reuse beats variety.
- **Materials / flat-color or vertex coloring** to sell the look cheaply.
- *Optional, if time:* simple **muzzle flash + explosion particles**, and a few **sounds** (cannon fire, hit, engine) via `AudioSource`.
- Models/textures committed via **Git LFS**; keep them small (watch the ~1 GB LFS budget).

## Definition of done
- Levels read as a real place, not grey boxes, while **playing identically** to the greybox build (no gameplay regressions).
- Frame rate stays fine on Viktor's fanless M3 Air (keep poly counts and texture sizes low).
- Any third-party assets are properly licensed and credited in [CREDITS.md](../../CREDITS.md); gameplay code is ours.

## New concept(s) taught
Basic **Blender low-poly modeling** + **Unity materials**. Optional stretch: particle-system basics and `AudioSource`/`AudioClip`.

> **Be brutally honest about art time.** Neither of us is an artist, and original low-poly modeling is a whole separate skill — it is the single most likely thing to eat the deadline. So: **time-box it hard (~1.5 weeks)**, lean on primitive-based models and a tiny reused prop kit, and accept *"stylized simple"* over *"pretty."* If the clock runs out, **"greybox with nice materials and a coat of color" is a perfectly acceptable shipping state** — because the game was already *done and fun* in Phase 4. Art is polish layered on a finished game, never a prerequisite for one. While the art lead models, the other person should be squashing gameplay bugs and prepping Phase 7 builds, not blocked.
