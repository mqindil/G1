# Issues and limitations

## Release checks

- The restored checkout has no licensed Unity Editor or connected Android test device. A clean compile against external module references only covers C# types. Obtain real build evidence, run both languages on a mid-range phone and record frame times, memory, terrain contact and camera motion. Use NEXT_STEPS.md for the route.
- Unity Cloud and the local editor have historically used different Unity versions. Local export now uses the Android 11 app ID. Signing and version code still need device verification. Preserve install continuity by checking identity and signing before distributing an update. Never uninstall a user's saved profile to resolve a signing issue.
- [Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) was queued for the feature branch. Check that run for checkout, completion and build errors before considering other requests. Latest free allowance is account-specific. If insufficient, use local licensed infrastructure or wait for included minutes. Never buy credits automatically.
- Packaging rights for some inherited art and sound lack an independent source ledger. See ARCHITECTURE.md. Resolve before wider release.

## Candidate-specific risks found during recovery

- Recovery added 92 previously missing metadata files. Run Recovery.py to check the GUID set before importing. Confirm generated textures and audio settings in Unity.
- A saved delivery route and a failed choice need testing after restart. Verify recovery if the primary JSON is damaged. Do not replace the good fallback with invalid JSON.
- Verify the large route view, physical delivery distance, repeated touch, active tool hand overlap, first-person grip and NPC interference. The grid can temporarily fail when a moving resident blocks the nearest target. A rendered line is insufficient evidence of a walkable passage.
- Review the demonstration of plant care, clock timing, sleep and hand-to-object contact in actual playback. The procedural visual treatment is still subject to art review.
- Check the new nursery supplies and both journal callbacks after a later harvest and lunch. Confirm readability with both messages present. Full levels 4–10, teacher validation and performance acceptance remain outstanding. Level names or icons do not imply playable content.

Append dated fixes or move resolved issues to CHANGELOG and TEST_REPORT. Record the affected revision and distinguish a static risk from an observed runtime failure.
