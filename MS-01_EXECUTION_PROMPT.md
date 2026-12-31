> **ملاحظة للمستخدم (من الهاتف):**
> ده أمر تنفيذ مرحلة MS-01 بس. الصقه زي ما هو لأي وكيل برمجة شغال على المستودع `mqindil/G1`.
> قبل ما تشغّله، ضيف Secretين في GitHub: `UNITY_EMAIL` و`UNITY_PASSWORD` (حساب Unity ID بكلمة مرور، ومن غير تحقق بخطوتين). متكتبش كلمة المرور في الشات ولا في أي ملف.
> الوكيل ممنوع يبني الماب أو الشخصيات أو المحطات أو الواجهة، ولازم يرجعلك بتقرير فيه روابط الصور والبناء.
> متوافقش على الانتقال لـ MS-02 غير لما تشوف صور GATE-01 بنفسك وتثبّت الـ APK على موبايلك.

---

# MS-01 Execution Prompt — Environment setup, verification, and visual proof (GATE-01)

You are the coding agent for the kids' mobile game **«زرعة» / Zar3a** (Unity 6 URP, Android). Work only on milestone **MS-01**. Do not start MS-02 or any later milestone.

## 0. Read first, in this order
1. `AGENTS.md` (repo root), `PROJECT_STATUS.md`, `NEXT_STEPS.md`, `docs/unity-development-standards.md`.
2. `ZAR3A_V4_MASTER.md` — especially `SYS-01`, `SYS-03`, `UI-01`, `ENV-02`..`ENV-05`, `PIPE-01`, `MS-01`/`GATE-01`, `AGENT-02`, `DEC-*`.
3. `ZAR3A_V4_APPENDIX_A.md` — `APX-01`..`APX-05`. Where the appendix says "تصحيح لـ V4", the appendix wins.

If V4 or the appendix is not in the repository, look for it in the repo first; if missing, stop and report that the owner must add it (do not invent its content).

## 1. Scope
MS-01 = prove the free pipeline works and is observable, and record the baseline. It is **not** a content or gameplay milestone.

Allowed changes (keep them minimal and reviewable):
- `.github/workflows/*.yml` (new CI workflows).
- CI-only helper scripts and editor scripts used for screenshots/smoke tests, placed so they cannot affect gameplay (e.g. `GrowingStreetUnity/Assets/Editor/CI/`, `ci/`).
- An isolated test scene and test assets for the RTLTMPro/Arabic TMP smoke test (e.g. `GrowingStreetUnity/Assets/Tests/RTLSmoke/`), excluded from the shipped build scenes.
- Test assemblies (`*.asmdef`) and EditMode/PlayMode tests.
- `ci-evidence/` (screenshots and short text summaries from CI, for phone viewing).
- `ProjectSettings/` files that Unity generates and that are missing from the repo, **only if** committing them is needed for reproducible CI, and **without changing** `applicationIdentifier`, company/product identifiers, or signing settings. Record what was added.
- `AGENTS.md` (align with V4 + Appendix A, keep non-conflicting repo rules), optional thin adapters `CLAUDE.md` / `GEMINI.md` that only point to `AGENTS.md`.
- The four data files `GrowingStreetUnity/Assets/Resources/Data/{stations_manifest,world_anchors,curriculum,cutscenes}.json` **only as inert skeleton files that no existing script reads yet**. If adding them risks any behavior change, skip and report.
- `PROJECT_STATUS.md` (short status update at the end).

