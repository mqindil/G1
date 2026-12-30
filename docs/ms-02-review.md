# زرعة | تعديل شاشة البداية والحوش

صور تشغيل فعلية من Unity على Linux، بنفس مقاس الشاشة ١٢٨٠ × ٧٢٠. التعديل على نفس الفرع، من غير تغيير حمزة أو الأرض أو تصميم الشاشات المعتمد.

| الشاشة | قبل | بعد |
| --- | --- | --- |
| البداية | ![قبل](../ci-evidence/52641314362/ArTitle1280.png) | ![بعد](../ci-evidence/52650171300/ArTitle1280.png) |
| الحوش | ![قبل](../ci-evidence/52641314362/Lobby1280.png) | ![بعد](../ci-evidence/52650171300/Lobby1280.png) |
| Title | ![قبل](../ci-evidence/52641314362/Title1280.png) | ![بعد](../ci-evidence/52650171300/Title1280.png) |
| Lobby | ![قبل](../ci-evidence/52641314362/EnglishLobby1280.png) | ![بعد](../ci-evidence/52650171300/EnglishLobby1280.png) |

## اللغة والأرقام

| عربي | English |
| --- | --- |
| ![Selected1280](../ci-evidence/52650171300/Selected1280.png) | ![EnglishGrade1280](../ci-evidence/52650171300/EnglishGrade1280.png) |
| ![ArMap1280](../ci-evidence/52650171300/ArMap1280.png) | ![EnMap1280](../ci-evidence/52650171300/EnMap1280.png) |
| ![ArHud1280](../ci-evidence/52650171300/ArHud1280.png) | ![EnHud1280](../ci-evidence/52650171300/EnHud1280.png) |
| ![ArJournal1280](../ci-evidence/52650171300/ArJournal1280.png) | ![EnJournal1280](../ci-evidence/52650171300/EnJournal1280.png) |

## 4:3 and 20:9

| Tablet | Wide |
| --- | --- |
| ![Tablet title](../ci-evidence/52650171300/ArTitle1024.png) | ![Wide title](../ci-evidence/52650171300/ArTitle2400.png) |
| ![Tablet hub](../ci-evidence/52650171300/Lobby1024.png) | ![Wide hub](../ci-evidence/52650171300/Lobby2400.png) |

## Art and runtime

The Blender generator builds a timber sign with an illustrated Nile map, stitched satchel, open stamp journal, table and perched dove. The pin anchors, camera, grade cards and two title controls keep the approved layout. The bird is about 33 cm from tail to beak, with a small head, tapered bill, double wing bars, green and violet neck feathers, a separate head pivot and feet on the tabletop.

| Mesh | Near triangles | Far triangles | Near limit | Far limit |
| --- | ---: | ---: | ---: | ---: |
| Map | 472 | 180 | 1,500 | 500 |
| Backpack | 936 | 316 | 1,500 | 500 |
| Table | 440 | 224 | 1,500 | 500 |
| Journal | 516 | 176 | 1,500 | 500 |
| Bunduq | 1,700 | 594 | 1,800 | 600 |
| Combined | 4,064 | 1,490 | | |

The meshes share one 1024² hand-painted color sheet with mipmaps, 2× anisotropy and the Android ASTC 6×6 override. Counts describe the new models only. Total device geometry, frame time and thermal budgets remain unmeasured. No external model or animation pack is included.

The wordmark uses Baloo Bhaijaan 2 at weight 800 with a leaf, an ivory edge and a soft shadow. The title uses offset TMP glyph layers sharing one material per font, so the outline survives shader stripping. Story, market and individual garden captions now render through TMP. The source uses the existing Baloo and Readex OFL fonts to generate renamed static instances with contextual Arabic glyph mappings, plus Kufi fallback. [Baloo notice](../ThirdParty/Zar3a/BalooBhaijaan2-OFL.txt) · [Readex notice](../ThirdParty/Zar3a/ReadexPro-OFL.txt). The historical image files remain for rollback until sign-off. No game script loads them for text. Digit conversion is display-only. Numeric keys, saved values and English strings keep their original representation.

