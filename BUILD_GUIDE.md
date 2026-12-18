# Restore and build

## Phone diagnostics · 17 December 2026

The owner only needs a phone. A trusted collaborator with an activated local Unity 6000.0.58f2 installation and Android Build Support, SDK, NDK and OpenJDK builds the APK. No Unity Cloud, paid service, public runner registration, credentials or automated builds. Do not silently upgrade to the 6000.7 editor reported by an older APK.

1. Use the clean branch clone below. Check the reviewed SHA and run the following from the repository root using Python 3.9+ and the actual Unity executable path. The first command is an export dry run.

```sh
python3 GrowingStreetUnity/ArtSource/Checks/BuildPhone.py "/path/to/Unity" --check
python3 GrowingStreetUnity/ArtSource/Checks/BuildPhone.py "/path/to/Unity"
```

2. The script exports the tracked project to a temporary directory. StreetEditor.BuildPhone uses the existing Courtyard entry and URP setup, legacy input, IL2CPP ARM64 + ARMv7, BuildOptions.Development, a separate com.mqindil.ourgrowingstreet.diagnostics ID and debug signing. Build version includes the commit prefix. Do not use the normal APK menu. A clean import still needs Unity package access. Missing modules, disabled legacy input, Editor mismatch, split or damaged outputs must be resolved on the host.
3. After success check GrowingStreetUnity/Builds/<revision prefix>/ for the APK and SHA-256. Keep Editor.log private. Transfer just the APK and checksum privately to the owner. Use the same host/debug key for updates. Never ask the owner to uninstall the original app. See [phone review](docs/phone-review.md). This tool does not connect or provision a machine.

## Archived plastic preview • base 2a647521d

For the plastic film only, use the local preview/capture path in [docs/plastic-film-preview.md](docs/plastic-film-preview.md). No builds required. The Recorder dependencies are pinned but must be resolved and compiled by Unity; no cloud builds.

## Source

Use Git and an authorized account for writes. A fresh working directory avoids clobbering local changes.

```sh
git clone --branch feature/maadi-restoration https://github.com/mqindil/G1.git
cd G1
git status --short --branch
git log -10 --oneline
git fetch origin feature/maadi-restoration
git diff --exit-code HEAD FETCH_HEAD
git rev-parse HEAD HEAD^{tree}
```

Read HANDOVER.md, PROJECT_STATE.md, KNOWN_ISSUES.md and TEST_REPORT.md. Compare the live remote head with the tested source. To inspect the old packaged baseline run `git worktree add --detach ../G1-android11 origin/snapshot/android-11-ccf75b0`. If LFS is later enabled, install Git LFS, run git lfs pull and git lfs fsck before opening Unity.

## Standalone checks

Use Python 3, .NET SDK 8 and a POSIX shell. Pass the same temporary survey to both steps to exercise the actual patio solver. From the repo root run the following.

```sh
cd GrowingStreetUnity
python3 ArtSource/Checks/Recovery.py
routes="$(mktemp)"
python3 ArtSource/Checks/Space.py --routes "$routes"
dotnet build ArtSource/RuntimeCheck/Runtime.csproj
dotnet build ArtSource/RuntimeCheck/Runtime.csproj --no-restore -p:DefineConstants=UNITY_WEBGL
dotnet build ArtSource/RuntimeCheck/Runtime.csproj --no-restore -p:DefineConstants=DEVELOPMENT_BUILD
dotnet run --project ArtSource/Checks/StrideTest.csproj -- Assets/Resources/Maadi "$routes"
rm "$routes"
cd ..
git diff --check
```

The optional RuntimeCheck project needs NuGet access for the first restore of UnityEngine.Modules 2021.3.33. These compile-time references stay outside Assets and cannot replace Unity 6 player verification. The console project includes StoryTest, Stride, StrideSamples, GardenReach, PatioRoute, Restoration and LunchRound. It checks pure logic and geometry. For the shipped runtime and editor scripts also use the Unity Console and both target builds. The independent checks cannot execute the Unity player.

## Unity

