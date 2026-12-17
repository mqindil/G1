# Phone review · 17 December 2026

Start at feature/maadi-restoration. Baseline eb67c07. Each numbered section records a separate batch. Use git log --oneline -- docs/phone-review.md for the exact corresponding commits. No Unity or Android acceptance in this ledger yet. Use the same test app and signing machine for upgrade checks. Leave the installed game alone.

## Ordered backlog

1. P0 · Make a trusted host produce a separate Android APK. Give the owner a copyable report at normal speed.
2. P0 · Keep the last valid v1 progress through close, interruption, failed review and restart.
3. P1 · One action per prompt, six words at most. English and shaped Arabic, large touch targets and readable text.
4. P1 · Feet, stairs, walls, stops, turns and both cameras.
5. P1 · A visible problem, one idea, then an action. Lead with motion. Let the child see the results of care.
6. P1 · Two plausible choices, immediate visible outcome, risk-free retry, no duplicate rewards.
7. P2 · Light, materials, camera readability, water, animation and moving cars. Compare the same views on a phone.

Across all seven, test whether a child can act and then explain the consequence without an adult reading the prompt. For grades 1–2 use action and icons, grades 3–4 add short words, grades 5–6 compare results and quantities. Keep Hamza, the Maadi family and the connected missions. Use the design plan's teaching pattern within the current world. No generated films.

## 1 · Build and report

Operator instructions in [BUILD_GUIDE](../BUILD_GUIDE.md). The approved Android frame target is 30, other platforms retain 60. Normal-speed development play accumulates frame times, stalls over 250 ms, peak sampled Unity allocated memory and up to 32 recent review events. No device ID, personal data, automatic upload, fixed inspection clock or production progress. Values cover the running session. Memory is sampled once per second, not process RSS or a GPU counter. Relaunch starts a new report.

Phone check once delivered — install Growing Street Test alongside the game. Open Play, walk for 30 seconds, tap ☰ → Copy report. Expect Copied. Paste in chat and attach an Android screenshot if useful. At the lobby the button is on the Play page. Confirm version suffix, resolution, target 30, frames, p50/p95, max and peak MiB. Repeat after a What If replay. Report access during a hard freeze is not guaranteed.

Offline checks passed for a temporary Git export, dirty checkout refusal, rejection of an incomplete APK fixture, deterministic .NET timing histogram and C# syntax. No available activated builder. The command, IL2CPP import, signing, clipboard, Arabic layout and frame rate still need real verification.

## 2 · Checkpoint integrity

Preserve both v1 records and existing unlock keys. Validate the original core before accepting a save. Serialize before touching either slot. Group the viewed flag, pending state and unlock with a single flush per transition. A reported write failure leaves the latest transition in memory for retry at rest or when leaving. No redundant pause flush during an already committed What If. If the warning persists, keep the app open and check free storage.

Run ArtSource/Checks/SaveProbe.py from GrowingStreetUnity with .NET 8 and Python 3. It passed 41 cold loads, five malformed primaries and four injected write failures including the final unlock. ReviewProbe passed all 70 cases. These doubles test game logic, not Android filesystem durability. There is no v2 migration or guarantee against both records being destroyed, a silent OS write failure or force-stop before a successful flush. Unfinished actions restart at their last confirmed boundary.

Phone — after a successful sort, note the counter. Open Recents, swipe the test game away, reopen Growing Street Test → Play → Continue. Expect the same deposits. Repeat during a comparison, tap Continue twice and relaunch. Expect one handoff, one reward and the next objective.

## 3 · Interface and language

The generated 2048² Arabic texture keeps its original importer. Variable-width cells cover mission and teaching copy, water choices, tray names, replay, recovery, diagnosis, lobby and garden counters. Development builds warn on unhandled English labels. English has a 12 px floor, wrapping and a condensed objective. Short screens drop the secondary mission line. Small taps have a density-based allowance prioritizing visible controls, then nearest edges. A distance tap can no longer release as a newly appeared action. The inventory hint takes precedence at a target requiring a tool.

Main prompt changes include Move → Swipe to move, Backpack → Open the bag, Destination → Find the door, Map → Check the map, Take gloves and grabber → Get cleaning tools, Inspect standing water → Check the pool, Watch with Grandpa → Follow Grandpa, Dig in the marked soil → Dig here, Return to the station → Go to the bins, Choose a destination → Choose a place. Distances use Near or Far. The objective has a tool or route symbol. Action controls remain available for map, camera and backpack.

