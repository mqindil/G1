# Sunlit Maadi · 18 December 2026

### Street elevations and menus · partial

- House and street references — [Blender review of two neighbouring fronts](validation/maadi-facades.jpg). Shutter blades, casements, timber and masonry balconies, brackets and overhead shade replace repeated flat panels. Family porch arches and a woven hanging use the existing piers and bedroom partition. Reproduce from GrowingStreetUnity via `blender -b --python-exit-code 1 -P ArtSource/Checks/FacadeReview.py`. This isolates packed sections on stand-in shells. The home, foliage, actual gameplay view and evening lighting still need captures. Surface wear, window depth and street variation remain below reference.
- Lobby and events — selected language drives tab order, arrows and swipe direction. Completed stops use mint, current gold, remaining muted. Both early recaps belong to C01. Continue targets the current walk after the meal. Check the secondary Free garden action and globe on narrow phones. Gameplay and visual signoff remain open.

See [handover](../HANDOVER.md) for the latest source on feature/maadi-restoration. The station pass uses existing house, pavement and river locations. The sign, rack, bench, bird, exchange table and servings have source or geometric checks only. Blender reviews cover the [cast](validation/character-faces.jpg), [repair bench](validation/repair-bench.jpg) and [packing trays](validation/packing-trays.jpg). These are studio inspections. Unity 6 visual review is open.

Historical baseline at C12 4813ad0. Resolve each full SHA with `git log --format="%H %s" -- docs/visual.md`. See [station acceptance](stations.md) for session limitations. Use the courtyard for daytime materials and the dark view for matching lights. The map illustration has conflicting numbers. The appendix and playable anchors govern. No change to v1 or What If. No Unity or APK capture here. Each block uses the reference Android development compile against 2021.3.33 modules and PhoneUI, without Unity 6 import, shader compilation, measurements or visual signoff.

## A · Lighting

Four points on the existing day clock, cooler fill at night, sunset lamp fade, softer sunlight and a local reflected-light approximation under both gate lamps using the existing paving pass. No additional lights or shadow maps. Reference build, Space, PhoneUI and C01–12 model checks passed. Growing Street → Inspect Courtyard → CourtyardLight steps 1–4 capture morning, afternoon, sunset and night from the same position. On phone walk to the garden gate, then finish fig watering and follow Sleep. Inspect windows, doorway, walking shadows and the morning return.

## B · Warm limestone, market joinery and foliage

Parent `89fb8f8375c502f3a68dbc6060c1f526b3872e47`. Blender rebuilt the existing packet, adding 1,800 compressed bytes. Matching gold and ivory canvas and scallops, crate returns, warm stone, rough loam and plaster, reduced metal and glass gloss, shaded palm colours. Space, 6,408 trips, 129,600 shoe placements and tool clearance passed. No collider changes. Walk through the arch to the market, rotate both ways, check canopy seams, shadow contact and crate edges.

## C · Refine Hamza and shared portrait shading

Parent `4471faec7bf92dfa02221a2dc6e14d8e6c156d5c`. Updated the face, hair, hoodie, hands and shoulder seams without changing the rig. [Blender inspection](validation/hamza-blender.jpg) uses the exported mesh with approximate materials, not Unity. Reference C# compile, PhoneUI, Space and StrideTest passed. Rechecked shoe clearance and tool poses after seam corrections. On phone choose Hamza, walk, turn, stop and water the fig. Inspect cheek and eyelid shading, backpack straps, planted soles and grip. Repeat with Omar. NPC improvements here are shared portrait and shader changes only.

## D · Clear the third-person sight line and strengthen the route

Parent `ffbc66d7eef81ab557ced281e6dd5e41128b08b5`. Forward shader screen-door fade for canopy and Family surfaces on the boom, with the near-player region reserved. No control, camera transform or shadow pass changes. Reference compile, PhoneUI, Space, StrideTest passed including 6,408 route trips. On phone enable the route, orbit near foliage and a bystander then switch camera and open Map. Check gold line, dark rim, stable character and no fade in other views. Shader compilation, occlusion and GPU cost need Unity.

## E · Connect twelve bilingual station titles to the surveyed district

