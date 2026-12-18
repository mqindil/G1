# A corner for a neighbour · V2

Follow the approved 17 December V2, using V1 for dialogue and supporting detail. Work from feature/maadi-restoration. In GitHub use History on this file for the exact ordered station commits. A revision cannot embed its own hash. The district now maps all twelve story stations. Use live approaches for route endpoints. Keep child data off the network.

## Starting point

GitHub f13777da6b7fb66d5b1ba00901492e01f7857a19 already contains route predictions, real handoffs, replay, persistence, both lunch rounds and the full bean cycle. The old scratch preview edits were isolated. The latest available Android 9 archive labelled f13777d passed ZIP CRC. SHA-256 3b648ecb5b0415dfc6c6abf3139fcc58ca5c43da3e2fb99410e411af70cb706f, ARM64 IL2CPP. Metadata includes PreviewRoute, DrawPrediction and OutcomeCaption. The player identifies 6000.7.0f1, the project pins 6000.0.58f2. No embedded Git SHA established. No claim of stability, installation or performance. No build requested. Retain the pin and compare the next authorised test with this package on the same phone.

## Ordered work and checks

P0 — C01 read-only summaries and envelope, C02 soil transfer. P1 — C02 harvest, C03 market to kitchen, C04 box. P2 — C05 report, C06 pack, C07 lighting, C08 accessible route, C09 collection, C10 rest. P3 — C11 observe, C12 exchange and revisit. C04–12 had no playable equivalent at baseline. A sign or an existing effect does not prove a mission.

All entries below describe source and offline checks. No Editor, Android runtime, frame timing, visual acceptance or child playtest is implied. Use both languages at 16:9 and 20:9 with sound off, resume after Android Home and repeat taps. Measure p95, stalls and peak memory over the same 30-second walk, corner and Nile on each build. Investigate over 10% p95 regression before expanding effects.

Run in GrowingStreetUnity with .NET 8 and Python 3. Generate the survey with `python3 ArtSource/Checks/Space.py --routes /tmp/v2routes.json`, then `dotnet run --project ArtSource/Checks/StrideTest.csproj -- Assets/Resources/Maadi /tmp/v2routes.json`. Run SaveProbe.py, ReviewProbe.py and PhoneUI.py from ArtSource/Checks with the project as working directory. Keep StreetDecisions, Restoration, GUIDs, scene files, the controller, cameras and rewards intact. New effects are session-only unless backed by an existing completion flag.

## C01 · Uncover the corner

MissionLedger observes valid checkpoints. The two existing mission celebrations stay. Each is followed by a read-only scrollable list and a fixed Continue, outside timed What If playback. Confirmed pick/sort pairs retain piece identity during a session. A cold start uses counted groups. Only actual service destinations enter the second list. The first movement prompt introduces Omar's envelope. Clearing the corner, the visit and the fourth handoff give visual transitions. Same shaped label atlas, original palette and equal prediction cards. No replay, save, controller or scoring calls from the card. One shared bilingual vocabulary pass for the planned stations avoids a separate texture per mission.

Offline — two receipts, cold grouping, six deposits, five detours, repeated reads and double close passed. Also 720 sort orders, 2,924 trips, 136,346 route links, 41 cold loads, five damaged primary records, four failed writes, 10 predictions, 55 comparison and 15 replay runs, 406 Arabic cells and the phone rectangle checks passed. C# syntax checked in three configurations. The engine, swipe feel, glyph size and comprehension still need the phone.

Phone — Play → Continue. On a fresh start look for the envelope during Swipe to move. After visiting the tree scroll What you did, tap Continue twice and check 50 points. Deliver the four groups, finish the comparison, check a second list and 110 points. On a resumed save the sorted count replaces unknown history.

## C02 · Check moisture at the bean beds and recap the real harvest

18 Dec · Same-plot retries retain the sample in the same day. Moving an unfinished exercise to a different bed or day clears the puddle and invalidates old taps. After solving it, check the nearby covered bed for Dry soil and water it once with the real can. Look for Damp soil at stages 4 and 5. No moisture claim on empty, unsown, uncovered or harvest-ready soil. The HUD reads crop state without spending water or issuing a reward. StationTest covers stages 0–6, six grades, three days, plot changes and stale events. Android legibility still needs verification.