1. Install the editor version in ProjectSettings/ProjectVersion.txt via Unity Hub with Android Build Support including SDK, NDK and OpenJDK and the Web Build Support module. Open GrowingStreetUnity. Let Package Manager resolve Packages/manifest.json. Work on a separate branch if Unity proposes a version migration. Keep the old snapshot.
2. Wait for import and inspect Console for the first error. Select Growing Street → Configure URP if the generated material or pipeline is missing. Verify the assigned renderer and URP asset, scene list, landscape orientation and legacy Input compatibility. Select Growing Street → Open Courtyard. Press Play. Most geometry is created at runtime.
3. Use WASD or arrows, Shift to run, right mouse drag to look, E to act and I for the bag. Test touches and safe area on the actual target too. Use separate test profiles. Run the acceptance cases in NEXT_STEPS.md and TEST_REPORT.md.
4. Android local export uses Growing Street → Build Android APK. Choose an output outside the source tree. Inspect app ID, version code, permissions and signing before installing. Android 11 used com.mqindil.ourgrowingstreet. Updates must match package and signing identity. Keep signing credentials in the authorized build environment. Do not erase a player's data to install an incompatible build.
5. For WebGL select Growing Street → Build WebGL Preview and choose an empty external folder. Serve that folder with `python3 -m http.server 8000 --bind 127.0.0.1`. Open http://127.0.0.1:8000/ and verify network loads, shader compilation, input, resizing and save reload. For a handoff zip the output contents with index.html and Build at the archive root. Do not commit exports or publish without authorization.

## Unity Build Automation

The owner handles any upload or build manually for this update. The historical workflow below is for reference only.