Parent `a73052ae6b1d2d464489e12c6781a75c625efd41`. Open Map → All 12 stops. Tap 1–12, zoom and pan. Gold selects, checks indicate completion, locks prevent skipping. Tap Continue on the current post-meal stop, walk there, complete the activity and check Progress. The directory uses the live overhead world with leader lines to station approaches and cached PatioRoute legs. The local detail page retains the first three entries for the original modes. C03 identifies the kitchen checkpoint after market play. C12 remains beside the restored corner per V2 and the existing handoff, conflicting with the visual appendix's far end. Progress beyond the saved meal is session-only, cold restart returns to C03. No new unlocks or awards. Reference build, 421 atlas cells, twelve default map targets, 24 simulated card paths, Space and StrideTest passed. Runtime map survey, interaction, overlapping paths and framing still require Unity.

## F · Pair shaped Arabic with English across the mobile interface

Parent `e871bc79d90f7f8ca33453ca93bc178a568a8ac0`. Language selection prioritizes the preferred reading order. Paired labels use measured Latin and pre-shaped Arabic runs, side by side with stacked fallback. The market uses its own atlas with tighter bounds. Teal lobby panels, ivory labels, gold actions, mint counters, larger hit areas and a mirrored icon gutter preserve the existing control IDs. The nominal Arabic target is 1.06 times Latin with a 3.4% screen-height minimum. Bounds still constrain very small boxes. Watch development logs for missing labels and small Arabic text. Verify every compact card, graphic and counter before certifying the minimum.

Reference compilation passed with zero errors and warnings for Android, development Android and WebGL. PhoneUI verified 460 atlas cells, 268 required labels, 12 station titles and targets and 32 market bounds. Simulated checks passed 24 card paths, 41 cold loads, five malformed primaries, four write failures, 10 predictions, 55 comparisons and 15 voluntary replay runs. Space and StrideTest passed including 129,600 shoe placements and 6,408 trips.

