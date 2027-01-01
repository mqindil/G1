# MS-04 · Day 1 · batch 3

[Draft PR 4](https://github.com/mqindil/G1/pull/4) · [Unity player run](https://github.com/mqindil/G1/actions/runs/52985268609) · [.NET checks](https://github.com/mqindil/G1/actions/runs/52985268621) · [Camera, light and frame records](capture-settings.txt) · [APX samples](APX.csv)

These are unedited 1280 × 720 Linux Unity player captures. The comparison uses the approved [batch 2](https://github.com/mqindil/G1/commit/020c4790d37f68e3d4008eb71237ed6855b752bb) action and scarf meshes in an isolated process with the new prompts off. The right column uses [batch 3](https://github.com/mqindil/G1/commit/30acdc4fe2beabebf847739da1f5f9658c6d70e7). Both processes use the same player, light and poses. The support code only runs in the disposable CI project.

## Matched stills

| Shot | Before | After |
| --- | --- | --- |
| Digging · gameplay camera | ![Before DigPlay](Before-DigPlay1280.png) | ![After DigPlay](DigPlay1280.png) |
| Covering roots · gameplay camera | ![Before CoverPlay](Before-CoverPlay1280.png) | ![After CoverPlay](CoverPlay1280.png) |
| Teta · near | ![Before Grandma](Before-Grandma1280.png) | ![After Grandma](Grandma1280.png) |
| Teta · far mesh | ![Before GrandmaFar](Before-GrandmaFar1280.png) | ![After GrandmaFar](GrandmaFar1280.png) |
| C01 · the envelope · Arabic | ![Before ArLetter](Before-ArLetter1280.png) | ![After ArLetter](ArLetter1280.png) |
| C01 · the envelope · English | ![Before EnLetter](Before-EnLetter1280.png) | ![After EnLetter](EnLetter1280.png) |
| C02 · choose the trowel · Arabic | ![Before ArPrompt](Before-ArPrompt1280.png) | ![After ArPrompt](ArPrompt1280.png) |
| C02 · choose the trowel · English | ![Before EnPrompt](Before-EnPrompt1280.png) | ![After EnPrompt](EnPrompt1280.png) |
| C02 · ready to dig · Arabic | ![Before ArHud](Before-ArHud1280.png) | ![After ArHud](ArHud1280.png) |
| C02 · ready to dig · English | ![Before EnHud](Before-EnHud1280.png) | ![After EnHud](EnHud1280.png) |

## What was checked

- Both soil strokes use the normal third-person action camera at 57° vertical field of view. The fixture settles Hamza at the planting plot, then samples the 23rd step of each action at 30 Hz. It rejects a photo camera, a missing particle, or a pool that fails to reset. The two actions start from isolated states.
- The soil now uses a shared 12-triangle mesh for moving and settled fragments. The covering stroke spreads across the front of the roots. The second pass reduces the yellow highlights seen in the [first test](https://github.com/mqindil/G1/actions/runs/52983230258).
- The near and far portraits use the same pose within each pair. The cream binding sits closer to the right cheek, with a thin muted teal return. Both ear areas remain covered in these views. Teta uses 5,044 and 2,804 triangles respectively.
- Upper, Veranda and VerandaMorning were byte-identical across the paired processes. The original comparison is in [batch 2](../batch-02/README.md).
- The envelope and equipment prompts follow the selected language. The Linux tests check the grade rule, prompt text, replay request, bag action and tool selection. The Android path requests an installed ar-EG or en-US reader, with automatic requests for grades 1–2 and a speaker button for grades 1–6. Pronunciation and timing on a phone remain unverified. No Azure recordings are included.

## Render counters

The development player samples four lighting presets at three scene viewpoints for each path. The 36 rows measure the APX scenes. They do not measure phone performance or individual digging frames.

| Lighting | Draw calls · limit 150 | Triangles · limit 220,000 |
| --- | ---: | ---: |
| L-DYN | 37–82 | 87,596–126,434 |
| L-BAKE | 34–78 | 79,312–125,550 |
| L-MIX | 37–80 | 87,596–126,370 |

MS-04 remains open. This batch covers the C01 introduction and guidance, C02 tool feedback and the first bilingual reader integration. Full C01–C02 progression, final narration and review of the owner's ten-minute phone report are still pending.
