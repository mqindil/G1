# Restore and build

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

Use Python 3 and .NET SDK 8. From the repo root run the following.

```sh
cd GrowingStreetUnity
python3 ArtSource/Checks/Recovery.py
python3 ArtSource/Checks/Space.py
dotnet build ArtSource/RuntimeCheck/Runtime.csproj
dotnet build ArtSource/RuntimeCheck/Runtime.csproj --no-restore -p:DefineConstants=UNITY_WEBGL
dotnet run --project ArtSource/Checks/StrideTest.csproj -- Assets/Resources/Maadi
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

Use the authorized Growing Street organization. Inspect [history](https://cloud.unity.com/organizations/11270747576388/projects/f754caa4-1a05-48ec-b318-5cb525c166dc/cloud-build/history) and [included minutes](https://cloud.unity.com/organizations/11270747576388/settings/usage). Check for a queued or completed copy of the same candidate. Confirm the cache and sufficient free allowance. Never upgrade a plan or enable paid overage without explicit approval.

Choose Build → Default Android only → Overrides → feature/maadi-restoration. Pin the tested commit when available. Use the cached Build action once. Keep the saved target on its original branch. Verify the run number and actual source in the new run's Source section. Check Logs on failure. Resolve the first actionable error. Record status, size, identity, revision and device results separately. Link the dashboard build page without storing temporary download tokens.

## Persistence

Stage only intentional files plus their metadata. Check the staged diff, run tests and record verification limits. Push a fast-forward to the development branch. Fetch it again and compare HEAD and FETCH_HEAD and their tree IDs. On a concurrent change reconcile the new work first. Never force-push or commit session data. Record the tested revision even if later documentation moves the branch.
