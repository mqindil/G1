# MS-01 REPORT · زرعة

Branch / PR: [feature/zar3a-ms01](https://github.com/mqindil/G1/pull/1) → feature/maadi-restoration (draft). Starting revision for this stage: f2801bf359aa833c914cb65ec4c56515a8931a74. Original game tree: cee0158.

## 1. Repository audit

[Full source audit, existing saves, packages and scenes](ms-01-baseline.md). The real game is GrowingStreetUnity, with one Courtyard scene. The current UI uses IMGUI and PNG atlases. The Android frame target is 30; measured Android performance remains unknown. Earlier design notes describe a different baseline.

## 2. Environment

[Unity Personal activation and return](https://github.com/mqindil/G1/actions/runs/52435880772) succeeded using repository secrets. Neither value was read or committed. GitHub-hosted Linux and GameCI CLI v0.1.86; unity-test-runner v4 pinned at bc6f9fd0 and unity-builder v6 at 0f5bb589. Unity 6000.0.58f2, Mesa llvmpipe, OpenGL Core 4.5. This is software rendering; timings do not predict a phone's FPS. Live Unity MCP is N/A for the free path.

## 3. Workflows and runs

- [Initial project tests](https://github.com/mqindil/G1/actions/runs/52436935842) identified the missing ImageConversion reference in the capture assembly. Blender 5.0.1 CPU rendering passed.
- [Second test](https://github.com/mqindil/G1/actions/runs/52437469720) passed EditMode and exposed a MissingComponentException in CourtyardArt.BakeBlocks during PlayMode. The Editor returned a missing Collider placeholder on Pier base.
- [Third test](https://github.com/mqindil/G1/actions/runs/52438247934) produced garden and close frames and exposed an unresolved LerpWhiteTo in the Family shadow pass.
- [Arabic test](https://github.com/mqindil/G1/actions/runs/52437371501) passed PlayMode. The generic scene threshold incorrectly rejected a flat background. [Recheck](https://github.com/mqindil/G1/actions/runs/52437849682) passed with separate bounds and ink checks per line. Both PNGs had identical SHA-256. Verified the connected Arabic text, the order of 12 and the English line visually. RTLTMPro f480419b, Noto Kufi Arabic from google/fonts d50d12f1, uGUI 2.0.0 in an isolated scene only.
- [Editor test success](https://github.com/mqindil/G1/actions/runs/52439562926) at 8c9b6c8. One EditMode and one PlayMode test passed. Five Courtyard profiles loaded for 50 frames each. The result applies to the instrumented copy below.
- [Standalone Linux success](https://github.com/mqindil/G1/actions/runs/52477211578) at ff67db7. Nine isolated scenarios with IMGUI under Xvfb, OpenGL 4.6 Mesa llvmpipe. No simulated touch sequence or end-to-end playthrough.
- [Android success](https://github.com/mqindil/G1/actions/runs/52440520378) at b9497843dba8afc65168dff23c935b934e51e703. Debug diagnostic APK, existing separate ID. The receipt lists Courtyard, Family.shader and both Arabic atlases. The downloaded APK passed archive and SHA-256 checks.
- Images used by GameCI were unityci/editor:ubuntu-6000.0.58f2-linux-il2cpp-3 and unityci/editor:ubuntu-6000.0.58f2-android-3. Both required secrets were present. License log excerpt — Successfully returned the entitlement license.
- [Reviewed evidence publication](https://github.com/mqindil/G1/actions/runs/52485592063). PR validation is restricted to checks without credentials. Builds use branch-specific path filters or manual dispatch.

## 4. Evidence

[APK and receipt](https://github.com/mqindil/G1/actions/runs/52440520378/artifacts/18111352597) · [Unity XML and camera frames](https://github.com/mqindil/G1/actions/runs/52439562926/artifacts/18110871198) · [Player frames](https://github.com/mqindil/G1/actions/runs/52477211578/artifacts/18126044313). Actions downloads expire. Images below stay in Git.

APK 65,524,455 bytes · SHA-256 `a60f2bd0138c3f5040901c31ecb907eed52b67c8aae3dd86cceff53f84b8d7d0`.

### صور فعلية من نسخة Linux بالواجهة

شاشة البداية ظهرت في حساب تجريبي جديد. الخريطة بتعرض ١٢ محطة. اللقطات متاخدة من حالات اختبار منفصلة، وآخر صورة بتوضح بداية الطريق للنيل من الحديقة.

![ArabicProfile](../ci-evidence/52477211578/ArabicProfile.png)

![FirstProfile](../ci-evidence/52477211578/FirstProfile.png)

![LobbyPlay](../ci-evidence/52477211578/LobbyPlay.png)

![Arrival](../ci-evidence/52477211578/Arrival.png)

![Bedroom](../ci-evidence/52477211578/Bedroom.png)

![Hall](../ci-evidence/52477211578/Hall.png)

![FullMap](../ci-evidence/52477211578/FullMap.png)

![MeetOmar](../ci-evidence/52477211578/MeetOmar.png)

![NileWalk](../ci-evidence/52477211578/NileWalk.png)

[Measurements](../ci-evidence/52477211578/metrics.txt)

### Unity camera without IMGUI

![Arrival](../ci-evidence/52439562926/Arrival.png)

![Close](../ci-evidence/52439562926/Close.png)

![Bedroom](../ci-evidence/52439562926/Bedroom.png)

![LobbyPlay](../ci-evidence/52439562926/LobbyPlay.png)

![FullMap](../ci-evidence/52439562926/FullMap.png)

[Measurements](../ci-evidence/52439562926/metrics.txt)

### Isolated Arabic and English TMP

![RTL](../ci-evidence/52437849682/RTL.png)

[Measurements](../ci-evidence/52437849682/metrics.txt)

### Blender Cycles CPU

![cube](../ci-evidence/52436935842/cube.png)

[Measurements](../ci-evidence/52436935842/metrics.txt)

All 16 published PNGs matched the downloaded output byte for byte at e92a534. Unity camera captures had 0% near-black pixels. Player captures had at most 0.003%. Blender had 0%. The TMP canvas had 7,652 Arabic and 5,581 English ink pixels.

## 5. GATE-01

| # | Check | Status | Evidence |
|---|---|---|---|
|1|License|PASS|52435880772 and license return|
|2|Tests|PASS|52439562926, CI copy only|
|3|Android|PASS|52440520378|
|4|Unity preview|PASS|[Renderer](../ci-evidence/52439562926/device.txt), gallery|
|5|Blender|PASS|52436935842 Blender job, cube only|
|6|TMP|PASS|52437849682, isolated|
|7|Compilation and unhandled exceptions|PASS|Final Editor tests, player and Android build logs in tested scope|
|8|Phone|PASS|Owner confirmed “شغالة اللي بعده” after receiving the APK link and requested progression.|
|9|Scope|PASS|No tracked GrowingStreetUnity differences against f2801bf|
|10|Secrets|PASS|Scoped secrets, restricted outputs, no credential files observed|

Live MCP is N/A on the free route. GATE-01 accepted after owner phone confirmation. The PR stays unmerged.

## 6. Files changed

[Complete paths and diff](https://github.com/mqindil/G1/pull/1/files). Under .github/workflows, zar3a-courtyard, zar3a-rtl, zar3a-player, zar3a-android and zar3a-evidence run the checks and preserve previews. ci/ms01 contains test assemblies, camera checks, temporary guard, CPU render and metrics. ci/player provides standalone capture. ci/rtl stages the isolated canvas. ci/android verifies the APK and receipt. ci-evidence contains reviewed outputs. AGENTS, PROJECT_STATUS and this report record the results. No generated settings or optional runtime JSON added.

## 7. Remaining decisions and visual findings

- Launch confirmed for the diagnostic build. Further phone checks remain useful. On a new profile select Arabic, a grade, then Play. Inspect garden, map and stairs. Report crashes, clipped labels or freezes with the screen name. Keep existing saves.
- Keep the existing project. The lobby, home, garden and map render. The ground path and floating arrow can suggest different targets at the bins. In the bedroom the route disappears behind the foreground bed. The garden puddle reads as a flat patch, the disc under the tree is exposed and fine foliage edges shimmer-prone. The map crowds several markers around the house. Review these in a separately approved visual pass. No riverbank close-up, WebGL, device FPS or full campaign verification here.
- A production correction needs separate review. In the disposable Editor, Linux and final Android copies only, ci/ms01/editor-guard.py guards a missing collider in CourtyardArt.BakeBlocks and imports CommonMaterial.hlsl before Shadows.hlsl in Family.shader. The unmodified source still has the original risks. Test staging adds ImageConversion for PNG capture. No production UI migration.

## 8. Recovery and limits

- [Editor retry](https://github.com/mqindil/G1/actions/runs/52438914156) rejected normal device messages. Kept automatic Unity error handling and removed the extra check that rejected informational logs.
- [First standalone](https://github.com/mqindil/G1/actions/runs/52437184865) produced no frames. End-of-frame capture in a background-enabled player [produced UI images](https://github.com/mqindil/G1/actions/runs/52439677807) but exposed an FMOD output error. Added a virtual PulseAudio sink and explicit error check. The overlay disappeared in the final nine frames. Audible output on the phone remains unverified.
- [First APK](https://github.com/mqindil/G1/actions/runs/52437905967) built but failed to write its checksum in a root-owned directory. Rebuilt to publish verified copies from a runner-owned directory. No black-frame fallback needed.

## 9. Scope confirmation

No committed changes to the game tree, map, characters, stations, art, UI, gameplay, movement, saves, identifiers or signing. No paid services, trials or secrets committed. Visual evidence is diagnostic and carries no automatic approval.
