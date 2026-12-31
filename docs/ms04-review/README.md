# MS-04 — Batch 1: plaster and Teta

Actual 1280×720 Unity player captures, unchanged from Actions artifacts. The baseline is merged MS-03 (`8680341bc270cc4d31e0bc209af223727357923e`), [run 52912906741](https://github.com/mqindil/G1/actions/runs/52912906741). The batch is `b6fbb8330a3d92dee377e337391829119c148de1`, [run 52918633957](https://github.com/mqindil/G1/actions/runs/52918633957), and [.NET checks](https://github.com/mqindil/G1/actions/runs/52918633955).

| Shot | Before | After |
| --- | --- | --- |
| Upper | ![Before](before-Upper1280.png) | ![After](after-Upper1280.png) |
| Veranda | ![Before](before-Veranda1280.png) | ![After](after-Veranda1280.png) |
| Grandma | ![Before](before-Grandma1280.png) | ![After](after-Grandma1280.png) |

APX-02 [measured CSV](APX.csv), 36 samples across four presets and three views for each variant.

| Variant | Draw calls | Triangles |
| --- | ---: | ---: |
| L-DYN | 37–82 | 87,596–126,170 |
| L-MIX | 37–80 | 87,596–126,106 |
| L-BAKE | 34–78 | 79,312–125,286 |

Peak 82 of 150 calls and 126,170 of 220,000 triangles. The three matched after shots passed the CI visual smoke checks; the scarf edge is substantially smoother, while the new plaster texture is deliberately subtle and still reads relatively flat in bright light. Owner art review and device report remain pending. Desktop software-rendered results do not substitute for phone measurements. Day 1/game-feel work remains open. No video or extra APK produced by this batch.
