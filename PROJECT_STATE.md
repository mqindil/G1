# Project state • 15 December 2026

**V2 • NAV-01, STATE-01, CHOICE-02, MOTION-01 • from 83c4884** Checked the first turn from the actual player position against expanded footprints. Made the comparison redraw after repeated graphics losses. NileWalk now starts at the pump observation area. Added RiverRecovery through contextual Dump, retry, assisted pumping and planting. Out-and-back traces now reject incomplete travel. Continuous planar steering initially cut the pump pedestal at 24 Hz. All ten traces on both trolley layouts at five rates now pass, including a traffic hold. 1300 route pairs, the full console suite and Android, WebGL and development reference compiles passed. Unity pending.

**V2 • WORLD-02 • from 4dc6b1c** Grouped low rooftops near the river and varied setbacks around orchard lanes. Opened the sightline over the opposite bank with terraced strips, staggered trees and a distant tree belt. Kept the existing four batches, animated sailboats, materials, estate boundaries and number of balcony planting calls. Blender comparison using emitted C# geometry at quay height and on the diagonal exposed a bare corner, then a second pass checked coverage. Distant vertices fell from 16420 to 13724. Canopy envelope harness passed 52758 triangles and 246 wood axes. Development reference build and layout survey passed. Unity pending.

**V2 • UI-01, NAV-01, NAV-02 • from b871a97** Reframed the live orbit, kept other residents out of Play, compacted the carousel and HUD. Added floor plans, doorway and stair transfers, people and street symbols, thinner gold directions, tapered callouts and grid visibility shortcuts shared with guidance. Inspected SVG output of the minimap drawing logic with stub primitives for two floors and the crossing, adjusted label contrast and the exit. Lobby extents stayed within 9.5–77.6% of height on four ratios, above cards at 83.1%. Three reference builds, 155 carousel checks and 1300 route trips with sampled shortcuts passed. Unity pending.

**V2 • CHOICE-01, CHOICE-02, FILM-01 • from bd23e7f** Both water decisions now derive a sealed symbol from the active save. Bottles keep the sorted tote. Dump requires an explicit action by the quay. A branch symbol, ripple, spreading plume, moving fish and care sequence share replay and retry logic. Added an adult trolley lesson and pump detail using the same equipment. Development reference build, 34 clips across 7 lessons, 5 decisions in both orders, carry flags on reload, 720 pickup orders, retries and unchanged final 110 points passed outside Unity. Unity pending.

**V2 • WORLD-01 • from 9914f3f** Replaced the blocked west fence section with swinging leaves and a deck threshold. Added continuous walks, protected zebra, pedestrian priority, quay barrier and a true Nile destination. Kept the market gate and produce stall. Blender inspection from above and sidewalk height used C# structural geometry. Separated pier and hinge, cleared the waterfront palms. Space passed 93 footprints, ≥0.486 m traffic clearance and 5922 reachable cells. Development reference build and 1300 directed trips with 62410 links passed. Unity pending.

**V2 • TOOL-01 • from bb0ba86** Matched the packed right hand to a tilted D grip in both views. Added finger lever, articulated padded jaws and one grip-to-load offset for practice and film. Compared two Blender hand poses with the actual packed wrist and proxy sleeve. Chose −28° roll. Development reference build passed, 103/10200 samples within handle radius, eight sectors, 240 projection cases and full non-route StrideTest passed. Unity pending.

**V2 • HOME-01, HOME-02, MOTION-01 • from 51f3de1** Align both rear walls behind the staircase. Expand the house, guard and landing, reshape bedding and redirect both aisles. Keep crop beds non-walkable with a 319 mm boundary and tangent-limited controller requests. Add PatioSide and PatioFront. External compile, 1,300 route pairs, 116,640 rim sweeps and stair envelopes passed. Blender proxy inspection of furnished rooms and both flight directions led to smaller nightstands and another clearance check. Canopy harness sampled 52,758 triangles and 246 wood axes. Unity pending.

**V2 • STATE-01 • from ba6729d** Guard nested playback, camera disposal, mobile graphics loss and re-entry after interruption. Add ReviewResume and record the owner’s V2 brief. External development compile and story suite passed, including 90 seconds of user wait, exception, timeout, double disposal, repeated releases and v1 restore. Unity pending.

## Corrective source • [93f5ffb](https://github.com/mqindil/G1/commit/93f5ffb3aecf8adadcc7c3ee4c1e89b1dfc69622)

The existing Courtyard scene, URP settings, packed assets, GUIDs and v1 save contract remain in place. One working garden serves the lobby, story and local challenge. Presentation hides the foreground tank only in the lobby. The map uses one transform for artwork and pins. One course supplies the ground trail and radar, while the destination stays anchored to its target.

The wider family home opens onto a shared patch for litter, standing water and the young fig. Grandpa brings the sealed equipment before pumping. Irrigation still requires clean water. Five decisions share four films. An outstanding comparison survives reload and blocks further rewards until explicitly dismissed.

[Clean external checks](TEST_REPORT.md) passed for tree `14193ffa75741b5aba663a6ac59e648e73d2b52c`. The new inspection entries have compiled against reference assemblies only. First pending check is ReviewTouch, followed by the live controller, both mission journeys, existing saves and device performance. The owner handles builds.

---

**Earlier source states**

## Latest source • combined update

The development branch [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration) carries [b10e331](https://github.com/mqindil/G1/commit/b10e33188493f287e1908e9322cd22707b2b99b7). [The source checkpoints](HANDOVER.md) extend the same Courtyard scene, original controller and URP project. All previously tracked metadata, scene, package and project setting files match 397d779. Four family meshes were refined in place. Three new partial scripts have their own metadata.

New players start in the shared bedroom. The landing connects to the other bedroom, both balconies and the existing stairs. A single restoration patch contains all six pieces, the pool and the fig site. Onboarding, optional ground GPS, individual sorting demonstrations, adult help and the four disposal choices share the existing save. Successful decisions lead to comparisons. Failed choices restore the relevant action without reducing previous progress.

[Source checks](TEST_REPORT.md) passed. Device, shader, performance and visual acceptance remain open. Owner-only manual packaging. No live cloud status or new build is asserted by this checkpoint.

## Previous adventure source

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