## 2. Hard prohibitions
- Do NOT rebuild or modify the map, world generation, characters, stations, art, lighting, camera, or movement.
- Do NOT migrate the UI from IMGUI to uGUI, and do NOT replace the existing Arabic PNG text system. The RTLTMPro check is a smoke test in an isolated scene only.
- Do NOT change gameplay, save logic, `PlayerPrefs` keys, language behavior, or `Application.targetFrameRate`.
- Do NOT change the Bundle ID / `applicationIdentifier`, package name, or save file names.
- Do NOT use paid services, paid runners, cloud servers, or trials that need a payment method.
- Do NOT commit secrets, licenses, keystores, passwords, or tokens. Do NOT print secrets in logs. Do NOT upload license files or credential logs as artifacts. Use GitHub Secrets only.
- Do NOT use `pull_request_target`.
- Do NOT force-push, rewrite history, or push directly to `main`. Work on a branch and open a Pull Request.
- Keep commits small and reviewable.

## 3. Tasks

### 3.1 Repository inspection (read-only audit)
Report, with file paths:
- Repo structure and branches; default branch commit SHA you started from.
- Unity version from `GrowingStreetUnity/ProjectSettings/ProjectVersion.txt` (expected `6000.0.58f2`; report any difference, do not upgrade).
- Which `ProjectSettings/` files exist and which are missing.
- `Packages/manifest.json` contents (URP version, whether `com.unity.ugui`, test framework, etc. are present).
- Scenes and `EditorBuildSettings`.
- Scripts list; where IMGUI is used (`OnGUI`, `GUI.*`, `GUILayout.*`), especially `StreetInterface.cs`.
- Current save system: every `PlayerPrefs` key and where it is read/written (compare with `APX-01`).
- How URP is configured (`Assets/Editor/StreetRenderSetup.cs`) and whether URP assets are committed.
- Existing CI (`.github/`), existing tests, existing Blender scripts in `ArtSource/`.
- Current `Application.targetFrameRate` value.
- Any committed secrets or signing files (report presence only, never print values).

### 3.2 Environment and tools audit
- Confirm the agent can push a branch and open a PR, and can read Actions results.
- Check whether the secrets `UNITY_EMAIL` and `UNITY_PASSWORD` exist by running a workflow that only checks "set / not set" without printing values. If they are missing, stop and report exactly what the owner must add (see Appendix `APX-03`).
- Record versions used: GameCI actions, `cliVersion`, Docker image tag, Blender version installed in CI.

### 3.3 GameCI workflows (secrets only)
Create workflows triggered by `push` to the working branch, `pull_request`, and `workflow_dispatch`:
- **License:** Unity Personal via account credentials: `UNITY_EMAIL: ${{ secrets.UNITY_EMAIL }}`, `UNITY_PASSWORD: ${{ secrets.UNITY_PASSWORD }}`. Do not require `UNITY_LICENSE`. Use `game-ci/unity-test-runner@v4` and `game-ci/unity-builder@v6`, and pin `cliVersion` (e.g. `v0.1.86`). Do not use `unity-builder@v4`.
- **Project path:** `projectPath: GrowingStreetUnity`.
- **Tests:** EditMode and PlayMode; upload test results even on failure.
- **Android build:** `targetPlatform: Android`, APK (`androidExportType: androidPackage`), debug signing only (no keystore secrets). Upload the APK as an artifact.
- **Screenshot capture:** run Unity in batchmode **without** `-nographics`, under the image's Xvfb. Use an editor/playmode method that renders the current `Courtyard` scene from its existing camera into a `RenderTexture`, saves PNG files, logs `SystemInfo.graphicsDeviceType`, `graphicsDeviceName`, `graphicsDeviceVersion`, and writes an automatic check (share of black pixels, share of the most common single color, mean luminance). Capture at least 3 views: default camera, a closer view, and the current UI as it is.
- **Blender:** install Blender in CI (free), render a lit cube with **Cycles on CPU** using `blender -b`, save PNG, run the same non-black check.
- **Artifacts:** upload screenshots, logs, test results, APK. Also copy screenshots into `ci-evidence/<run-id>/` on the working branch so the owner can open them directly in the phone browser.
- Set `permissions: contents: write` only where committing evidence is needed; otherwise read-only. Add concurrency cancellation to save minutes.
- Before uploading any artifact, make sure it does not contain license files, credential logs, or `Library/`.

