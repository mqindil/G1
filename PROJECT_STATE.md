# Project state • 15 December 2026

**15 Dec 2026 • J • Integrated clearance, review and first-person checks • base a51f1be** Moved the pump switch to the adult’s side, added dining seating, adjusted stair return routing and delayed new-profile tool access. Persist viewing before Continue so an interruption on the comparison cannot replay a required film. Added first-person camera probes.

**15 Dec 2026 • H–J • Consequence scenes and probes • base 5faedb3** Reused skinned characters with private poses for street collection, distant smoke, a retreating dove, possible untreated-water illness and clinic care. Added isolated inspection scenarios for both first choices, pump escort, review resume, all four films and water retry.

**15 Dec 2026 • G–I • Decisions, recovery and What If • base 503ddc9** Added neutral in-engine choice stills, explicit selection and travel, a trusted-adult request and escorted pump interaction. Existing four handoffs share the consequence player, review cards and retry. The v1 extension saves film history and resumes pending comparisons after successful actions.

**15 Dec 2026 • F • Object lessons • base d92545a** Each paper, plastic bottle and residual wrapper gets its own pickup and matching tray demonstration using the mission props. Added projected object labels, a shape match and a timed correction cue. Extended the inspection window to eight steps.

**15 Dec 2026 • D–E • Guidance and first walk • base 2460ef4** Five reusable ground chevrons share the survey and landing waypoints with the expanded radar. Added a GPS switch, separate points, warm target and family pins. New saves introduce movement, the backpack, destination, radar, route and individual relatives. Old v1 records retain the previous entry.

**15 Dec 2026 • C • Home and restoration ground • base 68e0606** Two upper rooms, furnished study and sleeping spaces, open garden doors with balcony guards over a shaded porch. Trimmed overlapping limestone at the entry. Reused the terrace shader for lawn and paths. Co-located all litter, pool and fig site. Added far-bank strips and inexpensive view-dependent water tint.

**15 Dec 2026 • B • Family portraits • base 14fb7be** Reused Hamza’s fitted eyelids, brows, smile and sculpted hand profiles across the family, preserving glasses, scarf, cap, clothing, rig and existing identifiers. Adjusted gaze, straps, grip and idle attention.

**15 Dec 2026 • A • Grounding and grip • base 397d779** Updated shoe support, controlled descent (0.650 to 0.706 m/s), uneven-ground hip reach and near-hand framing. StairRun and PatioRun record real frame times, knee, ankle, support and grounding in StreetChecks. GripView frames the trowel. Full approved update in MASTER_PROMPT.

## Current source

[6ef4385](https://github.com/mqindil/G1/commit/6ef4385aeb7856ba6fa1dc64fb91e58853a70fe1) on feature/maadi-restoration passed a clean checkout of the remote project. The five previews, updated character, shared family villa, fixed marker and seven numbered object lessons are implemented in source. Existing scene, package, settings and asset metadata match 0846e99. Only Hamza was regenerated. The new BedLessons script has its own metadata. Save version 1 and the existing stage and garden keys remain unchanged. New viewing flags never award items.

[Handover](HANDOVER.md) lists the checkpoints. [Tests](TEST_REPORT.md) separate external and Blender checks from open Unity and Android work. The owner handles Unity uploads.

## Earlier recovery baseline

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

## Adventure update • 14 December 2026

Previous gameplay source `68b1041be9ea1e8d9b4abbbfa46cd86b5ec870a7`. Fast-forward checkpoints and the exact next action are in [HANDOVER.md](HANDOVER.md). Source includes five touch previews, a two-storey villa, reworked Hamza, stable world targets, four numbered 3D lessons, visible soil and equipment storage, and isolated development capture. English remains the primary interface. The 6000.0.58f2 project and URP 17.0.4 remain intact.

External Android, WebGL and development C# checks, recovery, gesture, story, stride and spatial checks passed from a clean local clone. The Unity Editor, Game view, player packages, device acceptance and visual reference comparison remain outstanding. No new cloud build was started.

## Pre-update recovery history

[Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) succeeded on Unity 6000.7.0f1 from `f46a9adf6a1af242f84d1604f590de4299e951df` on feature/maadi-restoration. The 38.37 MB artifact is listed in Unity Build Automation. Signing and device acceptance are pending. See NEXT_STEPS.md.

The full briefs, implementation decisions, known gaps and restoration guide are now tracked at repository root. All 92 missing metadata files were added and the local Android package identifier aligned with build 11. Verify save integrity and packaging next.

Updated play candidate after 345bf11. The first map pin targets the garden while the door remains interactive. Backpack switches reattach items in transit. The time-lapse uses the character grip solver. Checkpoints retain the previous validated state. A stable survey reuses its route field. See TEST_REPORT for source coverage.

Follow-up after 178bbbd. The recycling results appear as supplies at the nursery after a later harvest. Journal notes show these supplies and the clear drain and collected tank after lunch. Contact heights, walking to handoff, dynamic station guidance and retry cues were adjusted. No phone acceptance yet.

A fresh network clone of f46a9ad passed git fsck, the recovery and gameplay checks, both standalone compile configurations and Arabic regeneration. See TEST_REPORT. This is the source requested for build 12.