## CI evidence

[Player screenshots](https://github.com/mqindil/G1/actions/runs/52650171300) · [Unity tests](https://github.com/mqindil/G1/actions/runs/52650171236) · [Offline checks](https://github.com/mqindil/G1/actions/runs/52650171243) · [Source](https://github.com/mqindil/G1/commit/33787bb2ef820988be1625822fb1bf599f740c1b)

Unity passed 10 EditMode tests and one PlayMode test, including checks on the two font files. The Linux player checked the visible TMP labels for incorrect digits, including station markers and ratios. The run produced 345 stills and zero exact magenta pixels. There was no new APK or video. [Earlier report](ms-02-vp-01.md) describes the previous revision.

## All 27 earlier flags

The original cutoffs still apply. The same 27 scenes are flagged. The 20 approved pale language and grade shots retain their intended background. Three backpack views use a large, uniform reading surface. Three teaching views frame the soil close up. The remaining dark exterior occurs at night, outside the daytime black-pixel check. Its mean is still low and the ground can be difficult to read, so this finding stays visible for owner review. Lighting and environment edits are outside this request. Mean luminance must be between 0.28 and 0.78. A single RGB color should occupy less than 35% of the full frame. Here are the earlier and current readings from the same profiles. Remaining outliers are review decisions, not automatic passes.

| Capture | Metric | Earlier | Current | Assessment |
| --- | --- | ---: | ---: | --- |
| [ArBeanDemoStep21280](../ci-evidence/52650171300/ArBeanDemoStep21280.png) | dominant | 36.570% | 36.570% | The bed fills this close-up. The soil and trowel remain legible under the step label. Ground changes are excluded. |
| [ArGardenBag1280](../ci-evidence/52650171300/ArGardenBag1280.png) | dominant | 35.255% | 35.140% | The opaque inventory panel groups the tool icons. Its uniform paper keeps the selected slot distinct. |
| [ArSeeds1280](../ci-evidence/52650171300/ArSeeds1280.png) | dominant | 35.294% | 35.187% | The opaque inventory panel groups the tool icons. Its uniform paper keeps the selected slot distinct. |
| [Arabic1024](../ci-evidence/52650171300/Arabic1024.png) | luma | 0.9268 | 0.9268 | Approved language canvas. Bright linen fills the space around the two choices. |
| [Arabic1280](../ci-evidence/52650171300/Arabic1280.png) | luma | 0.9295 | 0.9295 | Approved language canvas. Bright linen fills the space around the two choices. |
| [Arabic1600](../ci-evidence/52650171300/Arabic1600.png) | luma | 0.9310 | 0.9310 | Approved language canvas. Bright linen fills the space around the two choices. |
| [Arabic2400](../ci-evidence/52650171300/Arabic2400.png) | luma | 0.9309 | 0.9309 | Approved language canvas. Bright linen fills the space around the two choices. |
| [Arabic960](../ci-evidence/52650171300/Arabic960.png) | luma | 0.9270 | 0.9270 | Approved language canvas. Bright linen fills the space around the two choices. |
| [EnBeanDemoStep21280](../ci-evidence/52650171300/EnBeanDemoStep21280.png) | dominant | 36.572% | 36.572% | The bed fills this close-up. The soil and trowel remain legible under the step label. Ground changes are excluded. |
| [EnGardenBag1280](../ci-evidence/52650171300/EnGardenBag1280.png) | dominant | 35.168% | 35.141% | The opaque inventory panel groups the tool icons. Its uniform paper keeps the selected slot distinct. |
| [English1024](../ci-evidence/52650171300/English1024.png) | luma | 0.9268 | 0.9268 | Approved language canvas. Bright linen fills the space around the two choices. |
| [English1280](../ci-evidence/52650171300/English1280.png) | luma | 0.9294 | 0.9294 | Approved language canvas. Bright linen fills the space around the two choices. |
| [English1600](../ci-evidence/52650171300/English1600.png) | luma | 0.9310 | 0.9310 | Approved language canvas. Bright linen fills the space around the two choices. |
| [English2400](../ci-evidence/52650171300/English2400.png) | luma | 0.9308 | 0.9308 | Approved language canvas. Bright linen fills the space around the two choices. |
| [English960](../ci-evidence/52650171300/English960.png) | luma | 0.9269 | 0.9269 | Approved language canvas. Bright linen fills the space around the two choices. |
| [EnglishGrade1024](../ci-evidence/52650171300/EnglishGrade1024.png) | luma | 0.9175 | 0.9172 | Approved grade canvas. Pale paper and six light tiles dominate the landscape view. |
| [EnglishGrade1280](../ci-evidence/52650171300/EnglishGrade1280.png) | luma | 0.9235 | 0.9232 | Approved grade canvas. Pale paper and six light tiles dominate the landscape view. |
| [EnglishGrade1600](../ci-evidence/52650171300/EnglishGrade1600.png) | luma | 0.9259 | 0.9257 | Approved grade canvas. Pale paper and six light tiles dominate the landscape view. |
| [EnglishGrade2400](../ci-evidence/52650171300/EnglishGrade2400.png) | luma | 0.9258 | 0.9256 | Approved grade canvas. Pale paper and six light tiles dominate the landscape view. |
| [EnglishGrade960](../ci-evidence/52650171300/EnglishGrade960.png) | luma | 0.9174 | 0.9171 | Approved grade canvas. Pale paper and six light tiles dominate the landscape view. |
| [ResultBeanDemo1280](../ci-evidence/52650171300/ResultBeanDemo1280.png) | dominant | 41.150% | 41.150% | The close-up uses the same soil surface across the bed to show the wet patch. Changing the ground was excluded. |
| [Selected1024](../ci-evidence/52650171300/Selected1024.png) | luma | 0.9189 | 0.9184 | Approved grade canvas. Pale paper and six light tiles dominate the landscape view. |
| [Selected1280](../ci-evidence/52650171300/Selected1280.png) | luma | 0.9246 | 0.9242 | Approved grade canvas. Pale paper and six light tiles dominate the landscape view. |
| [Selected1600](../ci-evidence/52650171300/Selected1600.png) | luma | 0.9268 | 0.9265 | Approved grade canvas. Pale paper and six light tiles dominate the landscape view. |
| [Selected2400](../ci-evidence/52650171300/Selected2400.png) | luma | 0.9267 | 0.9264 | Approved grade canvas. Pale paper and six light tiles dominate the landscape view. |
| [Selected960](../ci-evidence/52650171300/Selected960.png) | luma | 0.9189 | 0.9184 | Approved grade canvas. Pale paper and six light tiles dominate the landscape view. |
| [Watered1280](../ci-evidence/52650171300/Watered1280.png) | luma | 0.1632 | 0.1632 | Night after watering. The lit route and return prompt remain visible. The soil is hard to distinguish from the lawn. |

No other frames crossed these thresholds in this run.

## Review examples

![ArGardenBag1280](../ci-evidence/52650171300/ArGardenBag1280.png)

![ArBeanDemoStep21280](../ci-evidence/52650171300/ArBeanDemoStep21280.png)

![ResultBeanDemo1280](../ci-evidence/52650171300/ResultBeanDemo1280.png)

![Watered1280](../ci-evidence/52650171300/Watered1280.png)

## Reproduce the source assets

From GrowingStreetUnity, use the existing font files and the checked-in generators.

```sh
python3 ArtSource/menu_fonts.py
python3 ArtSource/story_labels.py
blender -b -t 2 -P ArtSource/courtyard_props.py
inkscape ArtSource/courtyard_paint.svg -o /tmp/zar3a-paint.png
convert /tmp/zar3a-paint.png -dither None -colors 230 -type Palette -depth 8 PNG8:Assets/Resources/Maadi/CourtyardPaint.png
```
