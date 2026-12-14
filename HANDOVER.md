# Resume Our Growing Street

The development branch is [feature/maadi-restoration](https://github.com/mqindil/G1/tree/feature/maadi-restoration). Open it explicitly. The default branch still describes Android 10. This project is a Unity game. No separate web game or external chat is required.

1. Read [project state](PROJECT_STATE.md), [agent instructions](AGENTS.md) and [next steps](NEXT_STEPS.md). Inspect the last commits, including any made after this file. Read [the complete brief](MASTER_PROMPT.md) before changing scope.
2. Use the branch checkout in [build guide](BUILD_GUIDE.md). Run the recovery checks and verify the checked-out tree against the remote before editing. Never reset another developer's work. A read-only clone works across accounts. Pushing needs an authorized GitHub writer. Unity Dashboard access is an independent organization grant. Use your own session, no handoff of credentials.
3. Open [Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) before any new request. Already submitted once for f46a9ad on the feature branch. Inspect its current status and resolved revision. On failure read the first error in Logs. On success verify the package on Android using NEXT_STEPS. Do not repeat a queued build. Earlier Android 11 was built from ccf75b0 and predates the new story. Return to it with a fresh checkout of snapshot/android-11-ccf75b0, preserving the development branch.
4. Follow [issues](KNOWN_ISSUES.md), [tests](TEST_REPORT.md), [roadmap](ROADMAP.md), [design](GAME_DESIGN.md), [architecture](ARCHITECTURE.md), [decisions](DECISIONS.md) and [changes](CHANGELOG.md). Prefer closing the first reproducible blocker. Record source SHA and verification type for any claim.
5. For each milestone, change the relevant systems and records together. Run tests, push a fast-forward, fetch, compare trees and inspect the remote files. Only then report a saved milestone. No paid usage or automatic merge. Keep user reports in concise Egyptian Arabic.

## Where to start debugging

- No lobby or launch failure → scene name Courtyard, GardenGame.Launch, resources, Editor/StreetRenderSetup.
- Stuck task → StoryJourney.Goal, AtGoal, StoryUpdate, StoryAction, StoryGarden.GardenStory then Restoration.Advance. Compare controls and post-animation checkpoint. Preserve current v1 saves.
- Wrong pin → PatioRoute, StoryHud, actual collider bounds. Compare the 25 cm survey in ArtSource/Checks/Space.py.
- Missing text → source dictionary in ArtSource/story_labels.py, StoryArabic.cs, StoryAR.png, StreetInterface.StoryLabel. Regenerate both outputs together.
- Wrong stage → AdventureScreens.StreetProgress, MarketTrip.ContinueStory, DistrictMap.MapAction, MaadiLobby and the legacy stage key. Test with a clean profile and a profile with harvest history. Never clear the user's data.

Before opening Unity, run python3 GrowingStreetUnity/ArtSource/Checks/Recovery.py in a Git checkout. This checks tracked files including legacy metadata, without importing the game.

Regression cases added after 345bf11. Keep one parcel in hand and change tools. Reopen a previously recovered save twice. Verify the route pin from inside the room and the week watering grip. Use ArtSource/RuntimeCheck for repeatable external script checks.

LaterVisit in StoryJourney and ShowResults in RecoveryYard link later harvest and lunch progress to visible results. Do not infer either flag from older completedStages values. Check a legacy profile visiting the lunch stall first.

Last independently restored play source is [f46a9ad](https://github.com/mqindil/G1/commit/f46a9adf6a1af242f84d1604f590de4299e951df). For a precise comparison use git diff f46a9ad HEAD -- GrowingStreetUnity. Check for documentation-only commits after this test.

## Cross-account recovery checkpoint, 14 December 2026

The tested branch revision was `da6ea7312d29dc5dcff86d68a16428a4dd00ee84`. This checkpoint records documentation only. The [verification ledger](TEST_REPORT.md) has the exact results, source coverage and pending player checks.

Git and Git LFS, Bash, Python, .NET SDK 8.0.408, Blender 4.3.2 and Chromium were available for this recovery. Image and texture generation was available and unused. GitHub confirmed push permission. No Unity Editor or batch mode, Android test device or WebGL export was available. The project still specifies Unity 6000.0.58f2 and URP 17.0.4. The only committed scene is Courtyard, with runtime-generated geometry and assets already in Git. No prefab pack or external asset download is required by the source.

[Android #12](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/buildtargets/default-android/builds/12) succeeded from `f46a9adf6a1af242f84d1604f590de4299e951df`. The next action is to verify the artifact signing and run the phone acceptance sequence in NEXT_STEPS.md. Keep the Android #11 rollback available.

## Adventure update

Base 24f753e. Open Growing Street → Inspect Courtyard in Unity 6000.0.58f2 and run LobbyPlay, then all entries in BUILD_GUIDE.md. Android 12 is historical. No new build requested.
