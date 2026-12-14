# Issues and limitations

## Release checks

- The restored checkout has no licensed Unity Editor or connected Android test device. A clean compile against external module references only covers C# types. Obtain real build evidence, run both languages on a mid-range phone and record frame times, memory, terrain contact and camera motion. Use NEXT_STEPS.md for the route.
- Unity Cloud and the local editor have historically used different Unity versions. The local Android export script also selected a different application ID from Android 11. Preserve install continuity by checking identity and signing before distributing an update. Never uninstall a user's saved profile to resolve a signing issue.
- At interruption, the build dialog had the feature branch selected. Inspect history for an existing request before starting a build. Latest free allowance is account-specific. If insufficient, use local licensed infrastructure or wait for included minutes. Never buy credits automatically.
- Packaging rights for some inherited art and sound lack an independent source ledger. See ARCHITECTURE.md. Resolve before wider release.

## Candidate-specific risks found during recovery

- Legacy metadata was incomplete for some editor scripts, resource text, sounds and Arabic textures. Supply missing metadata while preserving every checked-in GUID. Validate in a clean clone.
- A saved delivery route and a failed choice need testing after restart. Verify recovery if the primary JSON is damaged. Do not replace the good fallback with invalid JSON.
- Verify the large route view, physical delivery distance, repeated touch, active tool hand overlap, first-person grip and NPC interference. The grid can temporarily fail when a moving resident blocks the nearest target. A rendered line is insufficient evidence of a walkable passage.
- Review the demonstration of plant care, clock timing, sleep and hand-to-object contact in actual playback. The procedural visual treatment is still subject to art review.
- Later benefits of decisions require visible callbacks. Full levels 4–10, teacher validation and performance acceptance remain outstanding. Level names or icons do not imply playable content.

Append dated fixes or move resolved issues to CHANGELOG and TEST_REPORT. Record the affected revision and distinguish a static risk from an observed runtime failure.
