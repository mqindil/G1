# Resume Our Growing Street

## 15 December 2026 • M5 • Packing and equipment • from 16543d4

Added a silent lunchbox demonstration at the stall and visual portion prompts. Added a timed pack exchange, paused lessons on focus loss, and aligned the radar target and indoor footprints with the world. Run LunchDemo, try both portions, switch tools by bag and belt while moving, interrupt a recap, check map return and resume an older save. The owner handles Unity uploads manually.

## 15 December 2026 • M4 • Shared home • from 81fa20a

Retained the two-storey villa and garden. Added a kitchen, dining area, side glazing, pendant, warm plaster, coping and trailing balcony blooms. Adjusted lobby sun and camera. Inspect LobbyPlay, LobbyProfile, LobbyBack and Kitchen. Walk past the stool and return upstairs at night. Compare indoor camera clearance and GPU time. The owner handles Unity uploads manually.

## 15 December 2026 • M3 • Hamza • from 970b286

Remodelled the eyes, eyelids, brows, smile, hair, hoodie and undershirt, cargo pockets, hand, shoes and pack straps. Updated idle, stair pace, crouch and can support. Check LobbyPlay and a moving third-person camera, then test stair pivots, crouch and both hands on the can. Profile skinning cost on Android. The owner handles Unity uploads manually.

## 15 December 2026 • M2 • Visual practice • from a7c190b

Removed the teaching wrist and family advice. The shared lesson cursor now pauses, replays and recaps objects. Added a protective kit, bean sowing, growth over two mornings and basket collection with independent practice. Open CleaningDemo, PumpDemo, PlantingDemo, WasteDemo, BeanDemo and HarvestDemo. Check each result and compare the live bed before and after Start Task. The owner handles Unity uploads manually.

## 15 December 2026 • M1 • Lobby • from 0846e99

Five straight cards, highlighted selection, arrow browsing, repeat tap and explicit actions. The district fills the preview, inventory rotates a physical item, and full screens retain Back. Added a local challenge ready screen. Inspect LobbyMap and LobbyInventory at 4:3, 16:9 and 20:9. Check tool clearance and Back, then the numbered teaching scenes. The owner handles Unity uploads manually.

The development branch is [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration). Open it explicitly. The default branch still describes Android 10. This project is a Unity game. No separate web game or external chat is required.

1. Read [project state](PROJECT_STATE.md), [agent instructions](AGENTS.md) and [next steps](NEXT_STEPS.md). Inspect the last commits, including any made after this file. Read [the complete brief](MASTER_PROMPT.md) before changing scope.
2. Use the branch checkout in [build guide](BUILD_GUIDE.md). Run the recovery checks and verify the checked-out tree against the remote before editing. Never reset another developer's work. A read-only clone works across accounts. Pushing needs an authorized GitHub writer. Unity Dashboard access is an independent organization grant. Use your own session, no handoff of credentials.
3. Open [Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) before any new request. It succeeded from f46a9ad and predates the adventure update. Use it only as the comparison build. Check history, source and included minutes before any authorized request. Do not repeat a queued or running build. Earlier Android 11 was built from ccf75b0 and predates the new story. Return to it with a fresh checkout of snapshot/android-11-ccf75b0, preserving the development branch.
4. Follow [issues](KNOWN_ISSUES.md), [tests](TEST_REPORT.md), [roadmap](ROADMAP.md), [design](GAME_DESIGN.md), [architecture](ARCHITECTURE.md), [decisions](DECISIONS.md) and [changes](CHANGELOG.md). Prefer closing the first reproducible blocker. Record source SHA and verification type for any claim.
5. For each milestone, change the relevant systems and records together. Run tests, push a fast-forward, fetch, compare trees and inspect the remote files. Only then report a saved milestone. No paid usage or automatic merge. Keep user reports in concise Egyptian Arabic.

## Adventure update • 14 December 2026

Fetch the live feature branch. The last checked gameplay revision is [68b1041](https://github.com/mqindil/G1/commit/68b1041be9ea1e8d9b4abbbfa46cd86b5ec870a7), tree `223a5c59e6ed782c162d116888e1e7531230c5f5`. This handover commit changes records only. Use `git log -1 --format=%H -- GrowingStreetUnity` to resolve the latest project change after fetching.

| Revision | Scope |
| --- | --- |
| 6e7e16d | Live five-card lobby, rotate, preview and confirm |
| 608fa0b | Upstairs bedroom, 17 stairs, hall, route and world marker |
| 1ac7888 | Hamza mesh on original rig, planted idle, wrist correction and home finishes |
| 24f753e | Four replayable lessons with 17 in-engine steps |
| 6b0c46f | Development inspection entries, isolated preferences, indoor radar and gesture checks |
| 68b1041 | Bare-soil strip, wild grass, mounted nursery tool and clearance checks |

**Next action** — Open GrowingStreetUnity in Unity 6000.0.58f2, choose Growing Street → Inspect Courtyard → LobbyPlay and capture the Game view. Follow the remaining 18 entries in [BUILD_GUIDE.md](BUILD_GUIDE.md). Start with five previews, return state, feet and safe areas. Continue through the bedroom, stairs, changing destinations, lessons and carried-item recovery. Test touch and persistent saves on a separate Android profile. The latest game code has no Unity or device acceptance. Android 12 predates these changes.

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
