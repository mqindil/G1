# MS-03 art review

## Character proportions

These Blender stills compare the actual near-detail meshes in the rest pose at their game heights. They use the same neutral lighting and camera scale. The left three figures are Hamza in grades 1–2, 3–4 and 5–6. Omar, Teta and Gedo follow. The baseline models and portrait textures were rebuilt from the sources and checked against their Git blob IDs at `7a41fd9`. Walking, the cane grip, the lobby pose, URP shading and camera-distance changes require the player captures.

![Before, at 7a41fd9](cast-before.jpg)

![After, with relaxed fingers](cast-after.jpg)

| Character | Height | Head to body including hair | Near triangles | Far triangles |
| --- | --- | --- | --- | --- |
| Hamza 1–2 | 1.18 m | 1:5 | 7,174 | 3,370 |
| Hamza 3–4 | 1.30 m | 1:5.7 | 8,358 | 4,090 |
| Hamza 5–6 | 1.42 m | 1:6.5 | 8,326 | 4,028 |
| Omar | 1.08 m | 1:3.7 | 5,296 | 2,696 |
| Teta | 1.60 m | 1:5 | 4,368 | 2,444 |
| Gedo | 1.72 m | 1:5 | 5,256 | 2,952 |

The new adult and sibling meshes keep the facial UV grid in the distant versions. Hamza's curl radii decrease by about 4.2% for a volume change of about 12% per curl. His tool socket and closed grip stay in the base mesh. The open-hand shape applies when the hand is free. The near dove's lowest toe and the front plank both measure 0.684 m in table space. The book ends at x = 0.1375 m and the nearest tip of the tail starts at x = 0.1437 m.

## Courtyard

The gate packet now uses folded triangular bracts. It drops from 9,728 to 8,696 triangles. The other 13 sections of the unpacked packet are byte-identical. Tree geometry uses transferred normals, opaque leaf fans and a repeating 256 px wash. The three tree meshes use 2,744, 924 and 216 triangles respectively. The 1,440-triangle cedar and stone bench joins the existing trim batch. Its four collider volumes are unchanged. Paving follows the existing lawn boundary with offset internal joints, a bevel and directional edge lighting.

### Prop studies in Blender

These are isolated shape studies under the same studio lighting. They use the original and revised gate packets, with a reconstruction of the bench and ficus sections from their runtime dimensions. They omit the masonry supports, paving, tree kerb and in-game shaders. For the complete courtyard, use the Unity captures.

![Before, gate and courtyard props](details-before.jpg)

![After, gate and courtyard props](details-after.jpg)

## Reproduction

From `GrowingStreetUnity`, run `python ArtSource/pupil.py`, `python ArtSource/relatives.py` and `python ArtSource/crown_paint.py`. Run those character generators after any full legacy `family.py` bake. Rebuild the gate with `blender -b --python-exit-code 1 -P ArtSource/boulevard.py`. From the repository root run `python ci/ms03/assets.py --portraits`. All new art uses original geometry, strokes and existing project materials.

The screenshot workflow builds a non-development Linux player for stills and a separate development player for the 36 APX readings. A runtime check rejects either player running in the other mode. The owner's device session remains pending. The prior phone build predates this revision.