Parent `bdd58f6865543e5a2c16bcaff49c1f1b765dd70c`. Tap Check the soil near a real bed. Inspect one sample then water the cracked one. Choosing damp soil shows a puddle. Retry without spending a dose. Help → 6 changes to three samples and a second dry location. Continue and complete real bed actions, two Next day transitions and Harvest. Only that harvest opens the activity receipt and existing market gate. Keep the existing consequence for watering a real moist bed. The optional model never spends water, changes beds or replaces real actions. The list includes only current-session bed actions. The small model and all later tasks use the existing panel, tool artwork and touch dispatch. Support can be changed in each activity. All six starting grades × three days, stale taps, overwatering and the harvest gate passed.

Offline — C02 station tests plus preceding station regressions passed. 406 atlas cells and 174 live labels passed. Engine layout and touch still need Android.

## C03 · Serve the guests and start compost at the family table

18 Dec · The hall now shows baladi bread, tomato and cucumber at each served setting. A smaller third saucer appears by the stool when the grade 6 visitor arrives. Closing the card shows the portions so far. The reserved food gets a teal lid before the peel goes to a separate tray. Adding leaves shows a brown layer, then a two-second view before the receipt. No mature compost or new points. Geometry uses one lazily updated mesh and the existing table, plates and approach. BenchReview checks both orders across six grades, retries, tray bounds and fruit bowl clearance. Mobile framing and the short delay still need play review.

Phone — Serve one per guest → tap an occupied plate twice → Back. Look for a single portion on the table. Reopen and finish the other place, then the late place in grade 6. Food → Peel → Dry leaves. Check the lidded food and separate dry layer before Continue. The marker should now lead to the repair bench.

Parent `87bed61041e19c650b53665b4d6935900655ba4d`. Preserve all six market plans. With the earned lunch milestone, Back to garden → Serve one per guest starts an optional in-world route. Walk to the table and tap the prompt again. Set one portion at each marked place, save the food, select the peel then Dry leaves. Grade 6 adds a guest. Expect a batch awaiting decomposition, never instant compost. The contextual model uses the hall approach, button-sized places and the current GPS. Close returns to ordinary garden play. Session actions are independent of the saved lunch. On cold start with a completed meal, return here, without repeating the market. Backward compatibility leaves later visits and old rewards intact. The station test exercised spare portions, repeated placements, wrong items and meal gating. All nine lunch paths and 3,144 fixture routes passed.

Offline — C03 station tests plus preceding station regressions passed. 406 atlas cells and 185 live labels passed. Engine layout and touch still need Android.

## C04 · Restore the carrying box or test a sound spare

Original C04 parent `2d32f59bbaf240cac61f6d20b56f6c0ebd15a7c8`. Updated after the character pass `d9da33e2ed21f303274854300ddc335d3e482158`. Use the [workbench on the west side of the market](validation/repair-bench.jpg), not the fruit interaction. Blender review of actual procedural triangles with static support proxies and approximate lighting. Run `python3 ArtSource/Checks/BenchReview.py --render` from GrowingStreetUnity with .NET 8 and Blender. Omit the flag for geometry checks only. 1,560 triangles in this loaded example. Only the carrier mesh updates on a change in fit, approval, spare or load.

Phone check after C03 → Continue → follow 04 past the recycling desks to the bench. Face the case. Check the box → tap it → try the other shape → matching shape → Ask for repair. The overlay closes on adult confirmation. Walk away, then back. Try a light load must only work near the bench. Expect a visible parcel, short supported slide, one recap and the route to the sink. In another session take Use a spare instead. Expect a teal checked carrier. In Arabic use افحص الصندوق → اطلب تصليحه or خد البديل السليم → جرّب حاجة خفيفة. Try a rapid second press. The earlier lunch interaction must remain independent.