Use the authorized Growing Street organization. Inspect [history](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/history) and [included minutes](https://cloud.unity.com/organizations/11270747576388/settings/usage). Check for a queued or completed copy of the same candidate. Confirm the cache and sufficient free allowance. Never upgrade a plan or enable paid overage without explicit approval.

Choose Build → Default Android only → Overrides → feature/maadi-restoration. Pin the tested commit when available. Use the cached Build action once. Keep the saved target on its original branch. Verify the run number and actual source in the new run's Source section. Check Logs on failure. Resolve the first actionable error. Record status, size, identity, revision and device results separately. Link the dashboard build page without storing temporary download tokens.

## Persistence

Stage only intentional files plus their metadata. Check the staged diff, run tests and record verification limits. Push a fast-forward to the development branch. Fetch it again and compare HEAD and FETCH_HEAD and their tree IDs. On a concurrent change reconcile the new work first. Never force-push or commit session data. Record the tested revision even if later documentation moves the branch.


## Inspect one scenario

Use Unity 6000.0.58f2 with a visible Game view. Choose Growing Street → Inspect Courtyard, select one entry and optionally a lesson step, then Inspect in Play Mode. End Play Mode between entries. In a desktop development player the equivalent arguments are `-streetInspect PlantingDemo -streetStep 5`. Steps are one-based. Release players omit this path. Use a real graphics context. Headless batch mode cannot validate the end-of-frame readback.

| Entry | Check |
| --- | --- |
| RiverRecovery | Open the water choice and follow live stick input from the observer through the gate and both pavements. Check Dump, retry, then the isolated adult request and planting preview. The probe sets poses for the later correct actions |
| NileWalk | Start from the saved river choice at the garden. Require the west gate, two curbs, a free zebra and an anchored marker. Wait at the quay without activating Dump |
| NearCurb, FarCurb | Compare sidewalk width, traffic, crossing, sightlines and horizon at eye height. Continue on foot in both directions |
| ReviewResume | Interrupt a live comparison, return through the lobby, simulate two pauses and discard both RenderTextures each time. Confirm refreshed choices, one Continue and access to planting. Also suspend and kill a separate device run |
| ReviewTouch | Start here. Restore pending pump review. Inject overlapping taps on Replay and Continue. Expect one release each, the control lock cleared and PlantKit preview accessible with six deposits and a full tank |
| RetryToPlant | Confirm at the river lookout, check rollback, then request Grandpa and use the observer point. Only the voluntary replay may repeat the film |
| FigPractice | Run actual work actions at each test pose from Dig through Irrigate. Check the saved step after each action. At dusk expect moist earth, a guarded young fig and no early points |
| MapReturn | Tap Map once, tap again, then Back. Check the actual full viewport and the restored preview with identical story data |
| MeetOmar, MeetGrandma, MeetGrandpa | Look at face, shoulders and feet. Names and arrows must stay clear of the actor |
| GrandparentsBalcony, GateRoute, NileRoute, SleepRoute | Inspect railing, pedestrian crossing, safe deck and path up to the bed. Walk the routes in both directions in normal play |
| PumpTransit | Observe the moving trolley before the hose connects. Compare the docked sequence in PumpRun. Check the wheel path and both grips |
| PatioSide, PatioFront | Record the same continuous approach and reversal beside the western bean bed from the side and front. Compare with PatioRun from behind. Each rejects a raised capsule and logs knee, ankle, grounding and timing |
| StairRun, PatioRun | Live controller input with real frame timing. Inspect both CSV files under StreetChecks. Compare ankle and knee movement, planted state, support, hip height, grounding and frame duration. PatioRun approaches the planter rim, then reverses |
| GripView, GrabberView, CanView, FigView | First-person trowel, grabber, can and young fig. Turn against a wall, toggle views and repeat each action |
| FirstWalk | In a fresh profile, idle for five frames, walk at least 18 cm with the live controller, open the bag, reload the temporary save and check the destination prompt. Verify the arrow before pressing Next |
| FinalReview | Reopen the last comparison at 110 points. An already seen water film must play only on Replay. Confirm completion after Continue |
| Onboarding, BrothersBalcony, GrandparentsRoom | Walk through movement and bag prompts, the landing and balcony routes. Check the amber pin, optional trail and family introductions |
| PumpChoice, AdultRoute, PumpRun | Compare neutral card stills, approach Grandpa and verify adult arrival before operation. PumpRun advances to the actual review assertion |
| DisposalCards, FirstDelivery, RetryDelivery, WaterRetry, PendingReview | Inspect both cards, correct-first comparison, restored objects after incorrect routes, saved points and the interrupted review |
| AirFilm, BottleFilm, DrainFilm, ClinicFilm | Capture the temporary scene. Continue through playback and verify the final checkpoint equality log |
| FullMap, FullInventory, LocalReady | Confirm no lobby cards and Back restores the original selection |
| LunchDemo | Steps 1–3. Count, pack, reopen. Check both portion puzzles still require a choice. |
| BeanDemo, HarvestDemo | Steps 1–6 or 1–3. Pause, resume, replay, go back and watch the final summary. Start Task must preserve the bed, stock and scores |
| LobbyPlay, LobbyMap, LobbyInventory, LobbyProgress, LobbyChallenge | Test a swipe, a cancelled drag, either arrow and a repeat tap on every card. Check district zoom, inventory orbit, journal, local ready and Back. Confirm no bottom strip in full views. |
| LobbyProfile, LobbyBack | Check the side seam, swept fringe, hood, pack and shoe contact |
| Bedroom, Staircase, Hall, Kitchen, Arrival | Door anchor with player offsets and camera turns, landing turns, furniture, route and camera clearance |
| CleaningDemo 1–8, PumpDemo 1–4, PlantingDemo 1–6, WasteDemo 1–4 | Gloves, paper, bottle and wrapper with matching trays, supervised pump, young fig, clean tap and shutoff, unrelated examples |
| Cleaning, Sorting, Dig, Fill, Water | Grabber, retry, trowel, clean source and measured dose |
| Resume | Advance to a carried bottle, reject an invalid primary, read the previous task, restore the good primary and re-enter |

Named runs start with isolated in-memory preferences. A fixture holds input until its camera settles. Except for the live motion probes, the first capture uses a 60 Hz simulation step, 45 settling frames and 58% of a selected lesson step (93% for results). F8 logs another sample and captures the current view after control returns. The Console reports scene, task, mission, position, target, marker, camera, pose, tool, checkpoint, frame interval and allocated memory. Editor logs add draw and triangle counts. Fixed-step timing is unsuitable for benchmarking. Profile a normal run separately.

Find the uncompressed TGA under the logged Application.persistentDataPath/StreetChecks directory. Compare at matching resolutions and aspect ratios. No export is uploaded. Verify force-close and persistence separately on a disposable device profile. The Resume scenario exercises the serializer and state loader in memory only.

## Web provenance

Only an authorized host with licensed 6000.0.58f2 and Web Build Support can make the candidate. No cloud jobs. Fetch the feature branch and check that its remote HEAD matches the signed-off source. From GrowingStreetUnity run `python ArtSource/Checks/BuildPhone.py Unity --web --check` to validate the clean export without Unity. Substitute the absolute editor path for Unity and omit --check only to build. Each attempt uses a fresh output. Keep Editor.log private. Reject failed runs, including a ZIP left behind by failed verification. The menu is for local previews only.

Check `python ArtSource/Checks/WebReceipt.py path/to/archive.zip FULL_SHA`. The ZIP root contains index.html, Build and street-build.json. Publish its entire contents together on the existing HTTPS origin and path to preserve browser storage. Revalidate index and manifest on every request, serve wasm as application/wasm, avoid stale service workers. Repeat the check with `--url https://host/path/` against the public directory to compare every byte. Check the globe footer for web. plus the first twelve SHA characters in a fresh session and a returning one. Do not wipe existing player data. Direct HTTP verification cannot detect a browser's cached response.
