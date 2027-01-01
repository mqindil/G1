# Change log

**MS-04 · Batch 8 · 1 January 2027**
Work on `feature/zar3a-ms04` under [V4](ZAR3A_V4_MASTER.md), [Appendix A](ZAR3A_V4_APPENDIX_A.md) and [later owner decisions](DECISIONS.md). Start with [HANDOVER.md](HANDOVER.md). [PR 4](https://github.com/mqindil/G1/pull/4) is a draft. Both connected Day 1 paths and cold restarts passed on [33db2be8](docs/ms04-review/batch-08/README.md). Review the new portraits and motion with the owner. A single free Android rebuild still requires approval. Keep GATE-04 open.

[Unity gallery and measurements](docs/ms04-review/batch-08/README.md) · [دليل تجربة الموبايل](docs/ms04-review/batch-08/phone.md)

Batch 8 revises age-specific faces and expressions, trolley clearance, bed movement and home sunset soil. The [signer test](docs/ms04-review/batch-08/signing.md) uses an existing APK. The active phone workflow is unchanged.

---

## Historical archive through Batch 6

Earlier instructions, branch names, approvals and build links below describe their original dates. Use the current handover for decisions.

# Change history

**30 Dec · MS-02 + VP-01** Adapted the onboarding screens and live garden menu, moved the remaining interaction panels to uGUI and preserved the camera render wait on save recovery. Checked in URP assets, four Maadi lighting presets and the 30 FPS target. Fixed the character shader and collider access in source. [Evidence](docs/ms-02-vp-01.md).

**18 Dec · [Maadi walk](docs/maadi-pupil-review.md)** Shifted market arch and patrol, seller and repair approach. Rebuilt flowering arch, roof tanks and both brothers. Added envelope and rack shots.
**18 Dec 2026 · feature/maadi-restoration** Web provenance 45e1a6b and C01 garden a5295d7 followed by C12 arrival and deferred collection checks. See [handover](HANDOVER.md). Source only.

**18 Dec · Station pass** C07 window invitation, C08 escorted crossing, C09 paper rack, C10 shaded seat, C11 live bird and C12 seed transfer. Followed by actor role and mesh lifetime fixes, C03 served plates and C02 moisture feedback. [Commits](HANDOVER.md) and [offline validation](TEST_REPORT.md).

**18 Dec · Recovery** Repaired incomplete language and grade preferences, updated four rigged meshes, added the C04 bench and load test, exposed twelve numbered targets on both public maps, supported the interior windows and cleared the pantry, desk and sliding door. [Commit ledger and limitations](HANDOVER.md)

**18 Dec · Corrections** Added persistent grade setup, independent scripts, startup and actor safeguards, and diagnostic package evidence. [Checklist](docs/visual.md#rejected-visual-baseline-and-correction-checklist)

**18 December 2026 · Environment** — Added bedding and upholstery meshes, timber balcony shade, limestone finishes, sorting details, a six-tray market with a dial scale and closer river rail spacing. [Environment checkpoint](docs/visual.md#environment-references)

**18 December 2026 · Characters** — Revised the character meshes, role-specific clothing, rig scale and crouch. Added repeatable Blender inspections. [Character checkpoint](docs/visual.md#character-sheets)

**18 December 2026** — Added four lighting states, revised surface and character assets, foreground fade, twelve surveyed map entries and paired Arabic and English labels. [Visual checkpoint](docs/visual.md)

**17 December · V2** — Restored the C12 seed exchange, return route and read-only visit. Separated the C04 repair ID and added a repeatable UI probe. [Recovery, evidence and phone checks](docs/stations.md#c12--exchange-the-labelled-envelope-and-visit-again). Earlier plans below are historical.

**Current · 17 December 2026** — Follow the [ordered work, verification and phone checks](docs/phone-review.md) and [local diagnostics build guide](BUILD_GUIDE.md). Earlier plans below are historical. No Unity Cloud or phone acceptance assumed.

## 17 December 2026 · What If recovery

d4889dd64 isolates comparison photos and optional replays, restores the selected choice on return, prompts for Continue after a required interruption and adds development-only WhatIf timing and input events. ReviewProbe now covers 70 simulations. Existing gameplay and save contracts retained.

## Archived plastic preview • base 2a647521d

Added isolated PlasticPreview inspection, a three-cut Cinemachine Timeline and Recorder/export workflow. Introduced tested frame-sampled motion and projection checks. No change to consequence gameplay or scoring.

## V3 • NILE • moving boats and river review • parent 39d373dc9

After 02089e962 (pump) and 39d373dc9 (fig), both feluccas follow separate loops with their bows facing forward. Added bench supports. Fish now turn continuously away from pollution and keep their last pose during result capture.

## V3 • FIG • root clearance • parent 02089e962

After the pump correction in 02089e962, shifted the cover stroke away from exposed roots, turned soil particles inward, aligned the sapling before release and pushed the lesson camera in during the stroke. [Blender planting study](docs/validation/fig-cover.jpg).

## V3 • PUMP • service trolley • parent 5c80fd0b9

Moved the stored intake clear of the motor, smoothed two turns, added a screened intake and synchronized paused trolley poses with the lesson clock. See [isolated trolley views](docs/validation/pump-hose.jpg).

## V3 • HOME-01 • HOME-02 • parent 11160745d

Replaced overlapping rugs with a single edged mat. Hung pleated curtains clear of both balcony doors and added supports for the ceiling and bedside lamps.

## V3 • STATE-01 • FILM-01 • parent 6c86aa2a8

Optional comparison thumbnail exceptions and stalls now fall back to an icon. A failed required film still returns to its unconsumed checkpoint. Removed the duplicate route rebuild on review resume.

## V3 • MAP-01 • STATE-01 • parent 177f48596

The lobby map now uses the actual resume position, draws the current story route and restores the display pose on exit. Pending comparisons take precedence over later stage unlocks, including legacy progress counters.

## V3 • STATE-01 • FILM-01 • UX-01 • parent 54412a4eb

Optional replay of a viewed consequence now returns to the same neutral choice and selection. Added road, river and call icons for the thumbnail and missing-image paths. No save schema or scoring changes.

## V3 • MAP-01 • MAP-02 • NAV-01 • HOME-02 • parent 006f84369

Added pinch focus and shared heading, corrected map-edge bearings, narrow layouts and marker orientation. Extended the existing survey and ground mesh to later single-player garden beds, tap and stall. Reframed ordinary chase camera and increased close-body hiding distance.

## V3 • STATE-01 • parent 4732a4fab

Keep Replay and Continue responsive during picture repair. Limit retries to two per comparison and clean up failed cameras.

## V3 • PLANT-01 • UX-01

Move the planting camera across the trowel, leave a wider margin on narrow displays and track the descending root ball. Reduce clods that hid the blade. Only label the final result with Start Task.

## V3 • WORLD-01

Reshape both feluccas in the existing west mesh with submerged tapered hulls, painted gunwales, bench seats and split lateen sails. Separate opposite headings, fill two vacant field boundaries, shorten water strips and add a low amplitude directional ripple to the existing distance shader.

## V3 • FILM-01 • FILM-02 • STATE-01

Stage the isolated clinic with the existing visitor and care worker skins, a seated floor-constrained pose, supportive shoulder gesture and a furnished treatment room. Link rain to the blocked drain, animate the retreating shoal, float bottles at the waterline and dissipate smoke. In-engine playback stays offline. No encoded-video dependency.

## V3 • PUMP-01

Keep tank, motor, gauge, controls, wheels and reel on the same trolley from storage through collection. Roll wheel hubs with travel and turn, unwind the inlet down to the actual pool, animate reflections and use the family supervisor in the lesson. Restore his pose and location on exit.

## V3 • GARDEN-01 • PLANT-01

Read the fig anchor on demand from the live plot. Reuse the same soil boundary, root clump, trowel, lifted earth and covering motion for demonstration and practice. Show the tool before digging.

## V3 • HOME-01 • HOME-02 • NAV-01

Widened the home from 7.53 to 8.48 m, opened both bedroom aisles, remounted the art, moved foliage, kept the market flags and adjusted collision-aware camera recovery. Closed gate bypasses and checked straight route segments against actual footprints.

## V3 • MAP-01 • MAP-02 • NAV-01

Live village overview in lobby and gameplay with drag, pinch, recenter, stage directory and GPS. Local radar and solid room-side door arrow. Removed the misleading screen-space chevron.

## V3 • STATE-01 • GARDEN-01 • UX-01

Isolated later crops, their colliders and foot constraints. Added film pause, loss-tolerant comparisons, branch traces and lesson icons.

## 16 December 2026 • corrective V2

- [51f3de1](https://github.com/mqindil/G1/commit/51f3de1b5608d78c80082d8b0debcc383bb55648) **STATE-01** Guard nested playback, camera disposal, mobile graphics loss and re-entry after interruption. Add ReviewResume and record the owner’s V2 brief.
- [bb0ba86](https://github.com/mqindil/G1/commit/bb0ba861499b0a805421862bf0a131d4799a5a49) **HOME-01, HOME-02, MOTION-01** Align both rear walls behind the staircase. Expand the house, guard and landing, reshape bedding and redirect both aisles. Keep crop beds non-walkable with a 319 mm boundary and tangent-limited controller requests. Add PatioSide and PatioFront.
- [9914f3f](https://github.com/mqindil/G1/commit/9914f3f44e54825beffe06cf5b786adee659298b) **TOOL-01** Matched the packed right hand to a tilted D grip in both views. Added finger lever, articulated padded jaws and one grip-to-load offset for practice and film.
- [bd23e7f](https://github.com/mqindil/G1/commit/bd23e7fd74b5a687d27beba44b027c9494719ae4) **WORLD-01** Replaced the blocked west fence section with swinging leaves and a deck threshold. Added continuous walks, protected zebra, pedestrian priority, quay barrier and a true Nile destination. Kept the market gate and produce stall.
- [b871a97](https://github.com/mqindil/G1/commit/b871a9747d31c96c0c5058b66dac7f611abf526e) **CHOICE-01, CHOICE-02, FILM-01** Both water decisions now derive a sealed symbol from the active save. Bottles keep the sorted tote. Dump requires an explicit action by the quay. A branch symbol, ripple, spreading plume, moving fish and care sequence share replay and retry logic. Added an adult trolley lesson and pump detail using the same equipment.
- [4dc6b1c](https://github.com/mqindil/G1/commit/4dc6b1c9229930096cbf5a5ec36cd2a29fe2f38f) **UI-01, NAV-01, NAV-02** Reframed the live orbit, kept other residents out of Play, compacted the carousel and HUD. Added floor plans, doorway and stair transfers, people and street symbols, thinner gold directions, tapered callouts and grid visibility shortcuts shared with guidance.
- [83c4884](https://github.com/mqindil/G1/commit/83c48847fcb2865747eeb5f6f8ac9feee25ea403) **WORLD-02** Grouped low rooftops near the river and varied setbacks around orchard lanes. Opened the sightline over the opposite bank with terraced strips, staggered trees and a distant tree belt. Kept the existing four batches, animated sailboats, materials, estate boundaries and number of balcony planting calls.
- [9f6ca93](https://github.com/mqindil/G1/commit/9f6ca9303e604dff4569ecccc4eac511be8250b1) **NAV-01, STATE-01, CHOICE-02, MOTION-01** Checked the first turn from the actual player position against expanded footprints. Made the comparison redraw after repeated graphics losses. NileWalk now starts at the pump observation area. Added RiverRecovery through contextual Dump, retry, assisted pumping and planting. Out-and-back traces now reject incomplete travel.

## Corrective update • 15 December 2026

Seven [source checkpoints](HANDOVER.md) from 61e6098 to [93f5ffb](https://github.com/mqindil/G1/commit/93f5ffb3aecf8adadcc7c3ee4c1e89b1dfc69622). The verified project tree is `14193ffa75741b5aba663a6ac59e648e73d2b52c`. See [external validation](TEST_REPORT.md) and [outstanding player checks](NEXT_STEPS.md). Next run ReviewTouch in Unity. No new package or Unity Cloud action.

**Corrective • Route and planting integration • from fb8c2fa** Extended the return guide from the garden up the staircase, selected clearer family introduction angles and fitted the stance, shoulder and tool pitch to the ground-level fig. Added map return, both outside routes, balcony, trolley, sleep and hands-on fig probes. Unity and device verification pending.

**Corrective • Responsive teaching and outcomes • from c5ca179** Reframed numbered lesson steps and recap feedback. Added a spreading current from the bank, three fleeing fish and rising drain water, distant cooling embers and a two-sided river comparison frame. Kept supervised pumping, protected lookouts, the clinic cutaway, shared film history and real-choice checkpoints. Unity and device verification pending.

**Corrective • Grip fit • from 637440f** Took the floating glove off the grabber. Protected hands now use Hamza's existing wrist geometry and packed finger weights in both views. Corrected socket, shaft, carry bar and scoop width, hand roll and near cuff. Stock gloves remain on the rack. Unity and device verification pending.

**Corrective • Outside and adult assistance • from 166cc01** Added a pedestrian crossing, residual-bin pavement, stall detail and protected west deck. Extended distant fields and lowered the skyline. Grandpa retrieves, turns and docks the existing trolley before pumping. The service operator uses its handle and reverses the cleared path. Resume restages an unfinished request. Unity and device verification pending.

**Corrective • Home and garden • from 6cbd4da** Widened the house, rebuilt bed details and clearances, excluded canopy faces and moved the stray flower spray. Added heel and toe support, 0.716 m/s descent cap and aligned the fig lessons, tool target and wet soil with the cleaned patch. Kept bean beds. Unity and device verification pending.

**Corrective • Lobby, map and directions • from 894e34e** Hide collection gear only during lobby presentation. Share the district transform across artwork and pins. Replace the five chevrons with one reusable survey ribbon and use its points on the floor-aware radar. Offset name badges and draw literal arrows. Capture MeetOmar, MeetGrandma and MeetGrandpa. Unity and device verification pending.

**Corrective • Comparison controls • from 61e6098** Unified the pointer and frame input gates. Replay and Continue consume one release. A bounded decision runner restores the last saved state and returns to the lobby on a film exception or timeout. Unity and device verification pending.

## Combined update • clean checkpoint [b10e331](https://github.com/mqindil/G1/commit/b10e33188493f287e1908e9322cd22707b2b99b7)

Reviewed the fetched game tree against 397d779. Nine incremental source commits are linked in [handover](HANDOVER.md). No cloud build or upload. Next gate is Unity import and the recorded movement probes.

**15 Dec 2026 • First walk and review • base e1a75c9** Sample motion between the controller sweep and the pose reset. Restore the bag on an interrupted introduction. Reset the background to the real result after a temporary scene. Frame cleared ground after tank removal. Wait for nested choice coroutines before checking a neutral selection. Added FirstWalk and FinalReview to the existing Play Mode inspector.

**15 Dec 2026 • J • Integrated clearance, review and first-person checks • base a51f1be** Moved the pump switch to the adult’s side, added dining seating, adjusted stair return routing and delayed new-profile tool access. Persist viewing before Continue so an interruption on the comparison cannot replay a required film. Added first-person camera probes.

**15 Dec 2026 • H–J • Consequence scenes and probes • base 5faedb3** Reused skinned characters with private poses for street collection, distant smoke, a retreating dove, possible untreated-water illness and clinic care. Added isolated inspection scenarios for both first choices, pump escort, review resume, all four films and water retry.

**15 Dec 2026 • G–I • Decisions, recovery and What If • base 503ddc9** Added neutral in-engine choice stills, explicit selection and travel, a trusted-adult request and escorted pump interaction. Existing four handoffs share the consequence player, review cards and retry. The v1 extension saves film history and resumes pending comparisons after successful actions.

**15 Dec 2026 • F • Object lessons • base d92545a** Each paper, plastic bottle and residual wrapper gets its own pickup and matching tray demonstration using the mission props. Added projected object labels, a shape match and a timed correction cue. Extended the inspection window to eight steps.

**15 Dec 2026 • D–E • Guidance and first walk • base 2460ef4** Five reusable ground chevrons share the survey and landing waypoints with the expanded radar. Added a GPS switch, separate points, warm target and family pins. New saves introduce movement, the backpack, destination, radar, route and individual relatives. Old v1 records retain the previous entry.

**15 Dec 2026 • C • Home and restoration ground • base 68e0606** Two upper rooms, furnished study and sleeping spaces, open garden doors with balcony guards over a shaded porch. Trimmed overlapping limestone at the entry. Reused the terrace shader for lawn and paths. Co-located all litter, pool and fig site. Added far-bank strips and inexpensive view-dependent water tint.

**15 Dec 2026 • B • Family portraits • base 14fb7be** Reused Hamza’s fitted eyelids, brows, smile and sculpted hand profiles across the family, preserving glasses, scarf, cap, clothing, rig and existing identifiers. Adjusted gaze, straps, grip and idle attention.

**15 Dec 2026 • A • Grounding and grip • base 397d779** Updated shoe support, controlled descent (0.650 to 0.706 m/s), uneven-ground hip reach and near-hand framing. StairRun and PatioRun record real frame times, knee, ankle, support and grounding in StreetChecks. GripView frames the trowel. Full approved update in MASTER_PROMPT.

## 15 December 2026 • Source verification

Consolidated the manual handover after a clean checkout of [6ef4385](https://github.com/mqindil/G1/commit/6ef4385aeb7856ba6fa1dc64fb91e58853a70fe1). Project files are unchanged.

## 15 December 2026 • M5 • Packing and equipment • from 16543d4

Added a silent lunchbox demonstration at the stall and visual portion prompts. Added a timed pack exchange, paused lessons on focus loss, and aligned the radar target and indoor footprints with the world.

## 15 December 2026 • M4 • Shared home • from 81fa20a

Retained the two-storey villa and garden. Added a kitchen, dining area, side glazing, pendant, warm plaster, coping and trailing balcony blooms. Adjusted lobby sun and camera.

## 15 December 2026 • M3 • Hamza • from 970b286

Remodelled the eyes, eyelids, brows, smile, hair, hoodie and undershirt, cargo pockets, hand, shoes and pack straps. Updated idle, stair pace, crouch and can support.

## 15 December 2026 • M2 • Visual practice • from a7c190b

Removed the teaching wrist and family advice. The shared lesson cursor now pauses, replays and recaps objects. Added a protective kit, bean sowing, growth over two mornings and basket collection with independent practice.

## 15 December 2026 • M1 • Lobby • from 0846e99

Five straight cards, highlighted selection, arrow browsing, repeat tap and explicit actions. The district fills the preview, inventory rotates a physical item, and full screens retain Back. Added a local challenge ready screen.

Earlier history is preserved in Git. Entries below are chronological, with the revision shipped or committed at that point.

| Revision | Milestone |
| --- | --- |
| f557910 | Family garden separated from traffic, bean growth and picking, Android 6 snapshot |
| 74c84e5 | Motion curves, touch and action guards, Android 7 snapshot |
| f3fb8b0 | Contact tuning, walk range and Nile frontage, Android 8 snapshot |
| 674365c | Fruit market and lunchbox challenge, Android 9 snapshot |
| 9e34dbc | Courtyard, tool clearance and market passage, Android 10 snapshot |
| ccf75b0 | Isolated motion, market and learning refinements packaged successfully as Android 11 |
| aed1544 | Original build-tracking handoff before restoration |
| aed06f9 | Android 11 recovery point and two-mission design contract |
| 65588c8 | Bedroom, sliding door, route survey, mission state and tests |
| 2b55826 | Cleanup, sorting, inventory and closed collection |
| 55341a8 | Fig planting, dusk, bedroom sleep, weeks of care |
| 22e2b9e | Four decisions with physical destinations and simulations |
| 48539f6 | Arabic labels, gate for old saves and journal access |
| adff148 | 23 story destinations checked, revised bedroom, tool counter and approach |
| 14 Dec 2026, recovery | Resumed from a verified GitHub tree after interruption. Added cross-account state, handover and test records. |
- 14 Dec 2026, documentation. Preserved the two complete briefs and added design, decisions, architecture, build, issues and delivery references.
- 14 Dec 2026, metadata. Supplied 92 missing metadata files, added a restoration audit and aligned local Android ID with com.mqindil.ourgrowingstreet.

- 14 Dec 2026, play corrections. Preserved a validated fallback, kept the return tote populated on tool changes, showed the garden route before opening the door and linked weekly watering to the wrist. Added route reuse, final reward readout and reproducible compile and regression checks.

- 14 Dec 2026, later visits. Linked recycled nursery supplies and bilingual journal results to new harvest and lunch actions. Adjusted deposits to rest on their tray, capped service distance and added a retry cue.

- 14 Dec 2026, recovery rehearsal. Independent checkout and tests passed on f46a9ad, including a byte-identical Arabic regeneration.

- 14 Dec 2026, packaging. Requested one cached Default Android build for f46a9ad. Unity acknowledged [Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) in the queue. No packaging or device success claimed.

- 14 Dec 2026, cross-account recovery. Fetched the active branch, verified the rollback ref and reran the standalone source, geometry, regression and compile checks. Recorded the Unity sign-in blocker for Android 12 and the remaining device checks. Source assets and gameplay were untouched.

- 14 Dec 2026, Android packaging verified. [Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) succeeded from `f46a9adf6a1af242f84d1604f590de4299e951df` and produced a 38.37 MB Android artifact. Device checks remain pending.

- 14 Dec 2026, Five-card lobby. Extended the live garden lobby with a centred orbit, five aligned touch previews, explicit actions and kit inspection. Existing story and garden loadouts use a shared availability check.

- 14 Dec 2026, Two-storey villa and anchored guidance. Moved the original bedroom furniture upstairs and added a hall, stairs, railings, landing, altitude checks, stair foot targets and an indoor route. Added fixed world arrows, radar heading and destination, plant borders and per-deposit leaf clearance.

- 14 Dec 2026, Portrait and room fit. Retained the 15-joint Hamza mesh and material pipeline. Adjusted face, shoulder and wrist fit, shoe and pack trim, planted lobby stance and indoor materials. Corrected the kilim overhang and secured the rail.

- 14 Dec 2026, Guided practice. Four task-bound in-engine demonstrations use the current garden, tools, wrist mesh, supervised pump, young fig, clean tap and neutral sorting samples. Replay and back controls restore the step. Start task returns to the existing practice rules. Added moving grabber hinges shared with play.

- 14 Dec 2026, Player inspection and guidance checks. Added 19 development scenarios, temporary save isolation, frame capture and diagnostics. Pinned the free garden objective independently of proximity, zoomed the villa radar, added a map preview pin and progress labels, aligned the desk with the window and expanded gesture and target checks.

- 14 Dec 2026, Garden soil and tool storage. Reused the loam texture for a thin irregular soil strip under the litter with a grassy edge. Added an anchored rack for the existing nursery scoop. Removing debris still requires the corresponding deposit. The rack follows the actual planting kit checkpoint.

- 14 Dec 2026. Recorded the preservation and adventure brief, implementation SHAs, clean-checkout tests and Unity acceptance sequence for 68b1041. No player changes in this record.