The initial approach was isolated by the seat and desks on the 25 cm grid. Shortening and moving the seat opened the west passage without changing player radius, route rules or desk locations. Four geometry combinations, 24 simulated profile to C12 paths across two languages, remote and repeat load rejection, 6,408 trips and 368,984 links passed offline. No Unity play. The inset work area reuses an existing plinth. Part matching is still illustrated. The check is simulated without an adult performance. No dedicated workshop interior, donation inventory or carried box yet.

## C05 · Trace the drip and report it independently of the light

18 Dec, after `50166ade12d6cba41f2a3d2f0986a3495f802f79`. The real dining pendant now switches with a rocker on the stair wall. Follow the dry approach to (-3.70, -9.67). A falling bead, expanding ring and reused local water sound mark the aerator. Reporting clips a spanner tag to the jamb. Switching off or reporting does not fix the leak. The active report and light state continue through the return visit within this session. The last action leaves 1.25 seconds for the outcome before the recap. Both choices still use the existing touch cards. Adult service and grade-specific follow-up are pending.

On phone choose دور على التنقيط → أوضة فاضية → اطفي النور first. Approach the sink with sound muted. Watch a drop hit the basin, inspect, then بلّغ عن التنقيط. Expect a yellow service tag and one recap. Revisit after Continue. In separate sessions try reporting first and اطلب المساعدة للاتنين. Neither route should remove the drip. Check sightlines, response time and audio in Unity.

Offline C05 tests cover both orders, delegation, wrong floor, range, 17 sample rates from 24 to 120 Hz and the C06 handoff. All 6,408 trips, 369,668 links, 20 quay traces, 24 UI walks and five map sizes passed. Geometry was checked against source dimensions. No Unity binding or runtime test.

Historical implementation follows.

Parent `618623bbb75edd6c9a2e3bf55dc0f05707c48d7c`. Continue → Find the drip. Approach the marked dry kitchen floor. Tap the water icon to inspect, then Report the leak. At the second location tap Switch off. Empty room reverses the order before starting. Ask for both delegates both jobs. The pulse and reused water sound persist until the report activity ends. Reported never means repaired. This interaction uses a local lamp symbol on the dry side of the lounge, not a live electrical prop. Both orders, delegation, rejected remote switch taps and 3,852 route trips passed.

Offline — C05 station tests plus preceding station regressions passed. 406 atlas cells and 200 live labels passed. Engine layout and touch still need Android.

## C06 · Pack the envelope, a pencil and water into three usable slots

18 Dec, following C05 `a79a4505850062f82f3db9e2cc4794988bf49512`. The new entrance cabinet is 16 cm farther back than the first draft to clear the measured stair-to-door walk. C06 now targets (-6.76, -8.28). The existing touch card drives one mesh on its shelf. Back out to inspect before completing or watch for two seconds after a correct check. The borrowed case has high sides. The brown insert fits the existing bag. Both have three spaces, supports for the thin items and a broad bottle base. The two youngest grades get a hint on the spare pencil. Slot and bottle placement mirror in Arabic. The borrowed case uses the basket symbol through the ending. As before, the player carries the choice forward in session memory. No inventory, speed or save change. C12 still uses a diagram.

[Blender inspection of both alternatives together](validation/packing-trays.jpg). The actual scene shows only the selected model. BenchReview.py --trays exercises the production vertices and checks adding, overfill, removal, refilling and mirrored placement for both inserts. Also rechecks the C04 bench following extraction of the shared board geometry. Space and PatioRoute passed 6,408 trips and 371,448 links. No Unity gameplay evidence.

Phone check in Arabic — جهّز شنطتك → استعير علبة → ظرف → قلم → the other pencil → زجاجة. Tap the spare pencil in the top row, then زجاجة → راجع القائمة. Look for one of each, one recap and the C07 objective. Repeat in English with Use your bag. The scene camera remains under player control. Check sightlines from the doorway and the time allowed to see the packed carrier.

Historical implementation follows.

