# Project state • 14 December 2026

Active source is feature/maadi-restoration. Fetch the live branch head for the latest commit. main remained at ae2c2c2. Work recovered from adff148, tree 322363e1c08016e2264c9ad591ef901fd464411a. GitHub and local contents matched after the first interruption. This is the first full two-mission source candidate. Prior verified Android packaging is build 11 from ccf75b0, Unity 6000.7.0f1, 38.39 MB. No device acceptance is recorded.

| Area | Present at recovery | What still needs proof |
| --- | --- | --- |
| Home and navigation | Furnished villa with opening door, live controller, one adaptive route, mini and large maps | First-person clearance, free movement, NPC blocking, camera transitions |
| Cleaning | Six pickup IDs, three trays, shape-matched sorting, retained waste, gloves and grabber | Contact, reach at every angle, tool visibility, tutorial legibility |
| Water | Separate pump, adult, sealed trolley, sliding fill gauge, independent irrigation dose | Tank transfer, sound and intake animation on device |
| Tree | Dig, place, cover, fill, water, dusk, sleep, visit, four-week montage | Visual continuity, scale, movement, night visibility and player comprehension |
| Waste | Four decisions and eight route outcomes with simulations and handoffs | Real interactions, carrying and retry clarity, route cancellation and touch input |
| Progress | Checkpoints, previous-save fallback, unique rewards, six sorted items retained, legacy garden and local challenge | Force-close on device, upgrade from previous release, deferred benefits in later stories |
| Quality | External C# checks, geometry review, new Arabic atlas | Unity Play Mode, APK launch, frame times, allocations, temperature, mobile readability |
| Curriculum | Condensed Growing Green Habits proposal reviewed. New story is an adaptation. | Teacher validation and later levels. Stops 4–10 are locked. |

## Immediate work

[Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) succeeded on Unity 6000.7.0f1 from `f46a9adf6a1af242f84d1604f590de4299e951df` on feature/maadi-restoration. The 38.37 MB artifact is listed in Unity Build Automation. Signing and device acceptance are pending. See NEXT_STEPS.md.

The full briefs, implementation decisions, known gaps and restoration guide are now tracked at repository root. All 92 missing metadata files were added and the local Android package identifier aligned with build 11. Verify save integrity and packaging next.

Updated play candidate after 345bf11. The first map pin targets the garden while the door remains interactive. Backpack switches reattach items in transit. The time-lapse uses the character grip solver. Checkpoints retain the previous validated state. A stable survey reuses its route field. See TEST_REPORT for source coverage.

Follow-up after 178bbbd. The recycling results appear as supplies at the nursery after a later harvest. Journal notes show these supplies and the clear drain and collected tank after lunch. Contact heights, walking to handoff, dynamic station guidance and retry cues were adjusted. No phone acceptance yet.

A fresh network clone of f46a9ad passed git fsck, the recovery and gameplay checks, both standalone compile configurations and Arabic regeneration. See TEST_REPORT. This is the source requested for build 12.

## Adventure update

Added 19 development scenarios, temporary save isolation, frame capture and diagnostics. Pinned the free garden objective independently of proximity, zoomed the villa radar, added a map preview pin and progress labels, aligned the desk with the window and expanded gesture and target checks. Base 24f753e. Open Growing Street → Inspect Courtyard in Unity 6000.0.58f2 and run LobbyPlay, then all entries in BUILD_GUIDE.md. Android 12 is historical. No new build requested.