### 3.4 Prove build and run
- Android APK builds successfully in CI.
- PlayMode test loads `Courtyard` and runs for a few seconds without exceptions.
- If a Linux player build is feasible for free, optionally run it under `xvfb-run` as extra proof. Not required.

### 3.5 RTLTMPro / Arabic TMP smoke test (isolated)
- In the isolated test scene only, add a uGUI Canvas with TextMeshPro.
- Try `pnarimani/RTLTMPro` pinned to a specific commit. Show Arabic text: `زرعة: شارعنا بيكبر — 12 محطة` and an English line.
- Use a free OFL Arabic font (Readex Pro or Noto Kufi Arabic) and generate a TMP font asset that includes Arabic ranges.
- Capture a screenshot in CI. Record compile errors or API incompatibilities with Unity 6 / `com.unity.ugui`.
- If RTLTMPro fails, do not migrate anything; report the exact error and whether a maintained Unity 6 fork is worth evaluating in MS-02.
- Do not add the smoke scene to the shipped scene list.

### 3.6 Failure handling
- If URP screenshots are black, apply the fallbacks in `APX-04` in order, one change at a time, and record each attempt with its log excerpt.
- If license activation fails, report the exact error class (wrong credentials, social login, 2FA/device verification, no seats) without exposing secrets.
- If blocked by missing secrets, permissions, or a required paid service: stop and report. Do not work around it.

## 4. GATE-01 checklist to report against
| # | Check | Pass condition |
|---|---|---|
| 1 | License activation | GameCI job activates Unity Personal with `UNITY_EMAIL`/`UNITY_PASSWORD`; log excerpt without secrets |
| 2 | Tests | EditMode + PlayMode jobs complete; results uploaded |
| 3 | Android build | APK built and uploaded |
| 4 | Unity visual preview | Non-black PNG from `Courtyard` with recognizable content, plus graphics device info |
| 5 | Blender preview | Non-black PNG from headless Cycles CPU render |
| 6 | Arabic/English TMP | Screenshot from isolated scene showing connected Arabic RTL and English, or exact failure |
| 7 | Logs | Zero compile errors and zero unhandled exceptions in the successful runs |
| 8 | Phone check (owner) | Owner installs the APK and opens it — mark **PENDING OWNER** |
| 9 | Scope | No changes to map, characters, stations, art, UI, gameplay, save, Bundle ID |
| 10 | Secrets | No secrets committed or printed; artifacts checked |

ENV-05 #4 (live Unity MCP) is not part of the free path; mark it **N/A (free path)**.

## 5. Report format (return exactly this structure)
```
MS-01 REPORT
Branch / PR: <link>
Start commit: <sha>    Final commit: <sha>

1. Repository audit
- Unity version:
- ProjectSettings present / missing:
- Packages:
- Scenes:
- IMGUI usage (files):
- PlayerPrefs keys (key -> files):
- URP setup:
- Existing CI / tests:
- targetFrameRate:
- Other findings / contradictions with V4:

2. Environment audit
- Secrets UNITY_EMAIL / UNITY_PASSWORD: set | missing
- GameCI actions + cliVersion + image tag:
- Blender version:

3. Workflows added (files) and runs
- <workflow>: <run link> -> success | failure

4. Evidence
- Unity screenshots: <links to ci-evidence files and artifact>
- Graphics device info:
- Non-black check results:
- Blender render: <link>
- RTL smoke screenshot: <link> or failure details
- APK artifact: <link>
- Test results: <link>

5. GATE-01 checklist
| # | Check | PASS / FAIL / PENDING OWNER / N/A | Evidence link |

6. Files changed (list) and why

7. Blockers and decisions needed from the owner

8. Fallbacks tried (if any), with results

9. Confirmation: no map/character/station/art/UI/gameplay/save/Bundle ID changes; no secrets committed; no paid services used.
```

Write the summary for the owner in short Egyptian Arabic, and keep technical names in English.