Parent `3539bfe854235fb11392763a4f2c7fde356f632e`. Continue → Pack your bag inside the front door. Use your bag or Borrow a case. Add two pencils and the envelope, try to fit the bottle, remove a pencil by tapping its occupied slot, add the bottle and tap Check the list. Both carriers and either pencil work. Overfill, removal, correction, repeated validation and 4,104 surveyed trips passed. The selected carrier stays available during this visit. No purchase or movement modifier.

Offline — C06 station tests plus preceding station regressions passed. 406 atlas cells and 209 live labels passed. Engine layout and touch still need Android.

## C07 · Make the invitation readable under two lighting conditions

18 Dec after `0ee1e17d0ad300d617b3473ebdcaf0bd854a17f0`. The single movable arrow board clips to the shaded west wall or the window bar clear of the pantry. Its surface, arrow and reading strip follow the card. A lit but shaded daytime sign prompts relocation first. At the window it prompts switching off. Grade 4 tests both positions under fixed conditions. Grades 5–6 compare both times. The recap records the successful light source and Omar’s reading outcome. A short HUD result precedes it. No extra light, camera or Omar is created. The mounting test checks source coordinates. A real Omar reading performance, visibility and daylight contrast still need work.

Try Help → 4. Choose Window → Test the sign during the day. Try Shade → Test the sign. Switch the lamp on and test in the shade. Expect Move the sign, then Switch off after moving to Window and testing. Switch it off and test again. In grade 6 repeat under evening conditions with Lamp. Arabic labels include شبّاك, ضِل, لمبة, جرّب اللوحة. The outcome should say عمر شايف العلامة. Verify C08 follows once.

Historical implementation follows.

Parent `379e525a1631a41d42144c36977c6140c893f0af`. Move the sign → tap Shade → Test the sign. The arrow is obscured. Move to Window with the lamp off in daylight. For the evening comparison use Lamp then Test the sign. Help → 6 tests both times. The first case samples DayCycle, the second is a local comparison in the activity. No lighting or camera changes. Night, daylight, switching, avoidable use and 4,364 surveyed trips passed.

Offline — C07 station tests plus preceding station regressions passed. 406 atlas cells and 219 live labels passed. Engine layout and touch still need Android.

## C08 · Place an accessible crossing sign and reach the opposite pavement

18 Dec after `e8ed1d8a3f6dc8e053ed297a2c555f5bcd8f3886`. Grandpa uses his existing actor and route field to approach the kerb, wait for a plan, cross and later return to his garden circuit. His own arrival reserves the traffic hold and opens the gate. The controller is unchanged. The selected plan places one nonblocking arrow on the guard beside the zebra. Assistance remains available at C12. No extra actors, unsafe route or new save field.

Twenty offline companion round trips through the survey passed at 24/30/60/90/120 Hz with both cart and bed configurations. These check waypoint steering, kerb waits, clearances and return. They exclude Unity turns, crowds, gate timing and live vehicles. The UI still allows independent player movement. Omar's demonstration and multiple visitors remain open.

Phone — Meet Grandpa → Wait with Grandpa → Steps ahead. Expect no route through the obstruction. Choose Clear path or Get adult help. Look for the arrow on the rail and one Grandpa. Wait at the near kerb for the cars, cross the stripes together and confirm on the far pavement. Return to the lobby then resume. Check that he can clear the gate and cannot block the interaction circle.

Historical implementation follows.

Parent `2317a25bede4fb18045985bff4ef776c794b4dfb`. Meet Grandpa → Wait with Grandpa → try Steps ahead, then Clear path or Get adult help. Walk the marked crossing when clear. Tap Follow the sign only on the far pavement. The adult is represented by the companion cue, not a new escort actor. Actual collision, car holds and crossing boundaries remain authoritative. Tests rejected actions in the road and outside the crossing, checked two valid plans and exercised 4,908 surveyed routes. Device review must confirm the hold and the marker from both directions.

Offline — C08 station tests plus preceding station regressions passed. 406 atlas cells and 227 live labels passed. Engine layout and touch still need Android.

## C09 · Separate smoke comparison from immediate and booked collection

