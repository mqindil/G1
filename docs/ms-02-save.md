# زرعة · MS-02 progress storage

The phone owner confirmed that the [MS-01 diagnostic build](https://github.com/mqindil/G1/actions/runs/52440520378) opens and requested progression. [Draft PR 2](https://github.com/mqindil/G1/pull/2) continues from bf33c6b. GATE-02 remains open.

## Storage contract

- The first real session captures all present integer and story keys in [SaveSystem.cs](../GrowingStreetUnity/Assets/Scripts/SaveSystem.cs), including school grade and both v1 JSON strings. Missing keys stay absent for the existing default and stage inference logic. The inactive maadiLanguage key is preserved if present. The source of language remains street.language.
- Inspect and screenshot sessions use transient memory. WebGL stays on the existing PlayerPrefs path. In native play, the schema 2 snapshot is written under Application.persistentDataPath. New progress lives there. The old PlayerPrefs remain at their pre-migration state so rolling back to a previous app will not show post-migration progress.
- The original import is preserved in legacy_playerprefs_backup.json. A same-directory zar3a_save.tmp is flushed, read and checked before replacing zar3a_save.json. A valid prior version becomes zar3a_save.bak. Opening a damaged primary tries the backup, original import, then existing preferences or defaults. A failed open logs a warning and falls back to preferences. SHA-256 here detects accidental changes. No encryption or authentication claim.
- Simulation blocks writes while the What If visual sequence runs. Real story checkpoints following the simulation remain enabled. The separate story validator still checks the domain data.
- Android resource generation targets the generated launcher manifest and leaves the package identifiers alone. [Backup rules and legacy regression](https://github.com/mqindil/G1/actions/runs/52509193467) passed. A fixture generated twice preserved the activity and package and checked 15 exclusions. The legacy probe checked 41 cold loads, 5 malformed primaries and 4 injected write failures.

## Unity evidence

[Unity 6000.0.58f2 run at 9a27a6b](https://github.com/mqindil/G1/actions/runs/52508922127) · [XML and five frames](https://github.com/mqindil/G1/actions/runs/52508922127/artifacts/18139064720). Ten EditMode passes (nine storage cases plus scene assets) and one Courtyard PlayMode pass, zero failures or skips. EditMode uses the same SaveSystem source copied into the isolated test assembly. PlayMode uses in-memory profiles and MS-01 temporary guard and shader fixes. It does not exercise device migration. Reviewed Arrival, Close, Bedroom, FullMap and LobbyPlay against the MS-01 camera captures. Largest normalized mean absolute difference was 0.00195 in LobbyPlay. This check excludes the IMGUI overlay. The subsequent Android editor callback was checked separately against a synthetic Gradle layout.

## Remaining checks

The recovery notice is implemented and still needs a visual check after an actual fallback. [Bilingual profile, lobby and 30-second stair recording](ms-02-profile.md) use simulated input on Linux. Physical Android storage replacement, merged manifest inspection and device touch remain open. Do not interpret the previous APK as an MS-02 build. Keep the installed copy and its data. A future device check should confirm grade, language and a completed task after a full process restart. Never corrupt the owner's real files to simulate a crash.