On phone tap the globe → Arabic, then Play, Map → Open map → All 12 stops, Progress → Open journal, and the globe → English. Both scripts should remain present, Arabic connected, digits LTR and labels clear of icons. Use a completed meal to check Continue on the active kitchen marker and the [C12 rapid double-tap test](stations.md#device-acceptance-still-open). No new APK, Unity screenshots or device results. Preserve the numbered snapshots. Use the validated tip SHA from the command at the top when exporting. Next run CourtyardLight 1–4 and the device matrix on 6000.0.58f2 before judging reference parity.

## Character sheets

Parent `f516ed138078109507db65d92ac1f2e23eeb2b8c`. Get this batch's full SHA with `git log -1 --diff-filter=A --format=%H -- GrowingStreetUnity/ArtSource/Checks/SheetFit.py` from the repository root. Branch feature/maadi-restoration. The eight approved references supersede the earlier Hamza inspection.

[Front](validation/character-lineup.jpg) · [Profile and rear](validation/character-profile.jpg) · [Back](validation/character-back.jpg). These Blender Cycles reviews use exported skinned meshes in the bind pose and approximate materials. The bottom row includes unplaced assets at authoring size. Do not infer additional approved heights from these images.

| Sheet | Role | Standing target |
| --- | --- | --- |
| 1000872514 and 1000872515 | Hamza, existing player | 1.25 m |
| 1000872524 | Omar, courtyard | 1.45 m |
| 1000872516 | Gedo, Grandpa | 1.70 m |
| 1000872518 | Teta, Grandma | 1.60 m |
| 1000872519 | Vendor | 1.68 m |
| 1000872520 | Woman neighbour, street walker | Unconfirmed, retain previous in-game height |
| 1000872520 | Man neighbour, pump attendant | 1.66 m |
| 1000872521 | Schoolgirl, curly-haired boy, older girl | First two unconfirmed, older girl 1.45 m |

The owner approved both neighbour assignments and staging the three children outside the scene. Keep the three unspecified heights open. The street walker and attendant use two consecutive OGS1 meshes in Walker.bytes under one gzip stream. Their existing actor transforms and collider sizes remain intact. Existing cutaways borrowing the caretaker mesh inherit its appearance. No additional scene slots. The children are in ArtSource/SheetModels outside Assets. Their neutral skeleton units are for rigging. Apply the older girl's standing target when placing her. Preserve the existing scene and GUID restrictions.

Clothing colours were sampled from midtones on the sheets. Changes include Hamza's pullover, cargo trousers and swept hair, Omar's crew neck and sandals without glasses, Gedo's beard, cap and walking stick, Teta's draped ivory scarf, and the vendor's blue robe, rolled sleeves and dark apron. The cane uses one trailing triangle range on the wrist and is hidden while using the pump bar. The rig root fits standing height independently from gameplay transforms. Hamza's tool hand keeps its original grip radius. At the shorter height the old crouch fell 22.6 mm short of the far planting release. A forward hip adjustment during ground work reduced the required reach to 344.4 mm for a 354.2 mm arm.

From GrowingStreetUnity run `python ArtSource/family.py`, `python ArtSource/Checks/SheetFit.py`, then `blender -b --python-exit-code 1 -P ArtSource/Checks/CharacterReview.py`. Regeneration reproduced all nine binary assets byte-for-byte. Ten rig checks passed including sole positions, indices, cane separation and nominal height inputs. Offline checks passed 606 tool strokes, 2,364 shoe angles, 129,600 shoe placements, four lobby viewport projections, 6,408 route trips, 24 simulated card paths, save and review probes. Android, development Android and WebGL reference compiles passed. These checks cannot establish exact visual likeness, dynamic contact or device performance.

On the next pinned Unity build, drag Hamza in the Play lobby to view the hoodie, backpack and face. Tap Play or Continue. Walk down the stairs, stop and turn near Omar, Teta and Gedo. Inspect sandal straps, scarf, cane grip and cane tip. At the pool watch Gedo use both hands. Dig, place and cover the fig. Confirm the hand reaches the stem, the blade touches soil and the grip stays closed. Toggle the camera and check both views. Follow the market route after harvest and inspect the vendor at the stall. Check the woman on the east pavement and the man whenever the pump attendant is shown. Inspect the inherited caretaker cutaways. Compare all profiles and face landmarks to the original sheets. Shading, cloth penetration in motion, camera eye line, poses and Arabic/English phone play remain open. No Unity capture, APK, cloud job or device result for this batch.

## Environment references

Parent `0214f348049d1b0a3f7127367534b5b4947a216e`. Resolve this batch with `git log -1 --format=%H -- GrowingStreetUnity/ArtSource/Checks/MarketReview.py`. Keep feature/maadi-restoration separate from main. No engine or scene edits, new metadata, character packet changes, What If changes, save changes or build requests. The [station ledger](stations.md) still applies, including session-only extensions after the meal.

| Reference suffix | Applied to existing assets | Open comparison |
| --- | --- | --- |
| 2535, 2538 | Timber balcony joists and rails, stone stair caps and iron spindles. Retained the open balcony and 17-step flight. | Check the balcony camera, ceiling and shadows. No new stair window or relocated doorway. |
| 2536, 2537, 2540 | Rose and slate single beds, woven runner, shaded desk lamp, shared shaped pillows and seat cushions, brass tap, terracotta fruit bowl. Aligned three cupboard fronts with their base. | Kept two desks, straight settee and existing window positions. Decorative props and exact room arrangement remain partial. |
| 2541 | Lightened bed masonry. Retained the existing cleanup, supervised pumping, fig and bean stages. | No parallel garden or additional reward. The sealed service tank remains closed. |
| 2542 | Four front boxes and two rear boxes, 36 fruits, brass dial, suspended pan and separated scallop surfaces. | Check the vendor and basket in motion. The scale is decorative. |
| 2543 | Tool rack backing and pegs, wheeled sorting units, retained material colours on the upper rails and stripes. | Existing open slots take paper, bottles and wrappers. No closed lids or duplicate repair interaction. C04 remains a card without a walk-in workshop. |
| 2544, 2545 | Slatted bench detail and narrower gaps between quay spindles inside the barrier. Retained existing crossings, lamps and sailing boats. | Verify C11 observations from both cameras. No additional road traffic or props in walking space. |

### Offline evidence

[Stall](validation/market-blender.jpg) shows the packed Market mesh with a reconstruction of the runtime counter, roof and posts. Recreate from GrowingStreetUnity using `blender -b --python-exit-code 1 -P ArtSource/boulevard.py` then `blender -b --python-exit-code 1 -P ArtSource/Checks/MarketReview.py`. Repeated export matched byte for byte. Boulevard grew from 125,921 to 140,015 bytes. Market contains 14,320 vertices and 7,464 triangles. Initial inspection caught black scallops and a hidden dial. The revised view at 1.10 m shows the full face. [Bedroom](validation/bedroom-blender.jpg) and [hall](validation/hall-blender.jpg) use a temporary transform adapter for Bedroom.Shell and Furnish with Blender primitives, approximate lighting and solid colours. These geometry reviews cannot verify URP, clipping during play, scale on a phone or performance.

Android, development Android and WebGL reference compiles passed against UnityEngine.Modules 2021.3.33. PhoneUI passed 460 atlas cells, 268 labels and 12 titles. Space and StrideTest passed 6,408 directed trips, 20 quay traces, 606 strokes, 129,600 shoe placements and story and station checks through C12. StationUI passed 24 simulated bilingual card paths. SaveProbe passed 41 cold loads and injected failures. ReviewProbe passed 10 predictions, 55 comparisons and 15 voluntary replays. No Editor, EditMode, PlayMode, Android build, device or cloud run here.

### Phone checks on a build containing this commit

1. Tap Play, or Continue on an existing save. From the brothers' room turn toward the beds, then the balcony. Check the two blankets, pillows, woven runner and shade. Walk downstairs. Check the stone steps and iron balusters, seat cushions and cupboard fronts. Tap Open door at the entrance.
2. Follow the garden marker. Tap Explore, then Take kit at the nursery when prompted. Tap Open the bag and choose the grabber when required. Approach litter, tap Pick up, walk to the trays and tap Sort. Tap an incorrect icon once to see the hint, then tap the matching icon twice quickly. Expect one deposit. Check that the new wheel hubs and tool board do not hide the sample cards or trowel.
3. After harvest follow the route to the vendor. Look under the left side of the awning. Check the dial and pan, four front trays and two raised trays. The vendor should remain visible. Check both cameras. At C11 look across the railing from the marked stop. Verify a clear observation and intact barrier. Repeat in Arabic and English. Run the existing CourtyardLight inspection for the evening target before visual acceptance.

## Rejected visual baseline and correction checklist

18 December 2026. The owner rejected the phone visuals. References remain an expanding set. These entries supersede earlier paired-caption requirements. For this series use `git log -1 --format="%H %s" -- docs/visual.md` on feature/maadi-restoration. No player-facing item has visual acceptance.

| Area | Status | Evidence and next comparison |
| --- | --- | --- |
| Git baseline and build settings | Verified and complete | Parent 6b397efa98b4a20b694ae88da7a87e705d37c310 matched GitHub. Only Courtyard is enabled. The scene has a single empty root. Runtime builds the world without prefab instances. FamilyRig loads OGS1 and Boulevard loads MAD1 from Resources. |
| Tested package identity and production inclusion | Missing | No tested APK, release, Actions artifact or build number available. Android #12 from f46a9ad is historical. Do not infer that this was the installed build. Check the next clean diagnostic APK receipt, SHA256 and on-screen version. |
| 1, 2 and 5 from original set, map, HUD and dusk | Partially implemented | Live world, labels and routes exist. Compare player position, 12 pins, roof occlusion, day/night lighting, lobby and touch targets with phone captures. |
| 3 and 4, garden transformation and street | Partially implemented | Check the same view after each interaction, including debris, weeds, water, soil, fig, leaves, gates and handoffs. |
| Character sheets and Hamza portrait | Partially implemented | See Character sheets above. Compare neutral front, profile, three-quarter, full height and moving player. Three heights remain open. |
| Family uniqueness and other actors | Implemented but not yet verified | One Grandma call and a separate similarly dressed woman walker. No confirmed explanation of the owner's two Grandmas. Guard launcher and re-entry, distinguish pump role and suppress originals during actor doubles. Run inspection on reload, resume, cutaways, cancellation and each station. Check repeated props, triggers, markers and vendors separately. |
| House 2535–2540 | Partially implemented | Compare both rooms, landing, stairs, reception, dining, kitchen, door and balcony views inside and out. Existing Blender views above show insufficient block geometry. |
| Garden, market, workshop, recycling, streets, Nile 2541–2545 | Partially implemented | Inspect station props against the prior table. Check pedestrian access and camera clearance. A card alone does not constitute a workshop. |
| First launch and independent scripts | Implemented but not yet verified | Previously incorrect. Profile, settings and shared text paths changed. Confirm actual fonts, taps, clipping, numbers, RTL alignment, warning labels and language persistence. |
| Grade pedagogy, What If, V2 and V1 | Partially implemented | [Individual C01–C12 gaps and phone checks](stations.md). Grade 1 gets first-attempt sorting help. Support already changes samples, portions, fitting, planning and observations. The full grade matrix, cinematics, consequences and session-only progression require further work. |
| PlayMode, EditMode, device performance, screenshot matrix | Missing | No Editor, adb or APK here. Preserve old and new same-angle views, test both cameras, scripts and screen sizes. No paid or cloud jobs. |

### Profile and identity batch

First launch, including existing saves without a valid preference, opens language and grade selection. English defaults on a fresh install. Help during an activity also updates the preference. No changes to story serialization. English bypasses the Arabic textures. Arabic uses shaped runs with separate numeric counters. Investigate missing-label warnings on device. The profile displays Application.version. The clean diagnostic export now sets its own version code at build time and requires a packed resource receipt before copying an APK. This editor-only step has not run. Do not assign a cloud number from local source.

Run Inspect Courtyard → FirstProfile steps 1 and 2 on 6000.0.58f2. On a fresh device choose Arabic, tap 1, then Continue. Reopen and expect the Arabic lobby. Tap the globe, select English, 6 and Continue. Reopen, tap Play and verify no first-attempt sorting arrow for Grade 6. In the soil activity check three samples and two rounds. Tap Help and choose 1. Check two samples and instructional help. Compare the street walker, Teta in the garden and the man at the pump. Revisit the lobby twice and interrupt a smoke replay. Confirm one person per role and no extra handoff.

## 18 December · Distinct silhouettes

Profile fix and parent `926ab284326cfd9b6290c9f1a0e95a8ac5bd7001`. [Blender close-up](validation/character-faces.jpg) replaces earlier face comparisons. Run `blender -b --python-exit-code 1 -P ArtSource/Checks/CharacterReview.py -- --portraits` from GrowingStreetUnity. Crowns align for inspection only. Studio lighting and static skin differ from gameplay. Compare 2514, 2515, 2518, 2520 and 2524. Hamza now has shaped nostrils, mouth, a lowered sweep and a bound collar. Omar has a reversed, shorter fringe. Teta has cheek and eye folds, higher scarf trim and a broad wrap. The pedestrian has a diagonal wrap and a long end on the opposite shoulder. Unplaced children and other approved roles stay as recorded above.

SheetFit checked ten packed rigs and standing soles. Space and StrideTest passed including 606 reaches, 6,408 trips and 129,600 shoe placements. The last change aligned two scarf edge trims and SheetFit passed again. Grip sampling still found 103 of 10,200 samples inside the shaft after the existing correction. Recheck grip, cloth and blinking in motion. One Grandma spawn, separate Walker and an owner guard exist. Similar silhouettes were reproducible. A duplicate spawned Grandma has not been reproduced or ruled out in Unity. Check the garden, east pavement, pause and return, two lobby reentries, story reload and cutaways in both cameras. No new asset identities or scene edits.

## 18 December · Repair aisle and station map

C04 `11741219d674783c3cae7268e45caa5fc423eb95` supersedes the counter-only check. [Bench evidence and interaction](stations.md#c04--restore-the-carrying-box-or-test-a-sound-spare). The market apron now has a west repair aisle. A separate building and adult animation are still open. The loading test stays on the top.

The angled full-screen map and district now share all twelve numbered controls. The carousel previews only the current station. Opening the map resets any prior pan. Leader lines use the world projection. C03 targets the fruit stand until lunch is packed, then the table. Multi-location tasks follow the active stop. The garden-only overlay retains bed and tap shortcuts. Initial phone geometry passed five simulated landscape sizes with left and right insets. PhoneUI checks source and computed rectangles only. MapReturn now checks twelve selection callbacks per map and compares story state, pending an Editor run.

On phone select Map → Open map. Tap each number at default zoom. Expect a distinct title, a lock for future activities and no advancement by tapping a number. Tap All 12 stops for the route directory. Confirm 03 at the stall before lunch and the table after lunch, 04 at the west workbench. Pan from a number, zoom, recenter and return. Check both scripts separately, including occlusion by mission markers. No device verification or visual signoff.

## Ground floor and desks · 18 December

Follow the kitchen and bedroom references. The pantry faces the room from the solid west wall, leaving a low open crockery unit under the window. Two backing pieces span the 165 mm gaps to the shell. Returns anchor the blind and rail. The front door now shares one track between construction and movement. The outer pull clears the wall by 10.3 mm throughout the slide. The sketchbooks sit on the desks clear of the lamp. Space.py checks the measured fixtures against the shell and exports the updated route obstacles. Keep the gate span distinct from the bracket depth.

These are geometric checks. The lower windows still use a simulated view. In play go downstairs, face the sink, turn to the tall cabinet, then walk through the door and back. Check light leaks, camera clipping, clearance around the shelving and the right-hand moving panel on device. Compare both bedsides on the return upstairs.