18 Dec after `bd4e8022a4a9c428186d822c74f0eacc14342185`. A rail-mounted collector pocket beside the C09 approach holds three paper sheets. Tap If it burns again to reverse the diagram. Physical paper stays put during comparisons, referrals and reservations. Immediate handover clears the pocket and adds a receipt. Booking adds a calendar and keeps the paper. The summary records the actual outcome. State remains visible at C10 during this session. No fire or physical collector NPC.

BenchReview now isolates the tray from the C07 Unity binding and checks the geometry for both paper outcomes. StationTest confirms reversible preview, referrals, receipts and carryover. StationUI passed 24 simulated walks. On phone approach 09 after crossing. Try the diagram twice, then Paper → Book collection. Look for the paper and calendar on the guard. Compare Hand it over on another run. Only the receipt should remain in that case. No Unity capture yet.

Historical implementation follows.

Parent `a294159cac6b10fdd4f535ca54ef05e08dd3cc4c`. At the service marker tap If it burns. The paper pile shrinks only on the diagram while smoke rises. Tap At collection → Bottle to see the worker referral. Tap Paper → Book collection. The receipt should say Waiting for pickup. Hand it over confirms actual collection in the model. Both routes and 5,192 navigation trips passed. This is a visiting service on the far pavement with a symbolic worker. No fire, score, emissions estimate or What If edits.

Offline — C09 station tests plus preceding station regressions passed. 406 atlas cells and 236 live labels passed. Engine layout and touch still need Android.

## C10 · Test a shaded rest stop and defer the hottest trip

18 Dec after 7ca6d6d. A covered timber seat fits between the palm and the next tree. Approach (-19.02,9.14) from the river side. The sign shows a seat or a clock according to the confirmed plan. Postponement moves an illustrative sun on the card only. C11 starts with no observation time credited. Offline tests covered grades 1 and 6, wrong confirmations, time and bottle continuity. Space and PatioRoute passed 6,408 trips and 375,240 links. Check the actual shadow, head clearance, vegetation and camera in Unity.

Phone — choose In the sun, then Rest in shade → Drink from your bottle. In the extreme heat scenario choose Go later → A cooler time instead. Look for one marker on the support and one receipt.

Historical implementation follows.

Parent `7704dafcc62a144d494f11053010096913e94aaf`. At the palm tap Choose a rest spot → In the sun, then Rest in shade → Drink from your bottle. Go later → A cooler time is another plan. The harder scenario selected on entry requires postponement. This represents a hypothetical hot day, no weather data or global clock change. Both routes, incompatible confirmations and the extra heat constraint passed plus 5,484 surveyed trips.

Offline — C10 station tests plus preceding station regressions passed. 406 atlas cells and 243 live labels passed. Engine layout and touch still need Android.

## C11 · Observe a bird and reeds from either protected Nile viewpoint

18 Dec after c5aaf4f. Use binoculars now returns to the live view from the selected safe spot. Turn toward the Nile, keep the moving egret in frame until the sight turns gold, then tap the bird and the reeds. Grade 1 only requires the bird. Picture remains available during both observations, even if the production camera never frames the target. Backing out and moving away cannot award observations. Input checks the current revision and distance. No camera change, sound dependency, nest coordinates or rail bypass.

The egret has separate wing pivots and follows an analytic loop inside the boat envelopes' shoreward clearance. Offline tests cover 1,800 flight samples, both shore approaches, interrupted observation and switching to Picture after the bird. The physical targets and taps still require Unity and device checks. Test صوت off, افتح المنظار → طير → نبات, then try صورة at the second viewpoint.

Historical implementation follows.

Parent `3526de2d6d77405a82be0ae9c15d312b31cefdca`. Choose Next for the second point or follow the first marker. From behind the rail tap Use binoculars, wait for wing movement and tap the bird, then the reeds. Picture gives the immediate, larger-target alternative, including during the wait. Grade 1 only requires the bird. The illustrated close view is an animated field diagram. No live zoom, tracking, species claim or protected camera modification. Both vantage points, early input, long resume delta, fallback and 6,092 route trips passed.

