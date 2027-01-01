# MS-04 · Batch 7 · Unity review

[Handover](../../../HANDOVER.md) · [Owner brief and history](owner-review.md) · [تجربة الموبايل](phone.md)

[Player source 6d1fc498](https://github.com/mqindil/G1/commit/6d1fc498a42a330b581e94d22e3218dfd0a3c3df) passed [Unity](https://github.com/mqindil/G1/actions/runs/53166431747) and [.NET](https://github.com/mqindil/G1/actions/runs/53166431735). The [original player outputs](https://github.com/mqindil/G1/actions/runs/53166431747/artifacts/18413810796) are time-limited. These sheets use actual 1280 × 720 player frames. The gallery has been resized and JPEG encoded. Only the first column of the face sheet uses illustrations.

## Cast and dialogue

[Open the full cast comparison](Zar3a-Faces.jpg) · [Gate dialogue in both languages](Zar3a-Dialogue.jpg)

![Legacy reference, previous surface, neutral and smile](Zar3a-Faces.jpg)

The capture project renders the earlier shader and portrait surfaces, then neutral and smiling versions with matching camera settings. The first column comes from the original Cover.jpg and Lobby.jpg on main. Saeed, Walker and Neighbour have no named portrait there, so their rows show adult style references. Three rows cover Hamza's grade variants.

The first [Unity review](https://github.com/mqindil/G1/actions/runs/53138664084) exposed sharp smile corners, hair crowding Hamza's brows, and eyes too near Gedo's frames. The second pass lowered those features and rounded the smiles. Hamza's eye width is roughly a quarter larger in the front view, depending on the eyelid and angle. Omar has fuller cheeks, freckles and taller eyes. Teta's smile lines, Gedo's forehead creases and Saeed's wide jaw read most clearly at portrait scale. Walker and Neighbour have different face shapes and paint. The reference still has more relaxed asymmetry and softer eyelids. Some adult lash shapes and tooth arcs look too alike. The existing hair silhouettes, clothing, proportions and hijab design are retained. Owner art review remains open.

The [atlas source](../../../GrowingStreetUnity/ArtSource/expressions.py) supplies the painted features. The rig reshapes cheeks, jaw, nose bridge and lips and adds four blendshapes over neutral. Smile, surprise, worry and speech combine with eyelid animation in the shader. Speech motion follows the scene and approximates articulation. Human recordings and phoneme timing are pending.

![Connected gate scene](Zar3a-Dialogue.jpg)

## Connected Day 1

[Grade 1 and 6 checkpoints](Zar3a-Day1.jpg) · [Previous and current dialogue, watering and end state](Zar3a-Story.jpg) · [Fig, fava, furrows and drainage](Zar3a-Garden.jpg)

- Both C01–C02 runs used live controls and five litter items. The saved Green Key was already granted at the pump. Its **presentation** had been late. The new stamp is visible at frames 1182 and 1181, before the planting kit at 1570 and 1579.
- Rocket appeared first, then fava, flowers and pods. After the montage the game still points to the next collection area. The old heading and 0/4 belonged to that later activity. Now both the immediate view and a second player process loading the same save show Day 1 complete. Hamza is clear of the mature fig in both grades. The .NET suite also passed 720 pickup orders, legacy save loading and six-deposit logic. The two connected runs use new profiles.
- The revised gate framing exposes the gestures. The water can and stream are visible during pouring. The senior pupil's hair approaches the top edge. The two low furrows now sit above the card but can blend into the midday soil. The pods look less fluorescent. The fig veins are lighter in weight, with some planar overlap still visible.
- Localization passed for 311 string pairs and 257 reachable keys. Voice timing and phone touch targets still require a device.

## Sunset study and counters

[Matched garden pictures](Zar3a-Sunset.jpg) · [36 lighting and camera samples](APX.csv) · [38 Day 1 samples](APX-Day.csv)

![Home garden at sunset, same camera and lighting](Zar3a-Sunset.jpg)

The original view measured 78 draw calls and 126,104 triangles. The study costs three more draws and 6,192 more triangles for a total of 81 and 132,296. The calmer soil reduces visible tiling. The border looks more natural but is still sparse near the path. Only the home garden at sunset uses this study. Turn off `sunsetStudy` in GardenSunset.cs to revert it. Wait for review before any wider rollout.

Across the measured views the maxima were 107 draws at GateOmar and 177,156 triangles when opening the map. The full map settled at 101 draws in either language. Limits are 150 and 220,000. These are Linux player counters. Only the phone test can establish 30 FPS, frame pacing, heat and memory use on the target device.

## Automated monitor

| Profile | Camera clip | Blocked sight | Mesh contact | Stuck | Fall | Pose | Scene or voice |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [G1 Arabic](G1-checks.txt) | 0 | 4 | 3 | 0 | 0 | 2 | 1 |
| [G6 English](G6-checks.txt) | 0 | 5 | 4 | 0 | 0 | 2 | 1 |

Each link includes frame, timestamp and position excerpts from the CI logs. The monitor samples deformed vertices and colliders. It can miss brief intersections and can count hidden vertices. Keep these findings open for phone review.

- All sight flags concern the objective near Cedar or Standing water. No hero obstruction was logged. The earlier wall contact on Saeed's entrance and Gedo's ficus contact did not recur.
- Gedo's trolley registered two low contacts in G1 and three in G6 during travel, around 0.17–0.19 m above the ground. The cane may contribute even when hidden. The still frames do not resolve this. Hamza contacts the bed once per run during sleep.
- The harness advances the opening scene immediately. The short CS-01 and first sliding warning coincide at frame 12. Gedo's walking transition supplies the other pose alert. Verify those at normal speed, along with the cart and bed. Exact TTS timing is unverified.

Developer tools compile only for diagnostics. The phone checklist covers the ten-minute test, private ZIP export, temporary jumps and camera recovery. CS-01, CS-02 and CS-05 are available. The remaining films await implementation with their respective days. Keep PR 4, MS-04 and GATE-04 open.
