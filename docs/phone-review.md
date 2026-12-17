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