Offline — C11 station tests plus preceding station regressions passed. 406 atlas cells and 250 live labels passed. Engine layout and touch still need Android.

## C12 · Exchange the labelled envelope and visit again

18 Dec after 1dc8564. The return stop now faces a table at (-4.62, 3.03). It appears at C12, after the pickups, pump and earlier visits. A one-time collider resurvey includes the table. The existing Walker approaches from the east and changes side with the access choice. The stand shows the borrowed case or repaired or spare carrier, with retained packets. The one envelope slides to the visitor side after an explicit gift. A separate time step reveals the sprout. Revisit retains the stand without a second gift. The diagram supplies the legible label. The 3D packet uses a bean seal and marks. Hand contact, visitor arrival timing, full before/after film and persistence after process death are still open.

Space and StrideTest now cover eight configurations with and without the table. 12,816 trips, 751,608 links, 40 quay traces and guest paths from both ends of the east route passed. Six grades, two layouts, stale submissions and read-only visits passed the isolated models. BenchReview checked four case and access combinations. The independent UI harness passed 24 paths. This does not verify Unity character avoidance or phone visuals.

Phone — leave the river, approach the table. Choose Dry seeds, Beans · 17 Dec, reserve and share when asked, then choose the carrier, access and time. Check that one visitor approaches. Wait for the visitor to face the table, then tap Give to the neighbour. If blocked for eight play seconds, tap Leave on the table instead. Neither waiting nor repeated taps may transfer twice. Watch the envelope, then A few days later → Continue. Expect one sprout, one summary, Stay or Go home and no duplicate gift. Arabic controls include بذور جافة, احتفظ, شارك, سلّم الظرف للجار, بعد كام يوم and ارجع البيت.

Historical implementation follows.

Recovery on 17 December 2026. The remote tip was C11 `a3d28feda0ffa7b99d303e1f06fe7c90a2275d51`. Verified C01–C11 ancestry in order, bdd58f6, 87bed61, 2d32f59, 618623b, 3539bfe, 379e525, 2317a25, a294159, 7704daf, 3526de2, a3d28fe. No C12 source or later C04 repair ID was recoverable there. The single child commit restores both. Resolve its full SHA even after later changes with `git log -1 --format=%H --diff-filter=A -- GrowingStreetUnity/ArtSource/Checks/StationUI.py` from the repo root. Resume from the latest reviewed feature/maadi-restoration tip. Keep main and the separate Android 10 and 11 snapshots untouched.

The same session carries the box, bag choice, crossing assistance and shaded or postponed trip into the exchange. The player walks back from the rail to a surveyed courtyard point beside the restored corner. Interaction requires the existing distance, floor and line-of-sight checks. A diagram shows both sides of the table. The envelope moves to the chosen reception side only at Give to the neighbour. A separate time step precedes the shoot. Closing the last receipt offers Stay or Go home and never advances beyond C12. Reopening shows only the completed stand. No new currency, storage, scene object, camera, importer or What If change. The C04 repair action uses 923, separate from the part targets 920/921 and spare 922. Its callbacks capture the painted revision.

### Device acceptance still open

1. With a completed meal, enter Free garden. Tap Serve one per guest, follow the marker and tap the prompt again. Follow the C03–C11 entries above in the same process. At C04 tap Check the box, try the wrong shape, then the matching shape, Ask for repair and Try a light load. Check that holding one finger on a part while switching screens cannot submit the repair.
2. At the rail use Picture → Bird → Plant life (grade 1 only needs Bird) → Continue. Walk back over the crossing to the courtyard marker. Tap Choose dry seeds → Damp seeds, then Dry seeds → Envelope. Expect local feedback and no handoff. Tap Beans · 17 Dec. Grades 1–2 get two prepared portions. For grades 3–6 tap Share three times to test recovery, then Keep → Share → Share.
3. Tap Box ready → Steps ahead. Check that the stand remains unconfirmed, then tap Clear path → Rest in shade. If Extreme heat appears, use Go later. Try Borrow a case → Get adult help → Go later on a separate run to reverse the layout. No points for setup.
4. Tap Give to the neighbour twice quickly. Check one transfer, then A few days later → Continue. Check one receipt, one Give entry and 110 unchanged story points. Tap Continue → Stay. Use Another visit and follow the marker if away. Tap Go home, walk to the family table and tap Go home at arrival. Expect free play there. Another visit must show the stand without a second transfer. Repeat in Arabic, mute sound, test both cameras and background during a card.
5. Cold launch after C12 should retain earned harvest, meal and existing v1 story progress as applicable. The extensions are session-only. A completed meal resumes at C03. The station, portions, route choices and ending do not survive process loss. The twelve-stop directory uses the three persisted milestones plus the current session. See [visual checkpoint](visual.md).

