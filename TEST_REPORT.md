# Verification

**MS-04 · Batch 8 · 1 January 2027**
Work on `feature/zar3a-ms04` under [V4](ZAR3A_V4_MASTER.md), [Appendix A](ZAR3A_V4_APPENDIX_A.md) and [later owner decisions](DECISIONS.md). Start with [HANDOVER.md](HANDOVER.md). [PR 4](https://github.com/mqindil/G1/pull/4) is a draft. Both connected Day 1 paths and cold restarts passed on [33db2be8](docs/ms04-review/batch-08/README.md). Review the new portraits and motion with the owner. A single free Android rebuild still requires approval. Keep GATE-04 open.

[Unity gallery and measurements](docs/ms04-review/batch-08/README.md) · [دليل تجربة الموبايل](docs/ms04-review/batch-08/phone.md)

[Unity](https://github.com/mqindil/G1/actions/runs/53184192301) · [.NET](https://github.com/mqindil/G1/actions/runs/53184192316) · [Linux signer check](https://github.com/mqindil/G1/actions/runs/53179071794) · [Unresolved movement and visibility flags](KNOWN_ISSUES.md)

---

## Historical archive through Batch 6

Earlier instructions, branch names, approvals and build links below describe their original dates. Use the current handover for decisions.

# Verification ledger

**MS-04 · batch 6 · open** · [Draft PR 4](https://github.com/mqindil/G1/pull/4) · [Unity comparisons](docs/ms04-review/batch-06/README.md) · [مراجعة بالمصري](docs/ms04-review/batch-06/phone.md)

[Unity Linux](https://github.com/mqindil/G1/actions/runs/53076640295) and [.NET](https://github.com/mqindil/G1/actions/runs/53076640308) passed on `9203b271`. G1 Arabic planted fava first and G6 English planted rocket first. Both sessions checked the saved post-C02 state. The earlier [failed run](https://github.com/mqindil/G1/actions/runs/53041412497) measured 233,740 triangles during Omar’s reply. The camera now skips the off-screen vendor double and the fixture resets the plot before filming. The new shot measured 158,290 triangles and 105 draw calls. See [the raw counters](docs/ms04-review/batch-06/APX-Day.csv). Phone performance, touch and voice sync remain unverified.

## Previous milestones

[MS-03 art review, captures and phone instructions](docs/ms-03.md)

**PR 2 review** [Stills, digit checks and the 27 earlier visual flags](docs/ms-02-review.md). The prior stair video belongs to the earlier source revision.

**30 Dec · MS-02 + VP-01.** [Current screenshots, tests and remaining checks](docs/ms-02-vp-01.md). Work is on feature/zar3a-ms02, draft PR 2. No Android package or merge. Await owner review at GATE-02.

**18 Dec · [Maadi walk](docs/maadi-pupil-review.md)** Blender 4.3.2 export and bind review. Offline survey passed 93 footprints and 12,816 trips. Six ground reach runs of 606 samples each. Story, station, two-language, bench, mesh, review and save probes passed. Both external reference compiles passed. No engine play or build.

**18 Dec · Street and lobby** Blender 4.3.2 exported six meshes. All 371,526 bytes of existing decompressed records match the parent. [Blender inspection](docs/validation/maadi-facades.jpg) uses simplified shells. Both external reference builds passed without warnings. PhoneUI passed 462 cells and 269 labels. StationUI passed 24 simulated paths including five tab positions, free exit and repeated Continue at C03–C12 with stubbed scene entry. Offline station, 12,816 trip, 129,600 shoe placement, preview and save probes passed. No Unity import, engine tests, GPU profile, device input or Android package.

**18 Dec · WebGL #1** Cloud log and packed resources verified for bfc7a18. Preview browser explicitly reported unsupported WebGL. No gameplay claim. Offline profile label passed synthetic manifest and eight fallback fixtures. SaveProbe passed 41 cold loads, five malformed primaries and four injected failures. Real Unity JsonUtility and profile visibility remain pending.

**18 Dec · C12** Six grades × two layouts with delayed arrival, eight-second fallback, stale input and one receipt passed. 24 simulated UI paths, 462 atlas entries, 269 labels, five landscape projections, 12,816 route trips, save and preview probes passed. Rechecked station model and both platform reference compiles after restricting the table approach. Real movement and rendering pending.

**18 Dec · Garden** Android development and WebGL reference compiles, 12,816 trips, 606 strokes, 129,600 shoe placements, 720 orders, 24 card paths, 41 cold loads and 10 predictions passed offline. No actual Unity contact or graphics test. Clean export check passed on 45e1a6b.

**18 Dec · Web** Offline WebReceiptTest passed a synthetic package and mocked host, rejecting altered data, wrong SHA, duplicate wasm and stale HTML. WebGL reference compile passed, Roslyn syntax checks passed for 55 scripts in four configurations. No Unity Editor API compilation, hosted run, phone capture or platform build.

**18 December 2026 · Offline evidence after C02–C12 changes** See [handover](HANDOVER.md) for source IDs. In GrowingStreetUnity run the following offline checks.

```sh
python3 ArtSource/Checks/Space.py --routes /tmp/v2routes.json
dotnet run --project ArtSource/Checks/StrideTest.csproj -- Assets/Resources/Maadi /tmp/v2routes.json
python3 ArtSource/Checks/BenchReview.py
python3 ArtSource/Checks/SaveProbe.py
python3 ArtSource/Checks/ReviewProbe.py
python3 ArtSource/Checks/StationUI.py
python3 ArtSource/Checks/PhoneUI.py
```

- Eight combinations of pump position, beds and exchange table. Passed 12,816 directed trips, 751,608 checked links and 40 quay traces. Thirteen approach fixtures include alternative approaches. Both maps have twelve numbered stations.
- Station and story models passed C01–12, 720 pickup orders, nine lunch paths, 110 story points, 6 grades and 2 exchange layouts. C02 rejects stale plot input. BenchReview checks C03 food on six grades and two serving orders, case, packing tray, paper and seed carrier. No physics simulation.
- SaveProbe passed 41 cold loads, five malformed primaries and four injected write failures for existing data. ReviewProbe passed 10 predictions, 55 comparisons and 15 replays with simulated time and callbacks. C03–12 session state is outside that save.
- 24 simulated card walks, 144 profile combinations, 460 Arabic atlas cells, 267 live labels and five landscape map sizes. Input arrival and rendering are simulated. No hardware touch, shaping or clipping verdict.
- Reaches, 129,600 shoe placements and 12,003 stair ankle samples checked. 103 of 10,200 grip samples remain inside the shaft. Inspect real skinned contact.
- Local Roslyn syntax parse of 55 files succeeded with Editor, Android development and release symbols. No Unity 6 binding, Editor import, Play Mode, FPS, device run, APK or WebGL. Older compile and render claims apply only to the cited snapshots.

**18 Dec · C05–C06** Final C06 survey passed 6,408 trips and 371,448 links, including the new door cabinet and dry-side switch. See [handover](HANDOVER.md) for offline geometry, language, model tests and runtime gaps. The 818 triangles in the Blender comparison show two alternative carriers together. The runtime creates one.

**18 Dec · `328b5ee` and preceding batches** Space.py and isolated StrideTest passed 6,408 trips, 368,984 links, 20 quay traces, 720 pickup permutations and 129,600 shoe placements. Corrected a test variable shadowing the gate span. The existing hand still has 103 of 10,200 samples inside the shaft. Earlier probes passed 24 simulated UI walks, 144 preference combinations, 41 cold saves, 5 malformed cases and 4 injected failures. PhoneUI checked 460 Arabic cells, 268 labels and five simulated map sizes. Roslyn parsed 55 source files for three symbol sets. No Unity assembly binding, Editor run, Android tests or GPU evidence. [Evidence](HANDOVER.md)

**18 Dec · Corrections** Reference Android development compile passed. 24 simulated profiles and C02–12 paths, 460 atlas cells, 6,408 trips, save and replay probes passed. No Editor or phone run. [Checklist](docs/visual.md#rejected-visual-baseline-and-correction-checklist)

**18 December 2026 · Environment** — Environment checks use .NET reference assemblies, exported geometry and simulated input. The Editor, PlayMode and phone run remain outstanding. [Environment checkpoint](docs/visual.md#environment-references)

**18 December 2026 · Characters** — Character regeneration matched nine packets. Ten bind rigs and the scaled planting reach passed offline checks. Unity acceptance remains open. [Character checkpoint](docs/visual.md#character-sheets)

**18 December 2026** — External checks only. No Unity import, shader build, Editor play, APK or phone measurement. See the block ledger for exact coverage. [Visual checkpoint](docs/visual.md)

**17 December · V2** — 24 simulated card paths and 6,408 route trips passed. Reference compilation only. Unity and Android remain untested. [Recovery, evidence and phone checks](docs/stations.md#c12--exchange-the-labelled-envelope-and-visit-again). Earlier plans below are historical.

**Current · 17 December 2026** — Follow the [ordered work, verification and phone checks](docs/phone-review.md) and [local diagnostics build guide](BUILD_GUIDE.md). Earlier plans below are historical. No Unity Cloud or phone acceptance assumed.

## 17 December 2026 · What If recovery

Source d4889dd64. Running python3 ArtSource/Checks/ReviewProbe.py from GrowingStreetUnity on .NET 8 reproduced a lost paper review on the old path when camera 0 threw. After the change all 55 comparison and 15 voluntary replay simulations passed across five decisions. Cases include missing images, card exceptions, stalled repair, optional replay exception and timeout, required exception and timeout followed by retry, pause, duplicate release and long waits. Real review iterators with simulated frames, camera, storage, input releases and lobby. No assertion about physical touch dispatch, GPU hangs or Android process recovery.

Space.py passed. StrideTest with Maadi assets and the exported route fixture passed 2,924 trips, 136,346 links, all five decisions, legacy checkpoints and 35 clips. Roslyn syntax checked for editor, development and player. No Unity compilation, APK, device test or footage.

## Archived plastic preview • base 2a647521d

300 offline geometry samples passed (fish 14%, bottle 11% minimum projected diameter; minimum separation 0.806 m). Roslyn syntax, Space.py, 2,924 route trips/136,346 links, story/stride suite and 25 isolated ReviewProbe simulations passed. FFmpeg pipeline passed a disposable synthetic encoder fixture. Unity compilation, rendering, capture cadence and visual review remain untested.

## V3 • NILE • moving boats and river review • parent 39d373dc9

Space.py passed conservative circular envelopes and 360 forward steps per boat, including pier and bank clearance. Isolated C# passed 3,000 swim steps with minimum centre spacing 0.615 m. ReviewProbe.py passed 25 simulated runs. Roslyn syntax and whitespace passed. At 9da6896f8, shaderc compiled the extracted Distance HLSL vertex and fragment entry points to SPIR-V in both gamma and linear variants. Unity transform, view and color helpers were stubbed. ShaderLab, URP integration and device rendering remain untested.

## V3 • FIG • root clearance • parent 02089e962

Roslyn syntax, whitespace, Space.py and isolated C# passed. Packed blade 748 vertices with 11.5 mm minimum projected clearance at sampled tilts. 606 reach samples, 2,924 trips, 136,346 links, 35 lesson clips and five decisions passed. Blender sampled planting and cover from extracted C# and the packed scoop with simplified colors and proxy ground, without UI or rig.

## V3 • PUMP • service trolley • parent 5c80fd0b9

101 C# extension samples passed forward motion, clearance bounds and pool alignment. Centreline length 2.085–2.176 m. Roslyn syntax, isolated checks and whitespace passed. Blender CPU renders used the extracted C# assembly and hose with a proxy lawn, flat colors and no characters or effects.

## V3 • HOME-01 • HOME-02 • parent 11160745d

Exported Bedroom.Shell and Furnish from current C# via a temporary transform adapter. Inspected the same two angles before and after at 560 × 320. [Bedroom geometry](docs/validation/bedroom-geometry-2026-12-16.jpg) shows the final Blender 4.3 Cycles study from local (0.39, 1.47, 1.46) toward (2.8, .99, 2.62) and (1.62, 1.37, .65) toward (1.96, 1.19, 4.51), 17 mm. Simplified materials, test light, no surrounding village or Unity camera. New Space.py lamp and curtain checks, 17 treads, both balcony paths and Roslyn syntax passed. Exported route fixtures match the 2,924-trip run byte for byte.

## V3 • STATE-01 • FILM-01 • parent 6c86aa2a8

ReviewProbe.py reproduced loss of the paper comparison before the patch when a previously viewed film's optional still threw. After the patch 25 runs passed (5 decisions × normal, missing images, throwing still, required film error, stalled still). Actual DecisionRun, Review, ResumeReview and WatchOnce iterators with simulated timing, pictures, camera, persistence and host recovery. Also ran isolated story, stride, packed grip and Roslyn syntax checks. No Unity execution.

## V3 • MAP-01 • STATE-01 • parent 177f48596

Isolated .NET 8 exercises zero and three previously unlocked stages across pending and closed comparisons. All five decisions, 35 clips, 2,924 directed trips and 136,346 route links passed. Space.py passed. Roslyn syntax checked. Unity inspection code added, not executed.

## V3 • STATE-01 • FILM-01 • UX-01 • parent 54412a4eb

Isolated .NET 8 passed matching and mismatched replay eligibility for all five decisions, interrupted reviews, duplicate releases, reward checks and 35 clips. Roslyn parsed Android, development and editor configurations. No Unity semantic build. Space.py also verified two balcony approaches, 17 treads, kitchen, 101 trolley positions, soil, pier and boat envelopes. Earlier project renders referenced below are historical. This recovery rendered Hamza only.

## V3 • MAP-01 • MAP-02 • NAV-01 • HOME-02 • parent 006f84369

Roslyn syntax pass under Android, development and editor symbols. Isolated .NET and Space.py passed 2,924 directed trips (136,346 links), 20 crossing traces, 9,720 edge bearings, story, grips and stride. Blender 4.3 rear view of packed Hamza at 57 degrees, 13 degree pitch, 480x216. Old 0.95/1.5/3.3 m showed cropped torso through undersized distant figure. New 1.35/1.9/2.78 m moved the free view left and increased frame coverage. Vertex colors and bind pose only. No Unity assemblies, player, full environment lighting or touch verification.

## V3 • STATE-01 • parent 4732a4fab

Isolated .NET 8 checks passed all five decisions, interrupted comparisons, duplicate releases, two picture losses with intermittent success and timeout cleanup. Space.py and 2,600 directed trips (125,028 links) passed. A stale local Hamza failed grip. Replaced local copies from GitHub, checked mesh hashes and reran successfully (10,200 hand samples, eight sectors, 2,364 shoe angles). Roslyn syntax only for Unity scripts.

## V3 • PLANT-01 • UX-01

Parent `ef2c6f5d8`. Exported the actual procedural fig mesh and packed Boulevard Scoop into a six-sample Blender geometry check. The first angle foreshortened the tool and hid much of its blade behind soil. Rerendered with the oblique view and reduced clods. Development reference compile and 35 clip transitions passed. No Unity lighting, touch or camera acceptance. Unity and phone pending. Files changed — Orchard.cs, StoryLessons.cs.

## V3 • WORLD-01

Parent `b6f3c9eb1`. Blender near and bank views revealed a cropped sail, then showed both complete hulls and sails after adjusting the near pass. 6816 west mesh vertices. Envelope checks pass for the full shader drift, bob, banks and pier. Space, reference development C# build, 2600 trips and 20 crossing traces passed. Shader execution and phone performance untested. Unity and phone pending. Files changed — Space.py, Distance.shader, MaadiSkyline.cs.

## V3 • FILM-01 • FILM-02 • STATE-01

Parent `0c70f411c`. Three Blender proxy poses using packed Vendor and Walker vertices showed the first hand too low and the wall sign clipped. Reframed and adjusted the contact pose, rerendered three frames. Floor and reach residual below 1 mm in this approximation. Added runtime contact assertions. Development reference compile, seven lessons, all five review paths, 12 retries, 2600 trips and stride passed outside Unity. Mobile cinematics and touch remain open. Unity and phone pending. Files changed — FamilyRig.cs, StreetInspection.cs, StreetOutcomes.cs, WasteJourney.cs.

## V3 • PUMP-01

Parent `4c42290c7`. The first four-frame Blender geometry check showed the line hanging in waves during deployment. A second export shows the remaining coil resting by the intake and the gauge rising as the patch shrinks. Space checks the docking sweep, support position and switch span. Development reference build, 2600 route trips (125028 links), story and stride passed. No Unity or phone test. Unity and phone pending. Files changed — Space.py, RecoveryYard.cs, StoryGarden.cs, StoryLessons.cs, StreetDecisions.cs, StreetInspection.cs, StreetWalks.cs.

## V3 • GARDEN-01 • PLANT-01

Parent `216166b85`. An isolated C# declaration-order probe reproduced (0, .058, 0) when Orchard came first. Both orders now give (1.85, .058, 4.25). Development reference compile, Space, 2600 trips, story and stride checks passed. These are source checks. Unity framing, hand contact and device acceptance remain open. Unity and phone pending. Files changed — Space.py, StoryTest.cs, GardenActions.cs, GardenGame.cs, LessonSequence.cs, Orchard.cs, RecoveryYard.cs, StoryJourney.cs, StoryLessons.cs, StreetInspection.cs.

## V3 • HOME-01 • HOME-02 • NAV-01

Parent `cf0a3646c`. Blender geometry review from six angles. Crown harness inspected 52703 triangles and 246 limb axes. Corrected a west gate shortcut and a market bypass. Space, development reference compilation and 2600 trips including 125240 links passed. Unity and phone pending. Files changed — Space.py, StoryTest.cs, Bedroom.cs, Canopy.cs, CourtyardArt.cs, GardenCamera.cs, GardenGame.cs, Limestone.cs, PatioRoute.cs, StoryHud.cs, StoryJourney.cs, StreetDetails.cs, StreetGuidance.cs, StreetInspection.cs.

## V3 • MAP-01 • MAP-02 • NAV-01

Parent `90fb1c7ad`. Projected the radar drawing routines for upstairs, hall and outdoor routes. Corrected vertical recenter math. Development reference compilation and 2600 trips passed. Unity and phone pending. Files changed — AdventureScreens.cs, DistrictMap.cs, GardenGame.cs, GardenOverview.cs, MaadiLobby.cs, StoryHud.cs, StoryJourney.cs, StreetGuidance.cs, StreetInspection.cs, StreetInterface.cs.

## V3 • STATE-01 • GARDEN-01 • UX-01

Parent `7a43f8fff`. Development C# reference build passed. Nested cleanup fault, five input locks, 720 orders and 2600 trips across four layouts passed. Unity and phone pending. Files changed — Space.py, StoryTest.cs, AdventureScreens.cs, FamilyWalk.cs, GardenGame.cs, StoryFilm.cs, StoryHud.cs, StoryJourney.cs, StoryLessons.cs, StreetDecisions.cs, StreetInspection.cs, StreetInterface.cs, StreetNavigation.cs.

## Corrective V2 • 16 December 2026

Clean detached worktree at [9f6ca93](https://github.com/mqindil/G1/commit/9f6ca9303e604dff4569ecccc4eac511be8250b1), project tree `1c0099213edfa38337764dd60f03b80a1fe02221`. Git integrity, whitespace and clean status passed. Recovery.py checked 398 tracked files, 14 records, 179 unique GUIDs and 115 Resources paths. Space.py supplied both trolley layouts to StrideTest. RuntimeCheck compiled 3 times with UNITY_ANDROID, UNITY_WEBGL and DEVELOPMENT_BUILD separately, zero errors and warnings. These are .NET 8 compile checks with UnityEngine.Modules 2021.3.33 references. They exclude Unity Editor scripts, the Unity 6 conditional path, actual URP rendering, IL2CPP and device execution.

| GitHub | Scope | Evidence |
| --- | --- | --- |
| [51f3de1](https://github.com/mqindil/G1/commit/51f3de1b5608d78c80082d8b0debcc383bb55648) | STATE-01 | External development compile and story suite passed, including 90 seconds of user wait, exception, timeout, double disposal, repeated releases and v1 restore. |
| [bb0ba86](https://github.com/mqindil/G1/commit/bb0ba861499b0a805421862bf0a131d4799a5a49) | HOME-01, HOME-02, MOTION-01 | External compile, 1,300 route pairs, 116,640 rim sweeps and stair envelopes passed. Blender proxy inspection of furnished rooms and both flight directions led to smaller nightstands and another clearance check. Canopy harness sampled 52,758 triangles and 246 wood axes. |
| [9914f3f](https://github.com/mqindil/G1/commit/9914f3f44e54825beffe06cf5b786adee659298b) | TOOL-01 | Compared two Blender hand poses with the actual packed wrist and proxy sleeve. Chose −28° roll. Development reference build passed, 103/10200 samples within handle radius, eight sectors, 240 projection cases and full non-route StrideTest passed. |
| [bd23e7f](https://github.com/mqindil/G1/commit/bd23e7fd74b5a687d27beba44b027c9494719ae4) | WORLD-01 | Blender inspection from above and sidewalk height used C# structural geometry. Separated pier and hinge, cleared the waterfront palms. Space passed 93 footprints, ≥0.486 m traffic clearance and 5922 reachable cells. Development reference build and 1300 directed trips with 62410 links passed. |
| [b871a97](https://github.com/mqindil/G1/commit/b871a9747d31c96c0c5058b66dac7f611abf526e) | CHOICE-01, CHOICE-02, FILM-01 | Development reference build, 34 clips across 7 lessons, 5 decisions in both orders, carry flags on reload, 720 pickup orders, retries and unchanged final 110 points passed outside Unity. |
| [4dc6b1c](https://github.com/mqindil/G1/commit/4dc6b1c9229930096cbf5a5ec36cd2a29fe2f38f) | UI-01, NAV-01, NAV-02 | Inspected SVG output of the minimap drawing logic with stub primitives for two floors and the crossing, adjusted label contrast and the exit. Lobby extents stayed within 9.5–77.6% of height on four ratios, above cards at 83.1%. Three reference builds, 155 carousel checks and 1300 route trips with sampled shortcuts passed. |
| [83c4884](https://github.com/mqindil/G1/commit/83c48847fcb2865747eeb5f6f8ac9feee25ea403) | WORLD-02 | Blender comparison using emitted C# geometry at quay height and on the diagonal exposed a bare corner, then a second pass checked coverage. Distant vertices fell from 16420 to 13724. Canopy envelope harness passed 52758 triangles and 246 wood axes. Development reference build and layout survey passed. |
| [9f6ca93](https://github.com/mqindil/G1/commit/9f6ca9303e604dff4569ecccc4eac511be8250b1) | NAV-01, STATE-01, CHOICE-02, MOTION-01 | Continuous planar steering initially cut the pump pedestal at 24 Hz. All ten traces on both trolley layouts at five rates now pass, including a traffic hold. 1300 route pairs, the full console suite and Android, WebGL and development reference compiles passed. |

### Integrated results

- Space survey covered 93 footprints, 23 story sites, 5,922 reachable grid cells, a 1.535 m flight and 2.768 m measured headroom. The sampled traffic envelope left at least 0.486 m. The 64-point soil boundary contains all six litter centres. Trolley motion and the operator turn passed 101 paired samples.
- The 1,300 directed routes cover 62,410 grid links. A new continuous-position test first failed at the pump pedestal at 24 Hz. FirstTurn now checks the true launch position. The planar test passed at 24, 30, 60, 90 and 120 Hz for parked and stored equipment. Actual capsule dynamics and traffic timing still need the player.
- The final suite passed 116,640 planter approaches, 129,600 shoe placements, 12,003 stair ankle checks and 240 grip and tip projections. Grip vertex counts measure proximity and cannot establish visual pressure or clean skinning.
- 155 carousel checks, seven lessons with 34 clips, introductory checkpoints, v1 saves, 21 malformed states rejected, both choice orders, all 720 pickup orders, 12 retries and 110 final points passed. Standalone exception, timeout, replay and release tests do not establish Android touch behavior.

Blender used isolated source geometry, substitute lighting and materials, and a packed hand with a proxy sleeve. The minimap used an SVG drawing adapter. These checks omit production shading, wind, camera obstruction, actual fonts and animated contact. The APK views do not establish a fix. Record Unity logs, comparison captures, interruptions, device profile and frame measurements separately.

## Clean corrective source • [93f5ffb](https://github.com/mqindil/G1/commit/93f5ffb3aecf8adadcc7c3ee4c1e89b1dfc69622)

Fetched commit `93f5ffb3aecf8adadcc7c3ee4c1e89b1dfc69622` on [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration). An independent local clone without hardlinks matched project tree `14193ffa75741b5aba663a6ac59e648e73d2b52c`. Git fsck, diff whitespace against 61e6098 and post-test clean status passed.

| External check | Observed result |
| --- | --- |
| Recovery.py | 398 tracked files, 14 records, 179 unique GUIDs, 115 resource paths |
| RuntimeCheck on .NET 8 | UNITY_ANDROID, UNITY_WEBGL and DEVELOPMENT_BUILD separately, each with zero warnings and zero errors. UnityEngine.Modules 2021.3.33 compile references only |
| Story and review | Five busy comparisons, duplicate release suppression, both first choices, shared film, interrupted reviews, 21 invalid saves rejected, v1 loads, 720 pickup orders, 12 retries, four handoffs and 110 points |
| Teaching and UI logic | 155 carousel assertions, seven lessons, 33 clips, first movement at five rates, old and new guide state, nine lunch paths |
| Space and PatioRoute | 76 surveyed footprints without overlap, 17 treads, both balconies, 101 cart and operator positions, 23 reachable destinations. Production route solver checked 1,300 directed trips and 57,886 links between 26 points in two cart layouts |
| Character | 12,003 stair ankle positions, 2,364 shoe angle checks, 10,500 paired motion samples, 129,600 shoe placements and 240 first-person projections. Grip samples inside the shaft fell from 7,116 to 103 of 10,200 with eight contact sectors |
| Ground tools | 606 full-depth samples, maximum wrist reach 0.4071 m, sapling release 0.4313 m, packed arm length 0.4428 m |

During development, isolated Blender views checked simplified room geometry, the landing, balconies and packed first-person grip angles. A separate external harness sampled canopy generation with a sway allowance. It retained 53,247 leaf triangles, excluded 1,149 and found no house intrusion among retained faces or 246 sampled branch axes. These were geometry checks only. The supplied phone screenshots describe the earlier build.

**Pending** Unity 6 import, IMGUI event timing, real controller and contact traces, mobile screen and camera captures, pause or termination recovery, URP rendering and performance. The [inspection guide](BUILD_GUIDE.md) starts with ReviewTouch. No live Unity Cloud query, build, upload or APK in this update.

**Corrective • Route and planting integration • from fb8c2fa** All three RuntimeCheck defines compiled externally. Space and the production PatioRoute solver passed 1,300 directed trips with 57,886 checked links across two cart layouts. In 606 full-depth dig and cover samples the furthest wrist was 0.4071 m from the shoulder. Release needed 0.4313 m of a 0.4428 m arm. The pure story and movement suite passed. Unity and device verification pending.

**Corrective • Responsive teaching and outcomes • from c5ca179** External development and Android-symbol compiles passed. Seven lessons, 33 clips, all five responsible-first and retry branches, interrupted reviews, score and later consequences passed model tests. The latest landscape and stride regressions passed. Unity and device verification pending.

**Corrective • Grip fit • from 637440f** Inspected two Blender bind-pose crops. GripTest sampled 10,200 points on 680 triangles. Inside-shaft samples fell from 7,116 to 103 with all 8 sectors contacting. External compilation, 240 projections and regression suite passed. Unity and device verification pending.

**Corrective • Outside and adult assistance • from 166cc01** Space.py passed 101 paired positions and arc samples, disposal and stall approaches, gate and traffic checks. External Android-symbol and development compiles passed. PumpRun now requires visible transport and connection. Unity and device verification pending.

**Corrective • Home and garden • from 6cbd4da** Inspected four isolated Blender layout views. External development compile, model suite including 12,003 stair samples, 5 rates, 17 steps, balcony routes and 23 destinations passed. Unity and device verification pending.

**Corrective • Lobby, map and directions • from 894e34e** External development compile, 155 carousel checks, all four lobby projections, Space, StoryTest and StrideTest passed. Unity and device verification pending.

**Corrective • Comparison controls • from 61e6098** The busy state rejected all comparison pointer events after Update admitted them. No timescale write was found. External development C# succeeded. Five comparison gates passed replay twice, Continue and duplicate-release tests. StoryTest and StrideTest passed. Unity and device verification pending.

## Clean source check • [b10e331](https://github.com/mqindil/G1/commit/b10e33188493f287e1908e9322cd22707b2b99b7)

A fresh detached clone of the fetched commit used independent Git objects and the existing offline .NET package cache. Project tree `1808c9c400ca4bb96aff9104302dabd2abd4f41e`. Git integrity, diff whitespace and a clean post-test worktree passed. No Unity session was available.

| Check | Observed result |
| --- | --- |
| Recovery.py | 398 tracked files, 14 records, 179 unique GUIDs, 115 Resources paths |
| RuntimeCheck | UNITY_ANDROID, UNITY_WEBGL and DEVELOPMENT_BUILD against UnityEngine.Modules 2021.3.33. Zero errors and warnings in each. Editor scripts, URP shaders and platform packaging require Unity |
| First walk | At 24, 30, 60, 90 and 120 Hz the distance threshold advanced once. Idle, blocked, short, legacy and already advanced cases stayed put. Sampling now follows the movement sweep in Update because LateUpdate clears travel before the next Update. The controller and bag reload still require FirstWalk |
| Motion | 12,003 ankle positions, five step envelope rates between 24 and 120 Hz, 2,364 packed shoe angles, 10,500 paired pose samples, 129,600 placements and 240 grip/tip projections. Mathematical coverage only |
| Space.py | 76 broad-phase footprints, both balcony paths, 17 steps, porch turn, 64 soil boundary samples, all six pieces, fig and pool, Grandpa and pump access, 23 destinations, 4,835 reachable cells and four landscape lobby projections |
| StoryTest | 21 invalid records rejected. Both first choices for five decisions, reload before and after viewing, shared water consequence, 12 retry loops, 4 handoffs and 110 points. All 720 collection orders, 7 lessons, 33 clips, 155 carousel assertions, delayed rewards and 9 lunch paths passed |
| Blender | Inspected four pairs of packed family meshes and generated room geometry. Rechecked the double bed after opening a side aisle. These inspections omit Unity camera collision, runtime materials and animation |

Still required in Unity 6 and on Android are input, comfort, reach, foot contacts, arm/can alignment, camera and lighting, floor depth, GPU timings, marker stability, live card rendering and PlayerPrefs persistence. The [inspection entries](BUILD_GUIDE.md) are prepared, not executed. No APK or cloud status was produced.

**15 Dec 2026 • J • Integrated clearance, review and first-person checks • base a51f1be** RuntimeCheck Android, WebGL and development compiled externally. Passed 240 projected grip/tip samples, 12,003 stair samples, 33 clips, 720 pickup orders, 21 invalid profiles and both orders of all five decisions. Space verifies both balcony approaches, the porch turn, the adult and pump approach, 4,835 grid cells and 23 targets. External checks only. Unity and Android acceptance pending.

**15 Dec 2026 • H–J • Consequence scenes and probes • base 5faedb3** RuntimeCheck Android, WebGL and development variants compiled outside Unity. 33 lesson clips and decision tests passed. Added runtime assertions comparing the live and saved state before and after each film. These assertions await Play Mode. External checks only. Unity and Android acceptance pending.

**15 Dec 2026 • G–I • Decisions, recovery and What If • base 503ddc9** RuntimeCheck Android and development, Space and StoryTest passed, including both orders of five choices, shared water film, interrupted comparisons, 21 invalid records and duplicate-award rejection. External checks only. Unity and Android acceptance pending.

**15 Dec 2026 • F • Object lessons • base d92545a** Android and development RuntimeCheck, 7 lessons, 33 clips, category order, pause, replay, manual progression, recap and mission binding passed. External checks only. Unity and Android acceptance pending.

**15 Dec 2026 • D–E • Guidance and first walk • base 2460ef4** Android and development RuntimeCheck, two-room geometry recheck in Blender, Space, story guide bounds, family intro reload, legacy and route tests passed. External checks only. Unity and Android acceptance pending.

**15 Dec 2026 • C • Home and restoration ground • base 68e0606** Blender geometry inspection identified a tight grandparents’ entry, corrected in source. Space passes two balcony paths, 17 treads, all six waste centres, 23 destinations and 4 lobby projections. RuntimeCheck Android and development, StoryTest and stride checks pass. External checks only. Unity and Android acceptance pending.

**15 Dec 2026 • B • Family portraits • base 14fb7be** Blender side-by-side review of all four packed meshes against 14fb7be, Android RuntimeCheck, StrideTest, Space and 4 lobby projections passed. External checks only. Unity and Android acceptance pending.

**15 Dec 2026 • A • Grounding and grip • base 397d779** RuntimeCheck Android and development compile, StrideTest including 12,003 ankle positions, envelope tests at five rates and StoryTest passed. External checks only. Unity and Android acceptance pending.

## Clean checkout • 15 December 2026 • [6ef4385](https://github.com/mqindil/G1/commit/6ef4385aeb7856ba6fa1dc64fb91e58853a70fe1)

The fetched GitHub revision and staged tree matched. A new local clone from that commit was checked out detached. Tests left the checkout clean. A comparison against 0846e99 found no change to existing metadata, the scene, packages or project settings.

- Recovery.py passed for 392 tracked files, 14 records, 176 unique GUIDs and 115 Resources paths.
- RuntimeCheck compiled against UnityEngine.Modules 2021.3.33 with each of UNITY_ANDROID, UNITY_WEBGL and DEVELOPMENT_BUILD. Zero warnings and errors. The Editor assembly, Unity 6 conditional APIs and target players were outside this check.
- 155 carousel assertions, seven lesson sequences with 29 clips, 720 pickup orders, 16 invalid saves, nine lunch paths and delayed effects passed. These exercise rules and cursors. Touch delivery, visuals and persistent device storage need real play.
- 2,364 packed shoe angles, 12,003 ankle positions, 129,600 fixture approaches and locomotion checks at 24/30/60/90/120 Hz passed. Spatial checks found routes to 23 targets including the new ground-floor furnishings as obstacles.
- Packed bind-pose projection at eight rotations on 1024×768, 1280×720, 2400×1080 and 2160×1080 reached 10.3–74.0% of the safe height. The cards start at 80.5%. This calculation excludes animation, occlusion and GUI rendering.
- No Unity Editor playback, game screenshots, cloud submission or Android build was performed. The Blender reviews below are geometry inspections outside the production renderer.

## 15 December 2026 • M5 • Packing and equipment • from 16543d4

All three RuntimeCheck configurations compiled against 2021.3.33 modules with zero errors or warnings. Seven lesson bindings and 29 steps passed, alongside all nine lunch paths, the 155 carousel checks, saves, walking and geometry tests. Unity Editor, packaging and phone acceptance remain unverified.

## 15 December 2026 • M4 • Shared home • from 81fa20a

Blender geometry check of the hall and kitchen from Bedroom.cs. Space checked 17 steps, kitchen and dining approaches, 23 destinations, and the packed silhouette at eight angles for each of four landscape safe areas. External script checks, movement tests and story rules passed. Unity Editor, packaging and phone acceptance remain unverified.

## 15 December 2026 • M3 • Hamza • from 970b286

Blender comparison of packed front, oblique and rear views plus face detail. Corrected separated hair and shoe trim. 19,665 vertices and 35,836 triangles (previously 18,598 and 33,352), 15 unchanged bind points. 2,364 packed sole angles and 12,003 stair positions passed. Three external script compilations, stride, story and space passed. Unity Editor, packaging and phone acceptance remain unverified.

## 15 December 2026 • M2 • Visual practice • from a7c190b

External Android, WebGL and development script checks compiled. All 26 shots across six lessons passed cursor, replay, pause, recap and objective tests. Save, stride and space regressions passed. Unity Editor, packaging and phone acceptance remain unverified.

## 15 December 2026 • M1 • Lobby • from 0846e99

RuntimeCheck compiled with Android, WebGL and development symbols against cached 2021.3.33 modules. 155 gesture assertions, 720 sorting orders, movement, lunch and route checks passed. Unity Editor, packaging and phone acceptance remain unverified.

## Recovery baseline, 14 December 2026

- Android 11 in Unity Build Automation showed Success, Windows Micro, source ccf75b0be82be9f091975a8764dd5b9fab250b6e, 38.39 MB, 19:12 billable. This is the pre-restoration build. The user tests manually on Android.
- adff148 was read back from GitHub with tree 322363e1c08016e2264c9ad591ef901fd464411a. Seven incremental checkpoints from the previous branch are present.
- Standalone runtime script compilation passed with .NET SDK 8.0.408, netstandard2.1, C# 9 and UnityEngine.Modules 2021.3.33 for separate UNITY_ANDROID and UNITY_WEBGL defines. This excludes UnityEditor, platform toolchains, shaders and Unity 6 specific branches.
- StrideTest and StoryTest used a .NET console harness. Results included six deposits, three failed choices per material, four successful handoffs, 110 points, repeated-save serialization via System.Text.Json, a routing detour, nine lunch paths, 2,364 shoe angle checks, 10,500 paired motion samples and 129,600 shoe placements. Sampling rates 24, 30, 60, 90 and 120 Hz are simulated inputs.
- Space.py checked 76 original footprints, NPC and traffic paths and the opening gate, plus 23 story targets with 4,990 reachable survey cells. It found a tree waypoint within the rim clearance. The approach moved from 0.93 to 1.16 m and the check passed. This broad-phase model cannot reproduce CharacterController physics or moving crowds.
- External geometry review in Blender used the C# builders via a temporary geometry adapter. Five angles covered the room, bed, nursery, pump and tree. Room and nursery were reviewed again after improving the door surround, windows, counter and serving hatch. No Unity screenshots were taken. That disposable adapter is not a runtime or build dependency.
- Play Mode, actual PlayerPrefs/JsonUtility recovery, controller contacts, URP lighting, Android performance, heat and touch feel have not been measured. No FPS or timing acceptance is inferred. The current target is stable 30 fps on a representative mid-range phone.

## Live acceptance procedure

Use the sequence in NEXT_STEPS.md. Record device, build ID, commit, resolution, cold start, median and p95 frame time, peak memory and temperature after sustained play. Include shots of the bedroom, full route, grabber and tap in both views, sunset, week changes and each consequence. Preserve a clean and an upgraded profile. For each failure write task ID, position, camera, prior checkpoint, expected result, observed result, repair and retest. Never store a child's identity or screenshots containing private data.

## Metadata milestone

Recovery.py on the staged project passed for 378 tracked files, 14 records, 170 distinct GUIDs and 115 resource paths. Checked scene linkage, required packages, resource keys, compressed rig headers, weather size, LFS placeholders, local documentation links and credential file extensions. No existing GUID was regenerated.

## Continuity and gameplay regression checks

After 345bf11 the console run passed all 720 collection orders, 14 malformed checkpoint states, a blocked and reopened route, a changed target and reuse of a matching survey. The earlier motion, branching, lunch, placement and Space.py checks passed again. The tracked RuntimeCheck project compiled both defines with zero warnings and errors. On-device resume, hand animation, planned route through the manually opened door and bag rendering during delivery still need real playback.

## Delayed results and placement

After 178bbbd the checks passed 16 malformed states, both orders of later visits, v1 JSON without the new fields, no duplicate benefits, 720 pickup orders and five sampled handoff approach rates. Both external compile passes remained clean. Space.py again found 23 targets. Reviewed three additional static views in Blender of the nursery supplies, sorted items and paired desks. Removed the rear-row 27 mm lift and inspected an additional lower view of the trays. These renders omit runtime materials, motion, lighting and collision response.

## Independent checkout on 14 December 2026

A fresh single-branch clone of [f46a9ad](https://github.com/mqindil/G1/commit/f46a9adf6a1af242f84d1604f590de4299e951df) matched tree 55cc7771951056db1fa11f13eefedb46d237c2cf. Git fsck --full passed. Recovery.py checked 380 tracked files, 14 records, 170 distinct GUIDs and 115 resources. Space.py, StrideTest including StoryTest and both RuntimeCheck configurations passed on the new checkout. Regenerating the Arabic atlas and index left Git clean. This proves independent source recovery without a chat or an original worktree. Cloud permissions and device play are separate.

## Android build request on 14 December 2026

Before submission, history showed Android 11 as the latest run and no matching request. Included Windows allowance showed 176 of 200 minutes used. Requested one normal cached build for Default Android only, branch feature/maadi-restoration, pinned input f46a9adf6a1af242f84d1604f590de4299e951df. No subscription or saved target change. Unity displayed “Build started” and Queued for [Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12). The details screen confirmed the branch, Unity 6000.7.0f1, Windows Micro and “Waiting for commit ID”. Requested and resolved revisions must be distinguished until checkout. No APK, final chargeable duration, download, installation or play result was observed for this request.

## Cross-account recovery check, 14 December 2026

- Fetched the active branch and independently cloned `da6ea7312d29dc5dcff86d68a16428a4dd00ee84`, tree `83cc2f449469f76060ecb88c5ad280c80911cb34`. `git fsck --full` passed and `GrowingStreetUnity` is byte-identical to the tree at requested build input `f46a9ad`. The Android 11 rollback ref still resolves to `ccf75b0be82be9f091975a8764dd5b9fab250b6e`.
- Recovery.py passed for 380 tracked files, 14 records, 170 GUIDs and 115 resource paths. Space.py found 76 footprints, zero reported overlaps, 23 reachable targets and 4,990 survey cells. The gate sprint passed at five simulated update rates.
- StrideTest and StoryTest passed under .NET SDK 8.0.408. Covered 720 pickup orders, six deposits, 12 retry cases, four handoffs, 110 points, 16 invalid checkpoints, v1 loading, delayed results, obstacle routing, nine lunch paths and 129,600 shoe placements. RuntimeCheck compiled Android and WebGL defines with zero warnings and errors against UnityEngine.Modules 2021.3.33.
- Source inspection found the live lobby with character rotation and equipment preview, movement and both camera views, villa interior and garden, mission UI and maps, the two restoration missions, separate water sources, planting and care, the existing bean harvest and market loop, bag and tool handling, local two-player flow, and current and legacy save paths. The standalone tests cover model and geometry behavior. Actual Unity input, animations, interaction reach, rendering, duel turns, and PlayerPrefs across device restarts still need play verification.
- Reviewed the two briefs, Level 1 contract and the documented Growing Green Habits curriculum mapping. The original condensed proposal was unavailable for direct review. Stops 4–10 are still locked.
- Android #12 redirected to Unity sign-in. Its current status, resolved commit and artifact remain unverified. No build was triggered. Android #11 remains the last package with recorded success.

## Android #12 result, 14 December 2026

- Unity Build Automation showed [Success](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) at 5:42 PM Cairo time for Default Android, branch feature/maadi-restoration, resolved revision `f46a9adf6a1af242f84d1604f590de4299e951df`. Cached run on Unity 6000.7.0f1 and Windows Micro. Elapsed 19:59, billable 13:35.
- Artifacts listed the 38.37 MB Android output and the overview showed bundle ID `com.mqindil.ourgrowingstreet`. The signing certificate, version code, installation and device play were not verified. No build was triggered during this check.

### Five-card lobby • 14 December 2026

Baseline 1920671. Android and WebGL standalone compilation passed. Story, stride and spatial checks passed including all 720 pickup orders. Unity rendering and touch acceptance remain pending.

### Two-storey villa and anchored guidance • 14 December 2026

Baseline 6e7e16d. Both external C# builds passed. Space.py passed the upper and lower paths, 17 tread dimensions and 23 ground destinations across 4,944 cells. StrideTest passed including 16 invalid saves. Capsule grounding and live camera clearance require Unity.

### Portrait and room fit • 14 December 2026

Compared original and candidate bind poses frontally and checked the candidate side and rear in Blender. 18,598 vertices, 33,352 triangles, same 15 joint order, adjusted arm positions, sole minimum 0. Checked three room angles externally and measured all 35 corrected motifs on the rug. Both compile targets clean. Story, stride, space and reach console checks pass. No Unity playback.

### Guided practice • 14 December 2026

Base 1ac7888. 4 bindings and 17 steps passed early skip, replay, back and final result checks. 720 pickup orders, old v1 saves, stride, route, reach and space passed. Android, WebGL and development static compiles clean. The demonstrations still need Unity camera and touch tests.

### Player inspection and guidance checks • 14 December 2026

Base 24f753e. RuntimeCheck Android, WebGL and DEVELOPMENT_BUILD compiled with zero warnings or errors. Passed 55 gesture decisions, 16 selected and nearby pairs, 4 lesson sequences, 720 pickup orders, 16 malformed states, 9 lunch paths, 129600 shoe placements, 17 treads and 23 routes. External assemblies exclude the UnityEditor API. No Unity capture, Play Mode, APK or device result for the new code.

### Garden soil and tool storage • 14 December 2026

Base 6b0c46f. All 64 boundary samples clear fixed fixtures. Four intended litter centres inside the soil strip. Space.py retained 23 destinations and the upstairs path. Three external compiles were clean. All console regressions passed. No Unity or device execution.

### Final clean checkout • 14 December 2026

Gameplay revision `68b1041be9ea1e8d9b4abbbfa46cd86b5ec870a7`, tree `223a5c59e6ed782c162d116888e1e7531230c5f5`. Verified against a fresh fetch of feature/maadi-restoration. The six implementation commits descend from 1920671. No deletions or edits to inherited .meta files, scenes, project settings or package declarations. The original Hamza asset path and ID remain in place.

- Git object integrity and whitespace checks passed. An independent local clone of the fetched objects checked out the exact SHA without copied project caches. Recovery.py passed 390 tracked files, 14 records, 175 unique GUIDs and 115 Resources paths.
- RuntimeCheck compiled UNITY_ANDROID, UNITY_WEBGL and DEVELOPMENT_BUILD separately with zero warnings and errors against UnityEngine.Modules 2021.3.33. Editor-only APIs and URP were outside this harness.
- Gesture rules passed 55 cases and 16 selected/nearby combinations. Lesson data passed four bindings and all 17 replay, back, result and early-advance checks. Story passed 720 pickup orders, 12 retries, four handoffs, 110 points, 16 rejected invalid states, v1 round trips and both delayed-result orders. Nine lunch paths passed.
- 2,364 packed shoe angle checks, 10,500 paired motion samples, 129,600 placement checks, 21,000 swing samples and five simulated rates passed. Space.py checked 76 initial footprints, 17 treads, 64 soil boundary samples and 23 destinations across 4,944 reachable grid cells.
- Blender inspected bind geometry and selected room views using a temporary adapter. All figures above concern source, packed data or geometry. No Unity runtime, captured game screenshot, real touch gesture, live door traversal, device frame measurement, new WebGL player or new Android build was verified.
