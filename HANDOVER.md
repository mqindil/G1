# Zar3a · start here

**MS-05A · first batch · 2 January 2027**

The owner accepted Batch 8 faces and contact evidence for MS-04 and authorized the start of A on `feature/zar3a-ms05a`. The [single Android rebuild](https://github.com/mqindil/G1/actions/runs/53190402606) used `cc7b0b31`. No further Android build is authorized. Keep MS-04 and GATE-04 open, [PR 4](https://github.com/mqindil/G1/pull/4) in draft and main untouched. Keep device reports private.

See the [roadmap](ROADMAP.md). This batch replaces transient card cameras with ten illustrations, checks actual choice and comparison pixels, synchronizes Hamza’s body with shot changes, prepares the bag for test shortcuts and orders cutaway rig initialization. Test results belong to the new branch runs. Device acceptance remains open.

## Next checks

- Verify Unity connected Grade 1 Arabic and Grade 6 English, card interiors, direct C10 to C11, first-person transitions and cutaway playback. Inspect the device console for bone mismatch errors and missing font warnings.
- Continue A with the house and indoor camera, staged startup, shader warm-up, pinned settings and save checks. Track broken Arabic as critical through B.
- لما تتاح نسخة موبايل معتمدة، افتح اللعبة وقيس أول استجابة. جرّب الزرع والري من منظور الشخص الأول، واطلع وانزل السلم. اتأكد إن الصورتين واضحتين قبل أي ضغطة وفي المقارنة. جرّب إعادة مشهد الورق والدخان. في ملف الاختبار بس، اقفز للمحطة ١٠ وكمّل لـ١١. ابعت التقرير بشكل خاص.

## Historical MS-04 handover

The following instructions and pending approvals describe the state before the Android rebuild. The current status above supersedes them.

**MS-04 · Batch 8 · 1 January 2027**
Work on `feature/zar3a-ms04` under [V4](ZAR3A_V4_MASTER.md), [Appendix A](ZAR3A_V4_APPENDIX_A.md) and [later owner decisions](DECISIONS.md).

[Draft PR 4](https://github.com/mqindil/G1/pull/4) covers Day 1 in `GrowingStreetUnity` with Unity 6000.0.58f2 URP. Use this page first and update it at each batch. The default branch `main` is outdated.

## Exact next step

Review the [nine portraits, expression sheet, gate dialogue and movement video](docs/ms04-review/batch-08/README.md). **Approval pending.** Ask the owner for exactly one free Android debug rebuild. The previous authorization was spent on [run 53169166297](https://github.com/mqindil/G1/actions/runs/53169166297). No new APK is available. Keep the active Android workflow unchanged while waiting. Keep PR 4 in draft, MS-04 and GATE-04 open and MS-05 on hold until the owner's private [phone report](docs/ms04-review/batch-08/phone.md) has been reviewed.

## Verified source and evidence

- Tested game source [33db2be86605b9547fdce0f99801c0dcdb0bff8c](https://github.com/mqindil/G1/commit/33db2be86605b9547fdce0f99801c0dcdb0bff8c) passed [Unity](https://github.com/mqindil/G1/actions/runs/53184192301) and [.NET](https://github.com/mqindil/G1/actions/runs/53184192316). The head with player evidence is [11d8a5c6a476cbcfb08880d71505e4e40eb5883a](https://github.com/mqindil/G1/commit/11d8a5c6a476cbcfb08880d71505e4e40eb5883a). Use the [live branch head](https://github.com/mqindil/G1/commits/feature/zar3a-ms04/) for subsequent documentation changes.
- Connected C01–C02 and cold restarts passed in Grade 1 Arabic and Grade 6 English. Peaks across views were 107 draws and 177,156 triangles. The warmer soil study remains local to the home garden at sunset. The owner still needs to review the revised faces and motion.
- The side camera shows the new trolley clearance and seated bed pivot. Neither route flagged penetration, Gedo sliding or early opening skips. Verify three bed movement flags and nine objective visibility flags in [the phone guide](docs/ms04-review/batch-08/phone.md). See [remaining issues](KNOWN_ISSUES.md) for device-only checks.
- Retain the approved gameplay, saves, body proportions, hair, clothing, hijab and map behavior. The [reference archive](docs/visual-polish/README.md) passed [verification](https://github.com/mqindil/G1/actions/runs/53138664089). Leave it outside Assets.

## Android status and installation safety

- Android source [09b52da0](https://github.com/mqindil/G1/commit/09b52da0a00f5d502551e5140158409816483304) differs from the tested Batch 7 game (6d1fc498) only in build automation. Unity and the scene receipt check passed. The job printed a size of 71,644,799 bytes and SHA-256 `d8060b593b074f10f077d80a060f5c79f0259ad9a42a8fcb35ae89c9fdc85329`. It reported no signer result and retained no APK. No install was attempted.
- The last downloadable [MS-03 diagnostics job](https://github.com/mqindil/G1/actions/runs/52918361729) generated `Zar3a-2083aa95dc26.apk` before Day 1. Keep ID `com.mqindil.ourgrowingstreet.diagnostics`. The old runner used automatic debug signing and the private key is unavailable here. An in-place update requires a compatible signer. Never uninstall to work around a mismatch.
- The [read-only Linux test](https://github.com/mqindil/G1/actions/runs/53179071794) verified that archived APK, alternate archive names, a simulated no-v1 report and a different-signer warning. The [log excerpt and test output](docs/ms04-review/batch-08/signing.md) explain the remaining uncertainty. No assertion in the old run was uniquely identified as the cause.
- Only after explicit approval for one free rebuild, replace the active phone workflow with the [inactive template](ci/android/zar3a-ms04-phone.yml) in the single authorized build commit. Use the dedicated marker once and keep automatic debug signing. Check the receipt, SHA-256, signature, ID and provider. Preserve all existing data. If the signer differs, use a separate device only. Hold installation for any unknown result. No further retry without new approval.

## Branches and account changes

| PR | From | Into | State at handover |
| --- | --- | --- | --- |
| [1](https://github.com/mqindil/G1/pull/1) | feature/zar3a-ms01 | feature/maadi-restoration | Open draft with MS-01 and the merged MS-02 and MS-03 |
| [2](https://github.com/mqindil/G1/pull/2) | feature/zar3a-ms02 | feature/zar3a-ms01 | Merged at 6547708f |
| [3](https://github.com/mqindil/G1/pull/3) | feature/zar3a-ms03 | feature/zar3a-ms01 | Merged at 8680341b |
| [4](https://github.com/mqindil/G1/pull/4) | feature/zar3a-ms04 | feature/zar3a-ms01 | Active draft, awaiting phone review |

Give the next account the [branch-specific handover](https://github.com/mqindil/G1/blob/feature/zar3a-ms04/HANDOVER.md) and PR 4. Verify the branch selector and latest SHA before editing. A future owner-approved, docs-only PR could put a link on main. Keep both open drafts and the default branch unchanged.

---

## Historical archive through Batch 6

Earlier instructions, branch names, approvals and build links below describe their original dates. Use the current handover for decisions.

# Resume Our Growing Street

**MS-04 · batch 6 · open** · [Draft PR 4](https://github.com/mqindil/G1/pull/4) · [Unity comparisons](docs/ms04-review/batch-06/README.md) · [مراجعة بالمصري](docs/ms04-review/batch-06/phone.md)

Continue Day 1 on `feature/zar3a-ms04` from [the tested source](https://github.com/mqindil/G1/commit/9203b2712b7147f16ed696e8aeed49916b8987f0). The gate dialogue, crop close-ups, seed choices, puzzle and excess-water recovery are in the gallery. Both Linux sessions reached the saved checkpoint after C02. Keep the 58 dialogue IDs, 116 placeholder clips and Android TTS fallback until recordings are available. Review the owner's phone report before merging or closing MS-04.

## Previous milestones

[MS-03 art review, captures and phone instructions](docs/ms-03.md)

**PR 2 review** [Current screenshots and source generators](docs/ms-02-review.md). Arabic story, garden and market captions come from ArtSource/story_labels.py and the TMP runtime. No new video, APK or MS-03 work.

**30 Dec · MS-02 + VP-01.** [Current screenshots, tests and remaining checks](docs/ms-02-vp-01.md). Work is on feature/zar3a-ms02, draft PR 2. No Android package or merge. Await owner review at GATE-02.

**18 Dec · [Maadi walk](docs/maadi-pupil-review.md)** Local continuation of 2c0fa39. Keep the three regenerated packets with the rig, map, station and guide changes. Existing bfc7a18 players predate this work.

## 18 Dec · Street elevations and adventure entry

Branch `feature/maadi-restoration` from verified 79051b49b79d6a7d8e2c7d21f9a366a7a13f1326. Resolve this checkpoint with `git log -1 --format=%H -- GrowingStreetUnity/ArtSource/maadi_blocks.py`. See [elevations](docs/visual.md). Play and the current map pin now share ContinueProject after the meal. Free garden remains separate and clears the active station route. Cold start still restores C03 after the meal, subsequent progress is session-only. No platform build, WebGL #1 predates these changes.

## 18 Dec · G2 WebGL #1 verified against GitHub

[Default WebGL #1](https://cloud.unity.com/organizations/11270749415960/projects/a7a24604-b071-4495-9f8f-9c97fefca9b1/cloud-build/buildtargets/default-webgl/builds/1) is an authenticated Unity dashboard record. Overview showed Success, cache rebuild, 25.08 MB, finished Dec 18 2026 at 10:16 AM, Unity 6000.7.0f1, branch feature/maadi-restoration and bfc7a1820965213590e4ac3477e4792a77d14f35. No build profile shown. This Cloud editor differs from pinned 6000.0.58f2. No setting changed, no run started, no sharing enabled.

| Check | Evidence | Outcome |
|---|---|---|
| Startup | Full Log 538 GrowingStreetUnity/Assets, 10742 Courtyard opened, then loaded | Correct project folder and expected scene at build time. Runtime not observed. |
| Art and text | Packed list 14568 onward includes StoryAR, District, Navigation, Tools, Faces, Textiles, Stone, Plaster, Cedar, Loam, Walker, Hamza, Omar, Grandma and Grandpa. Boulevard at 14604 and Family.shader at 14694. | Present. Screen use, quality and cast uniqueness still unverified. |
| Version display | UnityCloudBuildManifest.json.txt at 14727. Profile previously used only Application.version. | Now loads the optional Cloud stamp at first profile view. Never display raw manifest. Check on the next authorized player. |
| Browser | Existing Play button gave “Your browser does not support WebGL.” | No gameplay screenshot or device result. Do not attribute the owner's visual complaint to this browser. |

This supersedes the earlier unknown source note. Build #1 includes the earlier profile and station work but predates 45e1a6b, a5295d7 and 5d22c7549e102f663b2e3b8d6de8fdc0c8b633f0. The new profile patch follows those commits. Use git log -1 --format=%H -- GrowingStreetUnity/Assets/Scripts/MaadiLobby.cs. Preserve the existing build and saves. No approval for a Cloud rerun.

## 18 Dec · Exchange after a5295d77b78dcc4a7936d6f4225678404b66f22b

On feature/maadi-restoration the gift previously ignored guest arrival. Watch the single existing Walker at the selected side. Phase 6 checks proximity and facing, invalidates stale callbacks, and offers an explicit table deposit after eight active seconds without arrival. The delay is a tuning choice. No timeout awards a packet. Preserve the east approach and both layouts. New Arabic labels generated together with their atlas. See git log -1 --format=%H -- GrowingStreetUnity/Assets/Scripts/LessonSequence.cs.

## 18 Dec · Garden after 45e1a6b8aff0e26b84a8aff81a975dbd0981135c

On feature/maadi-restoration, C01 now opens woven pockets with the V2 grabber. The final deposit clears the dry rim. Digging lifts the weeds at the fig and overnight watering leads to new border leaves. The demonstration samples the same roots and returns to the checkpoint. Weeding is part of Dig. The V2 fig remains first and bean seeds follow at C02. No new task IDs or rewards. See git log -1 --format=%H -- GrowingStreetUnity/Assets/Scripts/Orchard.cs.

## 18 Dec · Web provenance on feature/maadi-restoration

Verified GitHub parent bfc7a1820965213590e4ac3477e4792a77d14f35 and matching tree. Local e8ddf2c workshop experiments predate twenty upstream commits. Leave those files isolated. Resolve this checkpoint with git log -1 --format=%H -- GrowingStreetUnity/ArtSource/Checks/WebReceipt.py.

| Expected | Source and integration | Observed web behavior and repair |
|---|---|---|
| Identifiable Web player | StreetEditor previously used an arbitrary folder and generic bundleVersion. Android receipt did not apply. | Owner reports old content. No Web URL, ZIP, Actions artifact or release identified. Cause unverified. Added clean revision export, asset evidence, ZIP and hosted comparison. |
| Profile before lobby | Courtyard only, GardenGame.Launch → LoadAdventure → LoadProfile. Valid returning pair bypasses the picker. | Web not observed. Check globe version, fresh profile, returning saves separately. |
| Current world and story | EnsureGarden, FamilyRig, Boulevard, StoryJourney, LessonSequence. Neighbour shares the Walker pack. Existing grabber and fig precede bean planting. | Source active, web unverified. Check actual sequence against V2. A meal save resumes C03, later activities remain session-only. |
| Nile and map | Existing PlasticPreview, StreetOutcomes, DistrictMap and GardenOverview | No published film or map capture verified. Check both routes, hidden HUD, replay and marker alignment in Unity. |

See [build procedure](BUILD_GUIDE.md#web-provenance). No deployment, build, runtime claim or final art approval.

## 18 December 2026 · Last verified source after the C12 pass

Resume on `feature/maadi-restoration` in GrowingStreetUnity, pinned 6000.0.58f2 URP. GitHub must contain `8e0d5a36c2ee18304e59fd0ffcb4d9dec99ef6bd`. This ledger follows it in a documentation commit. Read the live branch head, then check for newer commits. Older next steps below are historical. Do not replay detached attempts or restore the old scratch checkout over the branch.

| Confirmed source | Result in the project |
|---|---|
| `0ee1e17d0ad300d617b3473ebdcaf0bd854a17f0` | C06 checkpoint and Blender [tray inspection](docs/validation/packing-trays.jpg). See prior sections for profile, rigs, twelve markers, house, bench and C05–06. |
| `e8ed1d8a3f6dc8e053ed297a2c555f5bcd8f3886` | C07 invitation moves between shade and window. Correct the location before switching off light. |
| `bd4e8022a4a9c428186d822c74f0eacc14342185` | C08 existing Grandpa follows a crossing plan with a rail marker, traffic hold and a return route. |
| `7ca6d6d84e264e54dd08ae79c7ae6da7818fe41e` | C09 rack, reversible smoke comparison, booked paper or handoff receipt. |
| `c5aaf4f9d1c497b4f9398009696e0f54da897336` | C10 shaded bench and meeting marker distinguish rest and deferral. |
| `1dc8564917aeee3d4364b144b706c3932559c190` | C11 live egret and reeds from two safe viewpoints. Picture fallback remains available. |
| `79edcc68782ede92fc030d6c2c6cf2d598067d53` | C12 courtyard stand, existing visitor, one transfer, later sprout, return. |
| `49a65274e9f24b41c349431580dc217096fa9124` | Explicit street visitor reference, inspection assertion and cleanup of the new station meshes. |
| `500873a0830ce2bceb816f5bda58ec8c10036e8f` | C03 served plates, late guest saucer, covered food and separate peel and leaves. |
| `8e0d5a36c2ee18304e59fd0ffcb4d9dec99ef6bd` | C02 plot and day isolation, real stage readings and grade regression checks. |

**Boundary** Keep v1 and the two mission summaries. Profiles survive through existing preferences. The post-meal activities remain in memory. After a cold launch a saved meal reopens C03, even after C12. Do not extend the save format or write a second progress record until approved. No changes to asset identities, scenes, engine version, reward rules or camera controller. No generated videos. No build, deployment or cloud work. No stable phone result verified for these commits.

**Evidence** See [test report](TEST_REPORT.md) and [station-by-station taps](docs/stations.md). Incoming references are partial. Studio inspections only cover selected assets. The later activities still use action cards alongside world models. No visual acceptance. Three child packs stay outside the live asset set. Keep existing roles distinct. No duplicate Teta reproduced in play here. The new assertion is a pending Editor check.

**Next work** Check visitor arrival before the C12 gift and Grandpa waiting at C08 under real movement and obstruction, with a non-blocking fallback. Exercise repeated lobby returns, map transitions and loading for duplicate actors. Test the C03 outcome from the normal hall view in both languages. Without Editor, exercise blocked C12 visitor paths and delayed arrivals, then align delivery motion with the recipient. Preserve one transfer and a way out even if the path cannot clear. Check grade pacing, remaining grip penetrations, lighting and visual references before acceptance.

## 18 December · House activities through C06

Use `feature/maadi-restoration`. Verify the branch contains `4455e4a3bc1a173904757e21b072f72a59567698` before resuming. The earlier detached attempt f74546c was superseded by this verified code commit after the handover note e5d7083. Do not cherry-pick both. Resolve the documentation tip separately. Only fast-forward after comparing ancestry.

- `50166ade12d6cba41f2a3d2f0986a3495f802f79` records the earlier five checkpoints below.
- `a79a4505850062f82f3db9e2cc4794988bf49512` links the hall pendant, rocker, sink drop, ripple and service tag to C05. Only the light goes out. Both action orders and adult delegation leave an open report. Keep the new dry-side approach.
- `4455e4a3bc1a173904757e21b072f72a59567698` links C06 choices to an insert or a borrowed case with individually removable objects. New approach beside the door. [Blender model inspection](docs/validation/packing-trays.jpg). The camera, movement and empty-hand speed stay unchanged.

Run from GrowingStreetUnity. Use `python3 ArtSource/Checks/Space.py --routes /tmp/routes.json` then `dotnet run --project ArtSource/Checks/StrideTest.csproj -- Assets/Resources/Maadi /tmp/routes.json`. Run StationUI.py, PhoneUI.py and BenchReview.py. C06 passed 6,408 trips, 371,448 links, 20 quay traces, both carrier meshes, RTL order, stale taps, duplicate removal, 24 simulated UI paths and five map sizes. A temporary Roslyn probe parsed 55 scripts under three symbol sets. Unity was unavailable. Check report visibility, real audio, route reach, camera and mobile tap targets in Unity. No build or cloud job. No acceptance implied.

Next inspect C07 Sign, DrawSign and DayCycle. A daytime shaded sign with an unnecessary lamp currently says “Enough light” even if turning off the lamp would obscure the arrow. Distinguish relocation from switching off, show Omar’s reading outcome and test both sampled times without touching sunlight. See [station checks](docs/stations.md) and open issues below. Protected post-meal persistence remains deferred.

## 18 December 2026 · Cross-account recovery

Branch `feature/maadi-restoration`, project `GrowingStreetUnity`, Unity 6000.0.58f2 URP. Resolve the latest SHA from GitHub before editing. Most recent source at this checkpoint is the last row. No build, export or cloud automation authorized. Historical Android labels do not establish the installed build or a stable binary. No Unity executable here.

The development parent `e8ddf2ca36b9e7b616be68c786f1c719cb0316c3` already contained C12, profile setup, character packs and world work. Main, both WIP heads and the six Android snapshots checked were ancestors. No unpublished work was visible in the accessible copy. Private changes on an old machine remain unknown.

| Pushed commit | Reuse on resume |
|---|---|
| `926ab284326cfd9b6290c9f1a0e95a8ac5bd7001` | Recover either missing preference while keeping the other. Isolate inspection defaults. |
| `d9da33e2ed21f303274854300ddc335d3e482158` | Hamza, Omar, Teta and street neighbour source plus four packed meshes. [Blender portraits](docs/validation/character-faces.jpg) |
| `11741219d674783c3cae7268e45caa5fc423eb95` | C04 west repair aisle, checked case, spare and in-world load. [Offline Blender view](docs/validation/repair-bench.jpg) |
| `26a401d9884bdd53de3d30cef524f5c94256e7ce` | District and angled map agree on twelve numbered sites. C03 follows the lunch gate. |
| `328b5ee6889c719aba68083f838c589e5b6e0bf6` | Backed frames and rails, rotated pantry, low crockery, desk clearance and continuous door track. |

Use [V2 station ledger](docs/stations.md) and [visual checks](docs/visual.md). Reviewed V2 and supplementary V1, character and environment sheets, house, HUD, planting and clinic references. This is partial integration. Keep the rejected baseline and pending reference batches open. Lobby re-entry, repeated initialization, actor restoration, grade-specific outcomes, character contact, camera, RTL, lighting, map taps, full routes and performance still need runtime checks. No change to movement, save schema, scene files, GUIDs, meta files or pinned packages.

The session currently resumes from the saved meal at C03 after process loss. Approval for additional persistence is pending. Keep working on independent changes. Next verify C05 physical cues, then C06 carrier and contents in the world. Retain the earlier completion and What If guards.

**18 Dec · Corrections** Verified parent 6b397ef. Inspect the new profile before entering the five-page lobby. Retain isolated inspection saves. [Checklist](docs/visual.md#rejected-visual-baseline-and-correction-checklist)

**18 December 2026 · Environment** — Resume on feature/maadi-restoration after 0214f34. Reuse the current home, open sorting targets and packed stall. Preserve the character decisions below. [Environment checkpoint](docs/visual.md#environment-references)

**18 December 2026 · Characters** — Continue from the latest verified branch tip. Rebuild both neighbours together. Do not assign the three unconfirmed heights. [Character checkpoint](docs/visual.md#character-sheets)

**18 December 2026** — Resume at the verified branch tip. Run CourtyardLight steps 1–4, then check the district, station handoffs and paired labels. Keep the Android snapshots separate. [Visual checkpoint](docs/visual.md)

**18 December · Current** — [Visual implementation and pending capture](docs/visual.md). Keep the station ledger for C01–C12.
**17 December · V2** — C11 parent a3d28fe. Resolve the C12 SHA from the addition of StationUI.py using the recovery command. [Recovery, evidence and phone checks](docs/stations.md#c12--exchange-the-labelled-envelope-and-visit-again). Earlier plans below are historical.

**Current · 17 December 2026** — Follow the [ordered work, verification and phone checks](docs/phone-review.md) and [local diagnostics build guide](BUILD_GUIDE.md). Earlier plans below are historical. No Unity Cloud or phone acceptance assumed.

## 17 December 2026 · What If recovery

Start on feature/maadi-restoration. Base 1b14a0e, recovery source d4889dd64. User has no desktop. P0 item 1 is blocked on an available Unity host. P0 item 2 has offline coverage only. Read NEXT_STEPS.md for phone checks, TEST_REPORT.md for coverage, BUILD_GUIDE.md for the local operator and DECISIONS.md for approved defaults. Do not change saves, GUIDs, metadata or scene structure without explicit prior approval. Historical preview instructions below are inactive.

## Archived plastic preview • base 2a647521d

New owner directive: first prepare only the Nile plastic film, using the existing game and Timeline/Cinemachine/Recorder. No approved MP4 or Unity frames exist. Follow [plastic-film-preview.md](docs/plastic-film-preview.md) for exact next steps. Existing What If runtime is preserved.

Resume from the tip of feature/maadi-restoration. Verified implementation commits are 02089e962 (trolley), 39d373dc9 (fig) and 9da6896f8 (Nile). See TEST_REPORT.md for the isolated HLSL checks and NEXT_STEPS.md for outstanding Unity acceptance.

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

Move the planting camera across the trowel, leave a wider margin on narrow displays and track the descending root ball. Reduce clods that hid the blade. Only label the final result with Start Task. Check PlantingDemo steps 1–7, Pause, Review, Start Task, first and third person FigPractice. Compare grip, water stream and root visibility at 4:3 and 20:9.

## V3 • WORLD-01

Reshape both feluccas in the existing west mesh with submerged tapered hulls, painted gunwales, bench seats and split lateen sails. Separate opposite headings, fill two vacant field boundaries, shorten water strips and add a low amplitude directional ripple to the existing distance shader. Walk both curbs, stop for traffic and reach the Nile marker. Inspect dusk and noon from NearCurb, FarCurb, NileWalk and RiverRecovery. Check URP compilation, water shimmer, culling, hull immersion and frame timing on device.

## V3 • FILM-01 • FILM-02 • STATE-01

Stage the isolated clinic with the existing visitor and care worker skins, a seated floor-constrained pose, supportive shoulder gesture and a furnished treatment room. Link rain to the blocked drain, animate the retreating shoal, float bottles at the waterline and dissipate smoke. In-engine playback stays offline. No encoded-video dependency. Use AirFilm, BottleFilm, DrainFilm and ClinicFilm with -streetStep 1, 2 and 3. Check gestures, tones and controls, then ReviewPaper, ReviewPlastic, ReviewDrain, ReviewTank, ReviewResume and RetryToPlant in a development player. Next WORLD-01.

## V3 • PUMP-01

Keep tank, motor, gauge, controls, wheels and reel on the same trolley from storage through collection. Roll wheel hubs with travel and turn, unwind the inlet down to the actual pool, animate reflections and use the family supervisor in the lesson. Restore his pose and location on exit. Run PumpDemo, PumpTransit, PumpRun, RiverRecovery, RetryToPlant and the service pickup on device. Verify continuous ground, switch and palm contact, pauses and the return route. Next FILM-01.

## V3 • GARDEN-01 • PLANT-01

Read the fig anchor on demand from the live plot. Reuse the same soil boundary, root clump, trowel, lifted earth and covering motion for demonstration and practice. Show the tool before digging. Check PlantingDemo steps 1–7, FigPractice and replay after a saved dig, cover or watering on device. Next PUMP-01.

## V3 • HOME-01 • HOME-02 • NAV-01

Widened the home from 7.53 to 8.48 m, opened both bedroom aisles, remounted the art, moved foliage, kept the market flags and adjusted collision-aware camera recovery. Closed gate bypasses and checked straight route segments against actual footprints. Walk both balconies, wardrobes, stairs, arch and west gate in both views. Check compression, hands, soles and canopy sway. Next connect the fig lesson and trolley.

## V3 • MAP-01 • MAP-02 • NAV-01

Live village overview in lobby and gameplay with drag, pinch, recenter, stage directory and GPS. Local radar and solid room-side door arrow. Removed the misleading screen-space chevron. Check MapReturn, MapResume and DoorMarker on device, pinch and drag with both hands, then rotate on each landing. Next enlarge home and inspect occlusion.

## V3 • STATE-01 • GARDEN-01 • UX-01

Isolated later crops, their colliders and foot constraints. Added film pause, loss-tolerant comparisons, branch traces and lesson icons. Run OpenLawn, ReviewPaper, ReviewPlastic, ReviewDrain, ReviewTank, ReviewTouch and ReviewResume on device. Confirm pause, replay, two releases and the next saved task. Freeze cause unconfirmed. Next implement MAP and NAV.

## 16 December 2026 • corrective V2

Fetch [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration) before editing. The last tested game commit is [9f6ca93](https://github.com/mqindil/G1/commit/9f6ca9303e604dff4569ecccc4eac511be8250b1). Compare `git rev-parse HEAD:GrowingStreetUnity` with `1c0099213edfa38337764dd60f03b80a1fe02221`. Documentation may advance independently. Preserve newer changes and inspect any delta. The owner controls builds.

Eight verified pushes since `ba6729d` cover the [13 acceptance items](ROADMAP.md). All remain open in the player. Each [change](CHANGELOG.md) links to the exact diff. See the [test table](TEST_REPORT.md) and [open risks](KNOWN_ISSUES.md). The latest approved composite is visual direction. The seven APK views are baseline evidence with unknown commit.

- The comparison now owns input through replay, interruption and repeated texture loss. A saved choice restores the carried object. The route crosses through an actual gate and two pavements to the riverfront. Dump stays local to the quay.
- Bedroom and landing geometry, curb and planter approaches, hand socket, teaching tools, live lobby and radar changed together. The existing courtyard scene, art assets, 179 GUIDs, save schema and curriculum remain. No dependency, generated asset or level-order changes.
- GitHub write and fetched tree checks, Git, Python, .NET 8, Blender and SVG inspection worked. No Unity Editor, Android player or Unity 6 render was available. No cloud action. Android #12 belongs to an older revision in the historical record.

**Next action** • Open `GrowingStreetUnity` with Unity 6000.0.58f2. Run Growing Street → Inspect Courtyard → ReviewTouch, then ReviewResume and RiverRecovery in fresh Play sessions. Compare a normal, untimed device run with the original failure before closing any item. See [probe details](BUILD_GUIDE.md).

## Earlier corrective update • 15 December 2026

Fetch [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration) first. The tested game revision for this earlier pass was [93f5ffb](https://github.com/mqindil/G1/commit/93f5ffb3aecf8adadcc7c3ee4c1e89b1dfc69622). The GrowingStreetUnity tree is `14193ffa75741b5aba663a6ac59e648e73d2b52c`. Use `git rev-parse FETCH_HEAD FETCH_HEAD:GrowingStreetUnity` to distinguish documentation changes from changes to the tested game. The final two parts of [MASTER_PROMPT](MASTER_PROMPT.md) and the execution override apply.

| Commit | Change |
| --- | --- |
| [894e34e](https://github.com/mqindil/G1/commit/894e34e9ad47038efc5963785f96540488b34b20) | Unblock What If input, guard repeated taps and recover failed playback |
| [6cbd4da](https://github.com/mqindil/G1/commit/6cbd4da981e0dd4e6a18f2d66261557915c2c021) | Share map and route coordinates, clear lobby sight lines and move callouts off faces |
| [166cc01](https://github.com/mqindil/G1/commit/166cc010c42d55cfdda2d70308aadef75ac4dff4) | Widen the home, clear vegetation and fit feet and the fig to supporting surfaces |
| [637440f](https://github.com/mqindil/G1/commit/637440fda577db79ff713917250986d2f334519e) | Connect the crossing, street and river lookout, then retrieve and dock the tank |
| [c5ca179](https://github.com/mqindil/G1/commit/c5ca179c0336b0c12276bcbffc622e950131e2d7) | Fit first-person and world grips to Hamza’s packed hand |
| [fb8c2fa](https://github.com/mqindil/G1/commit/fb8c2fa477a0e5a9a34087ecfe5c28940516d8a8) | Stage the animated counterfactuals and numbered recaps |
| [93f5ffb](https://github.com/mqindil/G1/commit/93f5ffb3aecf8adadcc7c3ee4c1e89b1dfc69622) | Complete the route home, align planting contact and add end-to-end inspection cases |

A clean checkout passed recovery, the three external C# configurations, scenario logic and spatial checks including 1,300 outdoor routes. [Results and limits](TEST_REPORT.md) include isolated Blender inspections. No Unity 6 Editor, player, device test or new package here. The owner controls builds. No Unity Cloud submission, upload or live build status check.

**Start here** in Unity 6000.0.58f2. Open Growing Street → Inspect Courtyard → ReviewTouch. Check for a single Continue after replay, six deposits, a sealed tank, zero premature points and a playable planting preview. Then run RetryToPlant and FigPractice. See [the remaining checks](NEXT_STEPS.md) and [inspection entries](BUILD_GUIDE.md). Keep section 19 open until visual and device checks are recorded.

---

**Earlier checkpoints follow. Use the section above for current revisions and next actions.**

## Two-part update • 15 December 2026

Fetch [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration) before editing. Last verified game source [b10e331](https://github.com/mqindil/G1/commit/b10e33188493f287e1908e9322cd22707b2b99b7), project tree `1808c9c400ca4bb96aff9104302dabd2abd4f41e`. The handover commit changes documentation only. Resolve newer code with `git log -1 --format=%H -- GrowingStreetUnity`. Compare against 397d779 in a separate checkout when investigating regressions.

| Commit | Source checkpoint |
| --- | --- |
| [14fb7be](https://github.com/mqindil/G1/commit/14fb7be5ecf5933549033cf6f8b93580f02f70b1) | Stair support, descent, camera grip and live probes |
| [68e0606](https://github.com/mqindil/G1/commit/68e06069669991b1b9c28aca98bf1fbe6e706fc5) | Family meshes, posture and idle gaze |
| [2460ef4](https://github.com/mqindil/G1/commit/2460ef42d5c62d606e8840ea56da24622e138e56) | Home, balcony access, lawn, single restoration area and river |
| [d92545a](https://github.com/mqindil/G1/commit/d92545a558c6e1bb1f31ee7bbd863a20c7bc1ca9) | Route, precise marker, HUD and first walk |
| [503ddc9](https://github.com/mqindil/G1/commit/503ddc931be11a6aed4bc53ab6b2ab25fbee6a18) | Individual object lessons and matching trays |
| [5faedb3](https://github.com/mqindil/G1/commit/5faedb3be1dd1dc5a52fc6ed187ea875c206664a) | Five decisions, adult escort, What If and retry |
| [a51f1be](https://github.com/mqindil/G1/commit/a51f1be138fc3a696793038455aa7b19e0208c39) | Air and water cutaways, isolated Play Mode checks |
| [e1a75c9](https://github.com/mqindil/G1/commit/e1a75c99e97dcc8b0618ab10f01f08e5bb6592ba) | Viewing persistence, adult contact, grip and clearance tests |
| [b10e331](https://github.com/mqindil/G1/commit/b10e33188493f287e1908e9322cd22707b2b99b7) | First movement sampling, backpack resume, restored comparison camera and two runtime probes |

GitHub writes and fetches worked. A clean local clone of the fetched commit passed [the external suite](TEST_REPORT.md) using Git, Python and .NET 8. Blender was used for mesh and room inspection. There was no Unity Editor, Play Mode, shader compile or Android device run. No cloud build was triggered. The owner handles packaging.

**Resume here** Open GrowingStreetUnity in Unity 6000.0.58f2, wait for URP import, check Console and run Growing Street → Inspect Courtyard → StairRun. Compare the CSV with the animation. Run PatioRun and FirstWalk, then follow [the new checks](BUILD_GUIDE.md) and [remaining risks](KNOWN_ISSUES.md). Use direct Play on a separate test profile to verify progression across application restarts. No child or account data is needed.

## Previous adventure baseline • 15 December 2026

Fetch feature/maadi-restoration. The preceding tested project was [6ef4385](https://github.com/mqindil/G1/commit/6ef4385aeb7856ba6fa1dc64fb91e58853a70fe1), with GrowingStreetUnity tree `8f4e7731ee59402a2a0f761e6f647e887366ce18`. This documentation checkpoint leaves that tree intact. Resolve the latest source after fetching with `git log -1 --format=%H -- GrowingStreetUnity`.

| Source | Change |
| --- | --- |
| a7c190b | Five live previews, repeat tap, district, inventory and local ready screen |
| 970b286 | Object demonstrations, pause, replay, animated results and real bean practice |
| 81fa20a | Hamza on the original skeleton, step contacts and two-hand watering support |
| 16543d4 | Shared villa, kitchen, dining, garden frontage and camera projection checks |
| 6ef4385 | Lunch demonstration, equipment change, radar and focus handling |

A fresh local clone of the fetched commit passed [external checks](TEST_REPORT.md). GitHub writes, Git, Python, .NET and Blender worked. Unity Editor and batch playback were unavailable. No upload or build was requested from Unity. The owner will handle that step. Android 12 remains a historical comparison only.

**Next action** — Open GrowingStreetUnity in Unity 6000.0.58f2 and run Growing Street → Inspect Courtyard → LobbyPlay. Start with the five previews and their full screens, then follow [the inspection matrix](BUILD_GUIDE.md). Check tool poses, the stairs and all seven lessons in motion. Run Android touch, frame pacing and upgrade tests before acceptance.

## Repository and account access

The development branch is [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration). Open it explicitly. The default branch still describes Android 10. This project is a Unity game. No separate web game or external chat is required.

1. Read [project state](PROJECT_STATE.md), [agent instructions](AGENTS.md) and [next steps](NEXT_STEPS.md). Inspect the last commits, including any made after this file. Read [the complete brief](MASTER_PROMPT.md) before changing scope.
2. Use the branch checkout in [build guide](BUILD_GUIDE.md). Run the recovery checks and verify the checked-out tree against the remote before editing. Never reset another developer's work. A read-only clone works across accounts. Pushing needs an authorized GitHub writer. Unity Dashboard access is an independent organization grant. Use your own session, no handoff of credentials.
3. Open [Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) before any new request. It succeeded from f46a9ad and predates the adventure update. Use it only as the comparison build. Check history, source and included minutes before any authorized request. Do not repeat a queued or running build. Earlier Android 11 was built from ccf75b0 and predates the new story. Return to it with a fresh checkout of snapshot/android-11-ccf75b0, preserving the development branch.
4. Follow [issues](KNOWN_ISSUES.md), [tests](TEST_REPORT.md), [roadmap](ROADMAP.md), [design](GAME_DESIGN.md), [architecture](ARCHITECTURE.md), [decisions](DECISIONS.md) and [changes](CHANGELOG.md). Prefer closing the first reproducible blocker. Record source SHA and verification type for any claim.
5. For each milestone, change the relevant systems and records together. Run tests, push a fast-forward, fetch, compare trees and inspect the remote files. Only then report a saved milestone. No paid usage or automatic merge. Keep user reports in concise Egyptian Arabic.

## Adventure update • 14 December 2026

The 14 December gameplay revision was [68b1041](https://github.com/mqindil/G1/commit/68b1041be9ea1e8d9b4abbbfa46cd86b5ec870a7), tree `223a5c59e6ed782c162d116888e1e7531230c5f5`. This handover commit changes records only. Use `git log -1 --format=%H -- GrowingStreetUnity` to resolve the latest project change after fetching.

| Revision | Scope |
| --- | --- |
| 6e7e16d | Live five-card lobby, rotate, preview and confirm |
| 608fa0b | Upstairs bedroom, 17 stairs, hall, route and world marker |
| 1ac7888 | Hamza mesh on original rig, planted idle, wrist correction and home finishes |
| 24f753e | Four replayable lessons with 17 in-engine steps |
| 6b0c46f | Development inspection entries, isolated preferences, indoor radar and gesture checks |
| 68b1041 | Bare-soil strip, wild grass, mounted nursery tool and clearance checks |

The original inspection set had 19 entries. Start with five previews, return state, feet and safe areas. Continue through the bedroom, stairs, changing destinations, lessons and carried-item recovery. Test touch and persistent saves on a separate Android profile. The latest game code has no Unity or device acceptance. Android 12 predates these changes.

The clean source checkout passed [external checks](TEST_REPORT.md). Existing asset GUIDs, project settings, scene, dependencies and v1 keys were preserved. Reference images were unavailable, so the written direction drove this pass. Compare in motion against the approved images when available. Keep the ten-stop layout provisional.

## Where to start debugging

- No lobby or launch failure → scene name Courtyard, GardenGame.Launch, resources, Editor/StreetRenderSetup.
- Stuck task → StoryJourney.Goal, AtGoal, StoryUpdate, StoryAction, StoryGarden.GardenStory then Restoration.Advance. Compare controls and post-animation checkpoint. Preserve current v1 saves.
- Wrong pin → PatioRoute, StoryHud, actual collider bounds. Compare the 25 cm survey in ArtSource/Checks/Space.py.
- Missing text → source dictionary in ArtSource/story_labels.py, StoryArabic.cs, StoryAR.png, StreetInterface.StoryLabel. Regenerate both outputs together.
- Wrong stage → AdventureScreens.StreetProgress, MarketTrip.ContinueStory, DistrictMap.MapAction, MaadiLobby and the legacy stage key. Test with a clean profile and a profile with harvest history. Never clear the user's data.

Before opening Unity, run python3 GrowingStreetUnity/ArtSource/Checks/Recovery.py in a Git checkout. This checks tracked files including legacy metadata, without importing the game.

Regression cases added after 345bf11. Keep one parcel in hand and change tools. Reopen a previously recovered save twice. Verify the route pin from inside the room and the week watering grip. Use ArtSource/RuntimeCheck for repeatable external script checks.

LaterVisit in StoryJourney and ShowResults in RecoveryYard link later harvest and lunch progress to visible results. Do not infer either flag from older completedStages values. Check a legacy profile visiting the lunch stall first.

The historical build 12 source is [f46a9ad](https://github.com/mqindil/G1/commit/f46a9adf6a1af242f84d1604f590de4299e951df). For a precise comparison use git diff f46a9ad HEAD -- GrowingStreetUnity. Check for documentation-only commits after this test.

## Cross-account recovery checkpoint, 14 December 2026

The pre-update recovery revision was `da6ea7312d29dc5dcff86d68a16428a4dd00ee84`. This checkpoint records documentation only. The [verification ledger](TEST_REPORT.md) has the exact results, source coverage and pending player checks.

Git and Git LFS, Bash, Python, .NET SDK 8.0.408, Blender 4.3.2 and Chromium were available for this recovery. Image and texture generation was available and unused. GitHub confirmed push permission. No Unity Editor or batch mode, Android test device or WebGL export was available. The project still specifies Unity 6000.0.58f2 and URP 17.0.4. The only committed scene is Courtyard, with runtime-generated geometry and assets already in Git. No prefab pack or external asset download is required by the source.

[Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) succeeded from `f46a9adf6a1af242f84d1604f590de4299e951df`. The next action is to verify the artifact signing and run the phone acceptance sequence in NEXT_STEPS.md. Keep the Android #11 rollback available.