### V2 coverage and limits

| Station | Source implementation | Remaining difference or verification |
|---|---|---|
| C01 | World restoration, pump, fig, four handoffs and two receipts | Check envelope cues, comparison recovery and timing in play |
| C02 | Sample retries, nearby bed condition and real harvest | Sample is optional. Verify mobile cue legibility |
| C03 | Market, portions on existing plates, reserved food and waste tray | Test camera view. No persistent compost maturation |
| C04 | Bench route, physical box, fitting, spare and load | Matching and adult approval use cards. Verify framing and contact |
| C05 | Drip, switch, pendant and maintenance tag | No physical repair simulation |
| C06 | Cabinet, three-slot packing tray and borrowing | Session inventory. Check mirrored controls |
| C07 | Move the sign and compare lamp conditions | No measured light or performed reading |
| C08 | Two approaches, sign, Grandpa crossing and return | Verify waits, traffic and recovery if blocked |
| C09 | Rack, smoke comparison, collection receipt and booking | Symbolic worker and no persistent pickup schedule |
| C10 | Shaded seat, meeting marker and delayed travel | Local time cue without a weather simulation |
| C11 | Two rail approaches, live egret, reeds and picture fallback | Check tap accuracy, obstruction and camera reach |
| C12 | Courtyard table, label, carrier, visitor, gift, sprout and return | Arrival timing, hand contact, persistence and later visit staging pending |

Grade support is partial. V2 duration, comprehension, optional discoveries, larger world effects and all phone acceptance remain open. Do not represent these card activities as twelve fully staged 3D missions.

### Reproducible offline evidence

[Latest evidence](../TEST_REPORT.md) includes the eight fixture configurations, 12,816 trips and 751,608 links. The counts below are the earlier baseline.

Run the commands in Ordered work and checks plus `python3 ArtSource/Checks/StationUI.py`. The new probe drives production card callbacks and hit lookup with drawing doubles and assumed arrivals. It checks caption lookup and button centres, ID uniqueness, completion and return. It cannot check glyph appearance, device physics or tap feel.

- C01–C12 models passed, including six grades × two C12 layouts, wet and unmarked retries, stale taps, one transfer, revisit and cold restart. C02–C12 cards passed 24 simulated paths across English and Arabic at 640×360 and 1600×720. PhoneUI passed 406 atlas cells and 268 labels.
- Space and StrideTest including StoryTest passed 6,408 directed trips, 365,696 links, 720 sorting orders, nine lunch paths and 129,600 shoe placements. SaveProbe passed 41 cold loads, five damaged primaries and four injected failures. ReviewProbe passed 10 predictions, 55 comparisons and 15 replays.
- RuntimeCheck compiled Android, development Android and WebGL defines with zero warnings or errors against UnityEngine.Modules 2021.3.33. Roslyn parsed 55 files in Editor and both Android configurations. These checks omit Unity import, Unity 6 API binding, actual rendering, IL2CPP and gameplay. No EditMode/PlayMode assemblies found. No Unity executable, Android build support or connected device available here.
- Follow BUILD_GUIDE.md on an activated 6000.0.58f2 host. Use the SHA-based private diagnostics package. Android 9 is historical only. The two numbered snapshots do not establish the next available build number. No paid or cloud job authorised. Check the actual scene, collisions, feet, input, route changes, language, interruptions, performance and APK on hardware before acceptance.
