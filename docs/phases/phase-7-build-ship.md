# Phase 7 — Build, Cross-Platform Test & Package for Submission

**Effort:** ~0.5–1 week · **Gate to start:** Phases 4–6 done (a complete, fun, art-passed game) · **Owner:** each builds/tests their own OS; Viktor packages the submission.

## Goal
Produce working standalone builds on **both Windows and macOS (Apple Silicon)** and package the project for school submission. A game that only runs in the editor isn't shippable.

## Deliverables
- **Windows standalone build** (Andreas builds + tests on Windows).
- **macOS Apple Silicon build** (Viktor builds + tests on the M3 Air).
- All scenes added to **Build Settings** in the right order (Bootstrap/Persistent + levels).
- A short **run-instructions** note (how to launch on each OS) in the repo.
- A **gameplay capture** (short recording) for the submission / Linear.
- A **tagged release** (e.g. `v1.0`) marking the submitted build.

## Definition of done
- Both builds **launch and play start-to-finish** (mission 1 → win → … → end) on the target OS.
- **No console/player-log errors** during a full playthrough on either platform.
- The submission package is assembled and the release is tagged.

## New concept(s) taught
Unity **build settings & build process**; per-platform packaging; reading the player log when a build misbehaves (different from in-editor).

## Platform gotchas checklist (do not skip)
- **Each person only trusts a build they ran on their own OS** — don't assume a Mac-built game is fine on Windows or vice-versa.
- **Filename casing:** any `Resources.Load`/string-based asset reference must match the on-disk filename casing exactly — works on Mac, silently breaks on Windows (or the reverse) otherwise.
- **No hardcoded paths / `\` separators** — use `Path.Combine`; this bites at build time more than in-editor.
- **Performance:** confirm a smooth frame rate on the fanless M3 Air specifically (it throttles under sustained load); close heavy background processes while testing the build.
- **Input:** confirm mouse-ray aiming and keyboard driving feel right on both platforms.

> **Don't leave cross-platform testing to the last day.** Do a throwaway build on *both* OSes early (even at the end of Phase 4) so platform surprises surface while there's still time to fix them. The worst place to discover a Windows-only crash is the night before submission. Build early, build often, build on both.
