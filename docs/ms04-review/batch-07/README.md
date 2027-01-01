# MS-04 · Batch 7 verification checklist

[Current handover](../../../HANDOVER.md) · [Owner review and historical notes](owner-review.md) · [تجربة الموبايل](phone.md)

## Source changes

The saved C01 reward already follows completion of the drain task. The old stamp UI waited until the end of the weeks montage. Lesson 9 now presents the existing award at the pump checkpoint. The five-item route reaches the old collection task with zero deliveries, so the old envelope heading and 0/4 were showing a later task. The new heading is derived from the existing checkpoint. The six-item route is preserved.

The generator in `GrowingStreetUnity/ArtSource/expressions.py` produces painted portrait atlases. Facial masks drive shading and four additional blendshapes. Speech movement is approximate. The sunset study changes only the home garden, with a local soil material and a combined flower border. Disable `sunsetStudy` in GardenSunset.cs to turn it off. Keep all other presets unchanged.

## Evidence still required

- Use the two existing push jobs together. Inspect G1 and G6 Onboarding and Reopen logs. Each second process uses its own grade's saved files. Confirm Stamp before PlantKit play, DayEnd after the montage, both watering rows and Pour, gesture visibility, and Complete and Reopen in the correct language. Verify that an existing six-item save still plays.
- Review player pairs OldFace/Face for Junior, Hamza, Senior, Omar, Grandma, Grandpa, Vendor, Walker and Neighbour. Inspect Saeed and Omar dialogue. Compare EarlierSunset to L-DYNYardSunset. Use the metrics log and APX.csv for the same camera. Record the actual draw and triangle counts. Enforce 150 and 220,000 respectively. A Linux player cannot establish the 30 FPS Android target.
- Record G1-watch and G6-watch counts. Check each candidate against the logged time and location. The monitor samples deformed vertices, solid colliders, torso bounds, line of sight, movement and voice cues. It can miss brief intersections, objects without colliders and non-convex surfaces. Exact TTS and lip timing are unverified.
- The developer menu, phone recorder and native provider are diagnostic only. CS-01, CS-02 and CS-05 can use the available sequences. Other films are explicitly unavailable. C03–C12 use existing activity models. Test jumps, scene reload, recovery, the 30-second bug window and sharing. Never put a real phone report into this repository.
- After owner authorization, green checks, screenshot review and resolution of signing continuity, activate the one-use template by copying `ci/android/zar3a-ms04-phone.yml` to `.github/workflows/zar3a-ms04-phone.yml` in a dedicated commit containing `[ms04-phone]` on this branch. The template does nothing in ci/android. It checks the MS-03 certificate before publishing. An unrelated debug key fails this check. Do not retry or instruct the owner to uninstall. Update the handover and pause for phone review.

## Local verification

Blender loaded the nine models for portrait inspection. The paired localization probe, portrait asset checks, recording-inbox regression and isolated staging of the Linux comparison project passed locally. Actual Unity rendering, C# compilation, runtime monitoring and Android testing remain pending.
