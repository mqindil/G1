# MS-01 — read-only baseline audit

Date: 2026-12-29. Repository: `mqindil/G1` (public at inspection).
Baseline: `feature/maadi-restoration` at `cee0158fc052a02f033a9d3f21c1a40628a273e0`.
Default branch: `main` (observed prefix `ae2c2c2f`). The active gameplay branch is explicitly the source of truth for this audit, not main. V4, Appendix A and the execution prompt are copied byte-for-byte from the owner's files.

## Source inspection

- Project root: `GrowingStreetUnity/`; Unity `6000.0.58f2`. No upgrade.
- `ProjectSettings/`: only `ProjectVersion.txt` and `EditorBuildSettings.asset` are tracked. Other generated project settings, including GraphicsSettings, QualitySettings, and ProjectSettings.asset, are absent. Do not manufacture defaults or alter identifiers before running the pinned editor.
- `Packages/manifest.json`: URP 17.0.4, Cinemachine 3.1.5, Timeline 1.8.10, Recorder 5.1.3; audio, IMGUI, physics and Android JNI modules 1.0.0. No direct uGUI, test-framework or RTLTMPro declaration.
- Single enabled scene: `Assets/Scenes/Courtyard.unity`; most world/game geometry and behavior are assembled by runtime C# (51 runtime script files). `Assets/Scripts/StreetInterface.cs` uses IMGUI; additional screen partials implement the existing UI. Arabic labels use a generated PNG atlas (`ArtSource/story_labels.py`); no production UI migration during MS-01.
- `Assets/Editor/StreetRenderSetup.cs` generates URP settings and assets on import. URP assets are not checked in. `Assets/Editor/StreetInspectionWindow.cs` / runtime `StreetInspection.cs` provide existing inspection scenarios; not proof of rendered gameplay.
- `Assets/Scripts/GardenGame.cs` sets 30 FPS for Android and 60 elsewhere. Appendix/main-branch observation of 60 FPS is not the Android behavior on this baseline.
- Existing `StreetEditor.BuildPhone` is guarded for pinned editor/Android and has an isolated diagnostics export; do not change production package identifiers or use it to overwrite owner saves.
- No checked-in workflows or Unity test assemblies on the base; existing Python and .NET-oriented offline checks under `ArtSource/Checks/`, including PhoneUI, SaveProbe, ReviewProbe, Space, WebReceiptTest. Blender generators include family, portraits, maadi_blocks, boulevard, market, locomotion, weather, pottery.
- No obvious committed signing/license/key filenames identified in inventory. This is a presence-only filename check, not a full secret-scanning guarantee; never include credentials or licenses in artifacts.

## Existing PlayerPrefs contract

| Keys | Source |
|---|---|
| `street.maadi.v1`, `street.maadi.v1.previous` | StoryJourney.cs (validated JSON, queued backup, fallback); StreetInspection.cs (isolated inspection) |
| `street.language`, `street.schoolGrade` | AdventureScreens.cs; GardenGuide.cs; StreetInspection.cs |
| `bed0`, `bed1`, `bed2`, `water`, `seeds`, `day`, `harvest` | GardenGame.cs; AdventureScreens.cs; MaadiLobby.cs |
| `street.completedStages` | AdventureScreens.cs, GardenGame.cs, StoryJourney.cs |
| `street.gps` | AdventureScreens.cs, StreetGuidance.cs |
| `street.plantObservations` | MaadiLobby.cs, StreetInterface.cs |
| `street.watchLunch` | MarketTrip.cs |
| `street.watchBeanPlant`, `street.watchBeanHarvest` | BedLessons.cs, GardenGame.cs |

The actual language/grade keys already exist; `street.maadiLanguage` in the appendix is not an active key on this branch. Preserve all keys and validation behavior.

## Tooling / evidence

- Repository connector reports write access; branch creation confirmed. Actions run list accessible, no earlier runs at inspection. Secret interface is not accessible via the connector; browser is signed out. Check secret presence via a restricted workflow (no checkout, no secret values in the job environment or logs, no Unity or build). If either secret is absent or access is denied, stop and report.
- Unity editor and .NET absent locally; Blender 4.3.2 available locally. No assertion of Unity runtime, CI Blender, MCP, WebGL, Arabic TMP or Android success.
- Candidate GameCI actions checked: `game-ci/unity-test-runner@v4`, `game-ci/unity-builder@v6`, CLI `v0.1.86`. Exact container digest, activation and rendering support unverified. No Unity license files or credentials requested from the owner in chat. Do not disable account protections.
- Local PhoneUI probe passed (462 atlas cells, 269 labels, twelve stations, five landscape projections); WebReceiptTest passed fixture checks, not an actual player build. These are offline checks only.
- GATE-01 is blocked pending real CI proof; live Unity MCP N/A for the free route. No MS-02 or content changes. The final gate needs recognizable actual Courtyard screenshots with graphics-device info, CI Blender image, isolated Arabic TMP proof, test results, APK and owner phone acceptance.

