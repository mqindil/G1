# MS-03 · Unity comparison

[Capture run 52911485441](https://github.com/mqindil/G1/actions/runs/52911485441) · [Source](https://github.com/mqindil/G1/commit/23d97f00b24674231d5eb69114b66f1c67186062) · [Counters](APX.csv)

The Linux release player rendered both columns with the same camera fixtures. The left column uses the tree mesh factory, shader and texture from `475856f`. The right uses the revised canopy. The counters come from a separate development player at the same resolution of 1280 × 720. The owner’s phone test is pending.

| Lighting | Draw calls | Triangles |
| --- | --- | --- |
| L-DYN | 37–82 | 87,596–126,074 |
| L-BAKE | 34–78 | 79,312–125,190 |
| L-MIX | 37–80 | 87,596–126,010 |
| All | 34–82 | 79,312–126,074 |

| View | Before | After |
| --- | --- | --- |
| Sunset house | ![Before Sunset house](Before-L-DYNHouseSunset1280.png) | ![After Sunset house](L-DYNHouseSunset1280.png) |
| Morning courtyard | ![Before Morning courtyard](Before-L-DYNYardMorning1280.png) | ![After Morning courtyard](L-DYNYardMorning1280.png) |
| Lobby | ![Before Lobby](Before-Lobby1280.png) | ![After Lobby](Lobby1280.png) |
| Under the ficus | ![Before Under the ficus](Before-Crown1280.png) | ![After Under the ficus](Crown1280.png) |
| Hamza, grades 1–2 | ![Before Hamza, grades 1–2](Before-Pupil11280.png) | ![After Hamza, grades 1–2](Pupil11280.png) |
| Hamza, grades 3–4 | ![Before Hamza, grades 3–4](Before-Pupil31280.png) | ![After Hamza, grades 3–4](Pupil31280.png) |
| Hamza, grades 5–6 | ![Before Hamza, grades 5–6](Before-Pupil51280.png) | ![After Hamza, grades 5–6](Pupil51280.png) |
| Omar | ![Before Omar](Before-Omar1280.png) | ![After Omar](Omar1280.png) |
| Teta | ![Before Teta](Before-Grandma1280.png) | ![After Teta](Grandma1280.png) |
| Gedo | ![Before Gedo](Before-Grandpa1280.png) | ![After Gedo](Grandpa1280.png) |