ArtSource/Checks/PhoneUI.py passed 271 occupied, non-overlapping cells and 143 required labels. Pillow measured compact English objective widths using the shipped font at 320 px. No claim about all dynamic HUD combinations, real 48 dp hit rates or Unity font metrics.

Phone — tap the globe → Arabic → Play. Read the move prompt, walk, tap the bag and hand, open and close the map. Tap camera and bag ten times each. At the trays and water choice look for shaped Arabic, no clipped action, no accidental adjacent button. Switch back to English and compare.

## 4 · Movement and support

Brake on the landing before either end of the flight. Apply the existing ankle, toe and heel walkable support test during crouch and clear stale foot locks. Smooth the first-person eye height and limit the forward offset with a sphere covering the lens corners. The original third-person boom and controller remain.

StrideTest passed approach braking both ways at 24/30/60/90/120 Hz, 16 near-plane combinations, 12,003 stair ankle positions and 129,600 shoe placements. These checks do not run CharacterController, Physics or the skinned mesh in Unity.

Phone — in the bedroom drag left to run to the stair entrance. Keep the stick forward on descent, reverse, then stop on the landing. Tap camera, walk up to the door and drag right to turn. Expect a slowdown before the flight, no wall visible through the lens and a stable stop. Switch back to watch both shoes while digging.

## 5 · Watch, act, then learn the next step

Five short story lessons show three motions each with no compulsory recap, keeping the former full lesson available through Review. Watering now follows the child's cover action. At the end the ordinary Start Task button returns control. In the 13-second imagined water branch Bondok, the existing dove, dips towards the discoloured water, droops and reappears on the clinic table. A carer examines him. Camera snapshots no longer force a wide shot into the player's river view. No video playback or new scene. The design plan's pond example is adapted to the existing Nile checkpoint. Hamza stays the protagonist, and the child never handles unsafe water. No new dialogue was recorded.

Five short sequences and optional review, all 35 original clips, 70 simulated comparison/replay paths, 284 shaped cells and 157 live labels passed. Motion timing, beak contact, clinic framing, the care gesture and comprehension require device review.

Phone — approach the garden and tap Explore. Use Next through the three movements. On the last, try Review for the long version or Start Task to return to the nursery objective. After planting, cover the roots and check for the clean tap demonstration. During the dirty-water branch watch for the bird at the Nile, the same bird at the clinic and a return to the choice or comparison. Ask what hurt the bird before reading the caption.

## 6 · Preview a route before Go

From 1410b44, tap either stacked destination to see a small animated prediction beside it on the next repaint. Tap the other card to compare freely. Go starts the selected route. The preview uses existing English and shaped Arabic comparison captions, even if a destination photo fails. It creates no camera, changes no world objects and never marks a film watched. Back cancels. Full character reactions, retry and comparison stay with the real interaction. No new reward or v1 field. The planting and care milestone still pays 50 and each completed delivery pays 15.

Phone check in Growing Street Test, landscape, in both languages

1. After sorting six items, inspect the pool and tap Choose. Tap Take to the river for Dirty water. Tap Ask an adult for Clean ground. Switch twice. Expect no movement, points, film or Replay unlock. Hold Go and tap the other row with another finger before releasing Go. Expect to stay on the cards.
2. Tap Ask an adult → Go. Walk to Grandpa, tap Ask, follow him and tap Watch. Check the sealed tank and the first What if? film, then Continue. For the alternate path use Take to the river → Go, walk to the overlook and tap Dump. Retry without losing the six sorted items.
3. At the paper decision tap Leave outside for Smoke, then Paper collection for Paper collected. Tap Go, walk to the paper desk and tap Deliver. Expect 50 to become 65 only at handoff. Replay and Continue must leave 65. At the bottle decision the collection option is on the bottom. Check Plastic in water versus Bottles collected. Check Clear drain versus Blocked drain and Dirty water versus Tank collected on the final two decisions.

ReviewProbe.py passed 10 simulated predictions with switching, stale input and double Go, 55 comparison and 15 replay paths. SaveProbe, PhoneUI, Space and the no-argument StrideTest including StoryTest passed. These are isolated checks. Measure tap-to-preview under 0.3 seconds, Arabic fit, touch accuracy and comprehension on device. No Unity, APK or device acceptance yet. Next planned batch is the phone visual review in item 7.
