# MS-04 · Day 1 · batch 5

[Draft PR 4](https://github.com/mqindil/G1/pull/4) · [Unity CI](https://github.com/mqindil/G1/actions/runs/53029651157) · [.NET checks](https://github.com/mqindil/G1/actions/runs/53029651172) · [Source](https://github.com/mqindil/G1/commit/ef11bbcce0467005c4825d41a8656364d8c021eb) · [Recording checklist](recording.md) · [56 lines](lines.csv)

## Matched Unity stills

The left column links to the [approved batch 4](https://github.com/mqindil/G1/blob/3dcbebb776b1297c1e34993e53669328e61d7a1a/docs/ms04-review/batch-04/README.md). The right column uses original 1280 × 720 PNGs from the Linux player. The [fixture log](capture-settings.txt) records the same camera position, rotation, lens, light, sky, rendering path and frame number for each pair. These are isolated comparisons, separate from the continuous play sessions below.

| View | Batch 4 | Batch 5 |
| --- | --- | --- |
| Planting order before any hint | ![Before Order](../batch-04/Order1280.png) | ![Order](Order1280.png) |
| Fig sapling and seed choice | ![Before Sow](../batch-04/Sow1280.png) | ![Sow](Sow1280.png) |
| Woody stem at gameplay distance | ![Before CoverPlay](../batch-04/CoverPlay1280.png) | ![CoverPlay](CoverPlay1280.png) |
| Both rows sown | ![Before WaterMeter](../batch-04/WaterMeter1280.png) | ![WaterMeter](WaterMeter1280.png) |
| Final growth in both rows | ![Before Rows](../batch-04/Rows1280.png) | ![Rows](Rows1280.png) |
| Full map in Arabic | ![Before ArRoute](../batch-04/ArRoute1280.png) | ![ArRoute](ArRoute1280.png) |
| Full map in English | ![Before EnRoute](../batch-04/EnRoute1280.png) | ![EnRoute](EnRoute1280.png) |

## Growth sequence

Day 1 has covered seed furrows. There are no leaves on sowing or first watering. In this illustrative 12-week calendar, salad rocket emerges on day 4, then fava on day 10. The first pair of leaves gives way to a lobed rosette or to paired oval leaflets on an upright stalk. Pods appear after day 67. A fig starts as a sapling with a woody stem and broad lobed leaves. The 14-second time lapse spends more time on the first 12 days so the difference stays visible.

The date choices are examples for the game. Real timing depends on variety and conditions. [Salad rocket reference](https://www.damseeds.com/pages/growing-instructions-arugula) · [Broad bean reference](https://www.foodforlife.org.uk/media/qpingp4a/beanmeals-a-recipe-for-change.pdf)

| Fixed bed camera | Unity |
| --- | --- |
| After sowing | ![Sown](Sown1280.png) |
| Day 6 · rocket emerges first | ![Rocket](Rocket1280.png) |
| Day 12 · fava emerges beside growing rocket | ![Fava](Fava1280.png) |
| Different true leaves | ![Leaflets](Leaflets1280.png) |
| Later in the season | ![Rows](Rows1280.png) |

## Connected Day 1

The two new profiles start upstairs with no progress. The CI driver steers the player through the controller and taps the live buttons. It plays the lessons, sorts the five items, calls Grandpa, gets the Green Key, makes one intentional ordering error, plants the fig and both crops, waters, goes home, sleeps and walks back downstairs for the time lapse. Success requires reading the saved post-C02 checkpoint. A fixed simulation step accelerates offline capture. The sessions do not measure Android frame rate or real touch latency.

[Grade 1 Arabic trace](G1.txt) · [Grade 6 English trace](G6.txt)

| Milestone | Grade 1 · Arabic | Grade 6 · English |
| --- | --- | --- |
| The envelope | ![G1-Envelope](G1-Envelope1280.png) | ![G6-Envelope](G6-Envelope1280.png) |
| Blocked drain | ![G1-Drain](G1-Drain1280.png) | ![G6-Drain](G6-Drain1280.png) |
| Grandpa at the drain | ![G1-Grandpa](G1-Grandpa1280.png) | ![G6-Grandpa](G6-Grandpa1280.png) |
| Uncle Saeed | ![G1-Saeed](G1-Saeed1280.png) | ![G6-Saeed](G6-Saeed1280.png) |
| No solution at entry | ![G1-Order](G1-Order1280.png) | ![G6-Order](G6-Order1280.png) |
| Hint after a mistake | ![G1-OrderHint](G1-OrderHint1280.png) | ![G6-OrderHint](G6-OrderHint1280.png) |
| Watering | ![G1-Water](G1-Water1280.png) | ![G6-Water](G6-Water1280.png) |
| Day 6 | ![G1-Rocket](G1-Rocket1280.png) | ![G6-Rocket](G6-Rocket1280.png) |
| Day 12 | ![G1-Fava](G1-Fava1280.png) | ![G6-Fava](G6-Fava1280.png) |
| Later weeks | ![G1-Pods](G1-Pods1280.png) | ![G6-Pods](G6-Pods1280.png) |
| After the saved transition | ![G1-Complete](G1-Complete1280.png) | ![G6-Complete](G6-Complete1280.png) |

[Grade 1 hint after six idle seconds](G1-TimedHint1280.png). Each correct answer clears the hint. The idle delay is six seconds in grades 1–2 and twelve in grades 3–4. Grades 5–6 receive a hint after an error only.

## Render counters

[Day 1 samples](APX-Day.csv) · [Lighting samples](APX.csv)

Only the overhead view groups static foliage and painted architecture by material and strip. This keeps the same triangles for individual leaves, their texture coordinates and wind data. The standard camera retains its original culling cells. The previous full map used 142 draw calls and 176,906 triangles. The limits are 150 and 220,000, with a target of at most 120 calls for this map.

| View | Draw calls | Triangles |
| --- | ---: | ---: |
| ArRoute | 102 | 177,186 |
| EnRoute | 102 | 177,186 |
| DigPlay | 86 | 121,999 |
| CoverPlay | 99 | 123,453 |
| Order | 24 | 52,135 |
| WaterMeter | 27 | 53,141 |
| Rows | 30 | 61,889 |
| Sown | 24 | 52,897 |
| Rocket | 26 | 53,761 |
| Fava | 28 | 59,393 |
| Leaflets | 28 | 61,697 |
| L-DYN | 37–82 | 87,596–126,434 |
| L-BAKE | 34–78 | 79,312–125,550 |
| L-MIX | 37–80 | 87,596–126,370 |

## Egyptian voice production

[Recording script by speaker](recording.md) · [Drop-in folders and instructions](../../../GrowingStreetUnity/ArtSource/VoiceInbox/README.md)

The script assigns the four character lines to Omar, Hamza and Uncle Saeed, with one narrator for the 52 instructions. Spoken text comes from the same 56 stable IDs as the captions. The English supervision line now reads “Watch Grandpa from a safe distance”. Record in Fossify Voice Recorder, clean up in Audacity and supply one cleared WAV per ID. Raw recordings stay outside Git. A local import test replaced one Arabic marker in a temporary copy, rejected an unknown name and preserved the English clips and Unity GUIDs. All shipped clips are still placeholders. The Android reader remains the fallback pending real recordings and listening tests.

## Review notes

The two maps keep the same landmarks, foliage and pin placements. The frame brightness varies slightly between captures. Compared with batch 4, grouping saves 40 draw calls and submits 280 additional triangles. The approved digging, veranda, upstairs and both Grandma frames matched the prior player images exactly. The lower camera in the weeks sequence can partially obscure the small plants behind the fig. The fixed views above show their shapes and growth stages clearly. The Saeed exchange is still a dialogue panel. Its full cinematic staging and the phone review remain open.

PR 4 remains a draft. MS-04 stays open for the owner's phone report and review.
