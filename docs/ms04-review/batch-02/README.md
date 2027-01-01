# MS-04 · Batch 2 · Home, Teta and Day 1 digging

[Draft PR #4](https://github.com/mqindil/G1/pull/4) · [Unity run 52938155696](https://github.com/mqindil/G1/actions/runs/52938155696) · [Player artifact](https://github.com/mqindil/G1/actions/runs/52938155696/artifacts/18318659322) · [Matched capture settings](capture-settings.txt) · [APX measurements](APX.csv)

These 1280×720 PNGs are the original Unity player outputs. Both sides ran in isolated profiles of the same Linux player. The before profile uses the approved [MS-03 revision](https://github.com/mqindil/G1/commit/8680341bc270cc4d31e0bc209af223727357923e) for the trim shader, material assignments, both Grandma meshes and digging action, with the later skirting omitted. The after profile uses [30b6a33](https://github.com/mqindil/G1/commit/30b6a33ef22df77f8b26da114afb974801c0fe7f). All six pairs match in camera position, rotation, field of view, lighting and frame number. The portrait rig holds the same pose and checks which mesh the player selected.

| View | Approved MS-03 | Batch 2 |
| --- | --- | --- |
| Upper room · morning | [![Before Upper](Before-Upper1280.png)](Before-Upper1280.png) | [![After Upper](Upper1280.png)](Upper1280.png) |
| Veranda · sunset | [![Before Veranda](Before-Veranda1280.png)](Before-Veranda1280.png) | [![After Veranda](Veranda1280.png)](Veranda1280.png) |
| Veranda · morning | [![Before VerandaMorning](Before-VerandaMorning1280.png)](Before-VerandaMorning1280.png) | [![After VerandaMorning](VerandaMorning1280.png)](VerandaMorning1280.png) |
| Teta · near | [![Before Grandma](Before-Grandma1280.png)](Before-Grandma1280.png) | [![After Grandma](Grandma1280.png)](Grandma1280.png) |
| Teta · far mesh, telephoto | [![Before GrandmaFar](Before-GrandmaFar1280.png)](Before-GrandmaFar1280.png) | [![After GrandmaFar](GrandmaFar1280.png)](GrandmaFar1280.png) |
| Day 1 · shovel stroke | [![Before DigSoil](Before-DigSoil1280.png)](Before-DigSoil1280.png) | [![After DigSoil](DigSoil1280.png)](DigSoil1280.png) |

## Review

- Both walls show the underlying relief again. The skirting remains, with softer wear at floor level. The sunlit left wall is still bright. Over the window the lintel retains texture instead of washing out. Only the home material changed here. DayCycle and lighting presets are unchanged.
- The parapet and cornice now show grain and a painted edge at both times of day.
- The cream binding and teal panels have distinct edges. The turned lining is visible as a narrow dark teal inset by the cheek. The near mesh has 5,044 triangles and the far mesh 2,804. Face vertices, body and bind pose match the approved data.
- In the isolated Day 1 digging action, the pooled soil flecks now leave the moving trowel independently. The test also checks that all flecks are hidden when the action ends. This capture covers a single stroke, not the full Day 1 story.

Matched grayscale samples, in 8-bit levels, using ImageMagick on the original PNGs. Coordinates use width × height + x + y. Standard deviation describes local contrast.

| Region | Measurement | Before | After |
| --- | --- | ---: | ---: |
| Upper · right wall 130×245+1110+70 | Standard deviation | 6.05 | 8.05 |
| Upper · left wall 56×139+104+119 | Standard deviation | 5.33 | 7.32 |
| Upper · above window 526×47+351+10 | Mean | 254.73 | 196.31 |
| Veranda · parapet 475×19+405+96 | Standard deviation at sunset | 0.62 | 4.60 |
| Veranda · same area | Standard deviation in morning | 0.64 | 4.82 |

## APX-02

36 measured samples across four presets, three views and three lighting paths.

| Path | Draw calls | Triangles |
| --- | ---: | ---: |
| L-DYN | 37–82 | 87,596–126,434 |
| L-BAKE | 34–78 | 79,312–125,550 |
| L-MIX | 37–80 | 87,596–126,370 |

Peaks stayed within 150 calls and 220,000 triangles. These counters are from the CI player. MS-04 is open pending further Day 1 work and review of the owner's phone report.
