# Roadmap

**MS-05A · 2 January 2027** · [Handover](HANDOVER.md) · [V4](ZAR3A_V4_MASTER.md) · [Appendix A](ZAR3A_V4_APPENDIX_A.md)

Work on `feature/zar3a-ms05a`, based on the tested MS-04 Android source `cc7b0b31`. Keep [PR 4](https://github.com/mqindil/G1/pull/4) in draft, MS-04 and GATE-04 open. No merge into main. Android authorization has been used.

1. **MS-05A — stability, in progress.** Critical findings include disappearing Hamza in first-person planting, house culling, blank decision images, startup stalls and all progress blockers including an unprepared bag on a C10 test jump. Check cutaway skin binding, save recovery, graphics settings, shader warm-up and camera collision. Measure first frame (target ≤200 ms), first response and world readiness separately. Broken Arabic is also critical and blocks acceptance through B.
2. **MS-05B — readable interface and teaching.** Fix Arabic shaping and wrapping, default fonts and retained uGUI controls. Verify hints and explanations with children. Evaluate 30/60 FPS, graphics presets and independent audio controls on devices.
3. **MS-05C — hero and Egyptian voice.** Add the second hero and local names. Make cleared Egyptian Arabic recordings or generated speech files primary. Only fall back to device TTS if a clip is missing or fails. Keep raw takes private. Export from `GrowingStreetUnity/ArtSource/VoiceInbox/{ar,en}/` with `ArtSource/voice.py` as 24 kHz mono Vorbis. Use `{lineId}.ogg`, `{lineId}_m.ogg` and `{lineId}_f.ogg` for neutral and gendered lines. Use يا بطل or يا بطلة for spoken addresses and the chosen name in written subtitles only. Plan a Unity import processor with Force To Mono, Compressed In Memory, Vorbis quality 0.7 for speech and Streaming for music. Sync subtitles, stop the previous line, support one-tap replay and test missing clips offline.
4. **MS-05 Story — separate milestone after C and before D.** Finish all new V4 story scenes after Day 1 and replace the legacy activities at C03–C12. Cover Day 2 (C03–C07) and Day 3 (C08–C12), including transitions and ending. Preserve Day 1 and CS-05. Verify both languages, grades 1–6, both outcomes, stamps and save/restart across days. A developer jump does not establish connected completion.
5. **MS-05D — environment and art.** Require on-device A and B checks first. Compare materials, lighting and prop readability within the approved budgets. Keep the sunset study in the home garden.
6. **MS-06 — portrait polish.** Keep accepted silhouettes and outfits. Revisit Gedo’s moustache, Omar’s surprise and cheek softness.

[Unity gallery and measurements](docs/ms04-review/batch-08/README.md) · [دليل تجربة الموبايل](docs/ms04-review/batch-08/phone.md)

---

## Historical archive through Batch 6

Earlier instructions, branch names, approvals and build links below describe their original dates. Use the current handover for decisions.

# Delivery roadmap

**30 Dec · MS-02 + VP-01** Stop at GATE-02 for owner review of the [paired UI captures and stair video](docs/ms-02-vp-01.md). Device verification and any new Android package need separate authorization.

**18 Dec · [Maadi walk](docs/maadi-pupil-review.md)** First reference pass implemented for the brothers and house-to-market route. Remaining station images and device acceptance pending.

**18 Dec · Street and menu** Shared balcony and porch sections, lobby route and Arabic tab order implemented. [Verification queue](NEXT_STEPS.md) remains open.

**18 Dec · Current pass** C02–C12 now have [updated world feedback and limits](docs/stations.md). Prioritize the C12 visitor, C08 wait and C03 framing, existing profile recovery and post-meal persistence decision. Defer visual acceptance and any platform work.

**18 Dec · Current** [Recovered work](HANDOVER.md) through the kitchen and door. Continue hands-on station work from C05. Remaining reference batches, physical interactions, grade depth, persistence approval and runtime acceptance are open.

**18 Dec · Corrections** الأولوية دلوقتي لمطابقة النسخة، اختيار الصف واللغة، ومنع تكرار الشخصيات. القبول البصري لسه مفتوح. [Checklist](docs/visual.md#rejected-visual-baseline-and-correction-checklist)

**18 December 2026** — Prioritize pinned Editor import, matching day and night captures, live twelve-stop playthrough and phone profiling before signoff. [Visual checkpoint](docs/visual.md)

**17 December · V2** — C01–C12 have offline paths. Review the remaining V2 presentation gaps and device acceptance before expanding scope. [Recovery, evidence and phone checks](docs/stations.md#c12--exchange-the-labelled-envelope-and-visit-again). Earlier plans below are historical.

**Current · 17 December 2026** — Follow the [ordered work, verification and phone checks](docs/phone-review.md) and [local diagnostics build guide](BUILD_GUIDE.md). Earlier plans below are historical. No Unity Cloud or phone acceptance assumed.

## 17 December 2026 · What If recovery

P0 item 1 awaits a trusted Unity machine and phone-accessible diagnostic tooling. See BUILD_GUIDE.md. P0 item 2 recovery source d4889dd64 passed isolated tests, awaiting phone verification per NEXT_STEPS.md. No generated-video integration. Previous film work is archived.

## Archived plastic preview • base 2a647521d

Plastic consequence source ready for local Unity compilation and capture; owner approval remains open. VideoPlayer integration is deferred until approval. No runtime or mobile acceptance claimed.

## V3 • NILE • moving boats and river review • parent 39d373dc9

After 02089e962 (pump) and 39d373dc9 (fig), both feluccas follow separate loops with their bows facing forward. Added bench supports. Fish now turn continuously away from pollution and keep their last pose during result capture. Run NileWalk and RiverRecovery in Unity URP first. Inspect both boats through a full 83-second cycle. Confirm fish continuity into the result photo for plastic and wastewater. Exercise Replay, Continue, retry, resume and RetryToPlant, followed by FigPractice, PumpTransit, PumpRun, map and house checks. Do not initiate cloud builds.

## V3 • FIG • root clearance • parent 02089e962

After the pump correction in 02089e962, shifted the cover stroke away from exposed roots, turned soil particles inward, aligned the sapling before release and pushed the lesson camera in during the stroke. [Blender planting study](docs/validation/fig-cover.jpg). Play FigPractice in both camera modes, watch placement through watering, then try RetryToPlant, PumpDemo, PumpTransit and PumpRun. Check the close-up and controls on a phone. Retain the earlier map, home and What If runtime checklist.

## V3 • PUMP • service trolley • parent 5c80fd0b9

Moved the stored intake clear of the motor, smoothed two turns, added a screened intake and synchronized paused trolley poses with the lesson clock. See [isolated trolley views](docs/validation/pump-hose.jpg). Run PumpDemo, PumpTransit and PumpRun in Unity. Pause, step back to the trolley shot, resume and watch the handle, feet, puddle and hose during collection and retraction. Check FigPractice next.

## V3 • HOME-01 • HOME-02 • parent 11160745d

Replaced overlapping rugs with a single edged mat. Hung pleated curtains clear of both balcony doors and added supports for the ceiling and bedside lamps. Run GrandparentsRoom, BrothersBalcony, GrandparentsBalcony and StairRun in Unity. Also run MapReturn, GardenGPS, ReviewResume, FinalReview and RetryToPlant before phone acceptance.

## V3 • STATE-01 • FILM-01 • parent 6c86aa2a8

Optional comparison thumbnail exceptions and stalls now fall back to an icon. A failed required film still returns to its unconsumed checkpoint. Removed the duplicate route rebuild on review resume. From GrowingStreetUnity run python ArtSource/Checks/ReviewProbe.py with .NET 8 on PATH. In a Unity development player run ReviewResume, ReviewTouch, FinalReview and RetryToPlant. Check background/resume during still repair, Continue and the next playable objective.

## V3 • MAP-01 • STATE-01 • parent 177f48596

The lobby map now uses the actual resume position, draws the current story route and restores the display pose on exit. Pending comparisons take precedence over later stage unlocks, including legacy progress counters. Run MapReturn from a fresh profile and FinalReview from the terminal checkpoint. Check returning to Play, comparison completion, inventory and preserved earned stages.

## V3 • STATE-01 • FILM-01 • UX-01 • parent 54412a4eb

Optional replay of a viewed consequence now returns to the same neutral choice and selection. Added road, river and call icons for the thumbnail and missing-image paths. No save schema or scoring changes. Start with WaterRetry and RetryDelivery in Unity development mode. These now dispatch Replay and check selection, memory and saved JSON. Next ReviewResume, ReviewPaper, ReviewPlastic, ReviewDrain, ReviewTank and RetryToPlant. Then GardenGPS, MapReturn, MapResume and StairRun. See TEST_REPORT for offline coverage.

## V3 • MAP-01 • MAP-02 • NAV-01 • HOME-02 • parent 006f84369

Added pinch focus and shared heading, corrected map-edge bearings, narrow layouts and marker orientation. Extended the existing survey and ground mesh to later single-player garden beds, tap and stall. Reframed ordinary chase camera and increased close-body hiding distance. Run MapReturn, MapResume, GardenGPS, DoorMarker and StairRun at 4:3 and 20:9 in a development player. Check off-centre pinch, first/third person, route toggles and the market gate. Then run ReviewResume and RetryToPlant.

## V3 • STATE-01 • parent 4732a4fab

Keep Replay and Continue responsive during picture repair. Limit retries to two per comparison and clean up failed cameras. Run ReviewResume and release Continue while the pictures rebuild. Repeat with Replay and each disposal branch on Android.

## V3 • PLANT-01 • UX-01

Source only. Move the planting camera across the trowel, leave a wider margin on narrow displays and track the descending root ball. Reduce clods that hid the blade. Only label the final result with Start Task. Check PlantingDemo steps 1–7, Pause, Review, Start Task, first and third person FigPractice. Compare grip, water stream and root visibility at 4:3 and 20:9.

## V3 • WORLD-01

Source only. Reshape both feluccas in the existing west mesh with submerged tapered hulls, painted gunwales, bench seats and split lateen sails. Separate opposite headings, fill two vacant field boundaries, shorten water strips and add a low amplitude directional ripple to the existing distance shader. Walk both curbs, stop for traffic and reach the Nile marker. Inspect dusk and noon from NearCurb, FarCurb, NileWalk and RiverRecovery. Check URP compilation, water shimmer, culling, hull immersion and frame timing on device.

## V3 • FILM-01 • FILM-02 • STATE-01

Source only. Stage the isolated clinic with the existing visitor and care worker skins, a seated floor-constrained pose, supportive shoulder gesture and a furnished treatment room. Link rain to the blocked drain, animate the retreating shoal, float bottles at the waterline and dissipate smoke. In-engine playback stays offline. No encoded-video dependency. Use AirFilm, BottleFilm, DrainFilm and ClinicFilm with -streetStep 1, 2 and 3. Check gestures, tones and controls, then ReviewPaper, ReviewPlastic, ReviewDrain, ReviewTank, ReviewResume and RetryToPlant in a development player. Next WORLD-01.

## V3 • PUMP-01

Source only. Keep tank, motor, gauge, controls, wheels and reel on the same trolley from storage through collection. Roll wheel hubs with travel and turn, unwind the inlet down to the actual pool, animate reflections and use the family supervisor in the lesson. Restore his pose and location on exit. Run PumpDemo, PumpTransit, PumpRun, RiverRecovery, RetryToPlant and the service pickup on device. Verify continuous ground, switch and palm contact, pauses and the return route. Next FILM-01.

## V3 • GARDEN-01 • PLANT-01

Source only. Read the fig anchor on demand from the live plot. Reuse the same soil boundary, root clump, trowel, lifted earth and covering motion for demonstration and practice. Show the tool before digging. Check PlantingDemo steps 1–7, FigPractice and replay after a saved dig, cover or watering on device. Next PUMP-01.

## V3 • HOME-01 • HOME-02 • NAV-01

Source only. Widened the home from 7.53 to 8.48 m, opened both bedroom aisles, remounted the art, moved foliage, kept the market flags and adjusted collision-aware camera recovery. Closed gate bypasses and checked straight route segments against actual footprints. Walk both balconies, wardrobes, stairs, arch and west gate in both views. Check compression, hands, soles and canopy sway. Next connect the fig lesson and trolley.

## V3 • MAP-01 • MAP-02 • NAV-01

Source only. Live village overview in lobby and gameplay with drag, pinch, recenter, stage directory and GPS. Local radar and solid room-side door arrow. Removed the misleading screen-space chevron. Check MapReturn, MapResume and DoorMarker on device, pinch and drag with both hands, then rotate on each landing. Next enlarge home and inspect occlusion.

## V3 • STATE-01 • GARDEN-01 • UX-01

Source only. Isolated later crops, their colliders and foot constraints. Added film pause, loss-tolerant comparisons, branch traces and lesson icons. Run OpenLawn, ReviewPaper, ReviewPlastic, ReviewDrain, ReviewTank, ReviewTouch and ReviewResume on device. Confirm pause, replay, two releases and the next saved task. Freeze cause unconfirmed. Next implement MAP and NAV.

## Corrective V2 • 16 December 2026

The seven new APK views are the visual baseline. They do not identify a commit or demonstrate What If completion. Baseline `ba6729d`, current tested source [9f6ca93](https://github.com/mqindil/G1/commit/9f6ca9303e604dff4569ecccc4eac511be8250b1). Each item stays open through actual player verification. See [evidence](TEST_REPORT.md) and [handover](HANDOVER.md).

| ID | Device acceptance | Source under Assets/Scripts | Progress |
| --- | --- | --- |
| UI-01 | Lobby is refined without removing existing features; preview and full-screen map behave correctly. Points/distance/GPS status are compact icon-led controls with real values. | MaadiLobby, StoryHud, DistrictMap | Source checked, player open |
| NAV-01 | Tutorial callouts point to the right object; destination marker stays on the target; ground GPS is visually refined, connected and routes around real obstacles. | StreetGuidance, StoryJourney | Source checked, player open |
| NAV-02 | Minimap is recognizable, floor-aware, readable on a phone and synchronized with actual route and character heading. | StoryHud, StreetGuidance | Source checked, player open |
| HOME-01 | Expanded house contains both coherent bedrooms, correctly modeled grandparents' double bed, functional balconies and unclipped living/dining/kitchen spaces. | Bedroom, Canopy | Source checked, player open |
| HOME-02 | Stair wall/partition no longer obstructs traversal; player and camera can ascend/descend safely, with believable feet. | Bedroom, StoryJourney | Source checked, player open |
| MOTION-01 | No obvious leg collapse, penetration or snapping on the specific previously reported raised-bed route, steps and curb transitions. | FamilyWalk, GardenReach | Source checked, player open |
| TOOL-01 | First-person right hand visibly grips the correct grabber handle, wrist and tool orientation remain natural in motion; third-person interactions remain correct. | RecoveryYard, GardenGame | Source checked, player open |
| WORLD-01 | Family gate leads to street; continuous sidewalks exist on both sides, with a safe designated crossing and walkable riverfront access. Vendor does not block the route. | StreetDetails, PatioRoute | Source checked, player open |
| WORLD-02 | Existing visual quality retained, village identity and distant views improved, garden remains organized and mission soil remains coherent. | MaadiSkyline, Boulevard | Source checked, player open |
| CHOICE-01 | Correct route: adult visibly moves pump, removes water safely and shows positive outcome plus alternate What If if needed. | StreetDecisions, StoryGarden | Source checked, player open |
| CHOICE-02 | Wrong river route: normal movement with carried game prop, actual gate/street/crossing/Nile access, contextual Dump activation, visible simulated disposal then cinematic, and safe retry. | WasteJourney, StoryJourney | Source checked, player open |
| FILM-01 | Clear believable animated cause-and-effect, no detached tutorial arms or lectures, reusable alternative consequences, reliable return to gameplay. | StreetOutcomes, StoryLessons | Source checked, player open |
| STATE-01 | No What If progression deadlock, duplicate rewards/items or lost checkpoints; subsequent planting and other existing missions still work. | StreetDecisions, StreetNavigation | Source checked, player open |

## Corrective checklist • baseline 61e6098

Section numbers follow the final brief in MASTER_PROMPT. Checked boxes indicate implemented source with external checks. Visual acceptance, URP import and Android are tracked separately.

- [x] 1. Lobby improvements
- [x] 2. Lobby map preview and full-screen map
- [x] 3. Navigation guidance, arrows and mini-map
- [x] 4. Progressive onboarding
- [x] 5. Character and NPC introductions
- [x] 6. Text and instructional UI
- [x] 7. House interior and architecture
- [x] 8. Garden restructuring
- [x] 9. Village identity and distant environment
- [x] 10. Gate, street and exterior destinations
- [x] 11. What If and environmental choice system
- [x] 12. Specific consequence scenarios
- [x] 13. Grandpa assistance and pump interaction
- [x] 14. Cutscenes and animation-first educational quality
- [x] 15. Hand, tool and first-person interaction fixes
- [x] 16. Planting and soil visual logic
- [x] 17. Critical What If freeze and progression blocker
- [x] 18. Coherent mission flow
- [ ] 19. Focused QA and acceptance criteria
- [x] 20. Execution order, resource efficiency and persistent progress

## Current acceptance gate

Source 93f5ffb passed the clean external checks. For section 19, start with ReviewTouch, RetryToPlant and FigPractice. Then verify the remaining views, motion probes, both player journeys and landscape device performance in Unity. The owner handles the Android build separately. Keep the remaining village stops provisional.

## Current milestones

| Priority | Work and status | Exit test |
| --- | --- | --- |
| Recovery | Fetched source 93f5ffb passed a clean checkout. Repeat Recovery.py after changes. | Fresh clone at the remote SHA, complete metadata, no credentials, reproducible checks |
| Teaching | Seven animated previews with a numbered cursor, pause and practice | Confirm visual comprehension, object contact, old saves and no rewards from previews |
| Lobby | Five live previews, second-tap confirmation, movable equipment and isolated inspection entries in source | Check landscape cutouts, feet, equipment, cancel and return on a phone |
| A | Upstairs bedroom, stair flight, hall, door, camera, state and fixed destination in source | Walk out in both views, leave the route, recover around a person and return through the doorway |
| B | Cleaning and supervised water collection in source | All six pickups in arbitrary order, wrong tray retained, interrupted carry restored, tank sealed |
| C | Tree actions, animated lessons, dusk, sleep and weeks in source | Require each tool and clean dose. Check first-person framing, body-to-bed contact and continuing care |
| D | Adult assistance and four disposal decisions with shared simulations in source | Try both routes for every material, check no remote reward, no forced replay or accidental second delivery |
| E | Stateful world, scoring, legacy profiles and progression in source | Restart at each transition, restore previous good state after corrupt input, verify later effects and isolated duel |
| F | External geometry, compile and model tests passed at baseline. Unity player and release validation pending | Compare with the earlier package and record device performance, upgrade and visual results |
| Classroom | Pending teacher review | Check comprehension without adult hints, accessibility for younger readers, local disposal assumptions, and the optional seven-day observation |

## Following the first level

1. Keep the bean-care loop, harvest, lunchbox, free garden and local challenge playable. Verify that the planted tree and earlier results are visible during later visits. Resolve any save migration regression before adding more content.
2. Detail the remaining story pairs with the project owner and classroom material. The provisional sequence in GAME_DESIGN.md awaits approval. Share world state and delayed feedback. Extend task IDs without renumbering saves. Give each new stop an outcome, a safe retry and an observable change.
3. Keep levels 4–10 locked until their activities exist and are tested. Extend the same map and tool architecture. Revisit intelligent resource use, mobile draw calls and gesture conflicts before increasing density.
4. Before wider distribution resolve licensing gaps, package identity and signing continuity. Preserve offline play. No paid deployment or purchases were authorized.

The first delayed results are implemented at stops 2 and 3. Verify them in the nursery and journal in both languages and after restart. Further water activities should build on the specialist pickup.
