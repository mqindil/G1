# MS-04 · Day 1 · batch 6

[Draft PR 4](https://github.com/mqindil/G1/pull/4) · [Unity CI](https://github.com/mqindil/G1/actions/runs/53076640295) · [.NET checks](https://github.com/mqindil/G1/actions/runs/53076640308) · [Source](https://github.com/mqindil/G1/commit/9203b2712b7147f16ed696e8aeed49916b8987f0) · [Egyptian script](recording.md) · [58 lines](lines.csv)

[مراجعة سريعة بالمصري](phone.md) · [Growth details](#growth-details) · [The gate conversation](#same-story-beats-with-new-camera-angles) · [Day 1 playthroughs](#connected-c01--c02) · [Map brightness](#map-brightness) · [Performance](#linux-development-player-measurements)

## Fixed camera comparisons

Original Unity Linux player stills at 1280 × 720. Left is [approved batch 5](https://github.com/mqindil/G1/blob/8eec3067e495ce3e0406b0583d68f52501623ae1/docs/ms04-review/batch-05/README.md). The [camera log](capture-settings.txt) verifies the position, rotation, field of view, sun, sky and lighting path. Frame indices can differ because the new capture waits for the map overlay to clear. Both runs sample the same planting stages.

| View | Batch 5 | Batch 6 |
| --- | --- | --- |
| Full bed at maturity | ![Before Rows](../batch-05/Rows1280.png) | ![Rows](Rows1280.png) |
| Covering the fig roots | ![Before CoverPlay](../batch-05/CoverPlay1280.png) | ![CoverPlay](CoverPlay1280.png) |
| Planting puzzle before any hint | ![Before Order](../batch-05/Order1280.png) | ![Order](Order1280.png) |
| Both seed choices available | ![Before Sow](../batch-05/Sow1280.png) | ![Sow](Sow1280.png) |
| Watering prompt | ![Before WaterMeter](../batch-05/WaterMeter1280.png) | ![WaterMeter](WaterMeter1280.png) |
| Seed impressions | ![Before Sown](../batch-05/Sown1280.png) | ![Sown](Sown1280.png) |
| Rocket emerging | ![Before Rocket](../batch-05/Rocket1280.png) | ![Rocket](Rocket1280.png) |
| Fava emerging | ![Before Fava](../batch-05/Fava1280.png) | ![Fava](Fava1280.png) |
| Grey-green leaflets | ![Before Leaflets](../batch-05/Leaflets1280.png) | ![Leaflets](Leaflets1280.png) |
| Map in Arabic | ![Before ArRoute](../batch-05/ArRoute1280.png) | ![ArRoute](ArRoute1280.png) |
| Map in English | ![Before EnRoute](../batch-05/EnRoute1280.png) | ![EnRoute](EnRoute1280.png) |

## Growth details

The calendar compresses twelve weeks. The first close-ups show the empty furrows after sowing, rocket on day 6 and fava on day 12. These are sample days. The simulation starts emergence on days 4 and 10 respectively. White flowers appear before the pods. The last pair shows the fig drooping after too much water and recovering when the player drains the excess.

| Fig and raised rim | Palmate foliage |
| --- | --- |
| ![Fig](Fig1280.png) | ![FigLeaves](FigLeaves1280.png) |

| Furrow after sowing | Rocket at day 6 |
| --- | --- |
| ![SownClose](SownClose1280.png) | ![RocketClose](RocketClose1280.png) |

| Fava at day 12 | Paired leaflets |
| --- | --- |
| ![FavaClose](FavaClose1280.png) | ![LeafletsClose](LeafletsClose1280.png) |

| Spotted white flowers | Developing pods |
| --- | --- |
| ![BloomClose](BloomClose1280.png) | ![PodsClose](PodsClose1280.png) |

| Excess water and drooping leaves | After draining |
| --- | --- |
| ![Overflow](Overflow1280.png) | ![Drained](Drained1280.png) |

## Same story beats with new camera angles

The following are event comparisons. The viewpoint changes intentionally for CS-02 and CS-05. Each player session starts with a new save and uses gameplay input to collect, sort, earn the Green Key, plant both rows and complete watering.

| Grade 1 event | Batch 5 | Batch 6 |
| --- | --- | --- |
| Saeed challenges the boys | ![Before G1-Saeed](../batch-05/G1-Saeed1280.png) | ![G1-Saeed](G1-Saeed1280.png) |
| First rocket shoots | ![Before G1-Rocket](../batch-05/G1-Rocket1280.png) | ![G1-Rocket](G1-Rocket1280.png) |
| Fava seedlings | ![Before G1-Fava](../batch-05/G1-Fava1280.png) | ![G1-Fava](G1-Fava1280.png) |
| Mature pods | ![Before G1-Pods](../batch-05/G1-Pods1280.png) | ![G1-Pods](G1-Pods1280.png) |

## Connected C01 → C02

[Grade 1 log](G1.txt) · [Grade 6 log](G6.txt)

| Story beat | Grade 1 · Arabic | Grade 6 · English |
| --- | --- | --- |
| Upstairs guidance | ![G1-BedroomPath](G1-BedroomPath1280.png) | ![G6-BedroomPath](G6-BedroomPath1280.png) |
| Courtyard guidance | ![G1-YardPath](G1-YardPath1280.png) | ![G6-YardPath](G6-YardPath1280.png) |
| Walking past the open gate | ![G1-Approach](G1-Approach1280.png) | ![G6-Approach](G6-Approach1280.png) |
| Uncle Saeed | ![G1-Saeed](G1-Saeed1280.png) | ![G6-Saeed](G6-Saeed1280.png) |
| Omar answers with Hamza | ![G1-Omar](G1-Omar1280.png) | ![G6-Omar](G6-Omar1280.png) |
| Initial puzzle | ![G1-Order](G1-Order1280.png) | ![G6-Order](G6-Order1280.png) |
| Retry hint | ![G1-OrderHint](G1-OrderHint1280.png) | ![G6-OrderHint](G6-OrderHint1280.png) |
| Both available | ![G1-Seeds](G1-Seeds1280.png) | ![G6-Seeds](G6-Seeds1280.png) |
| Beans first in Arabic and rocket first in English | ![G1-FirstRow](G1-FirstRow1280.png) | ![G6-FirstRow](G6-FirstRow1280.png) |
| Watering controls | ![G1-Water](G1-Water1280.png) | ![G6-Water](G6-Water1280.png) |
| Rocket first | ![G1-Rocket](G1-Rocket1280.png) | ![G6-Rocket](G6-Rocket1280.png) |
| Fava later | ![G1-Fava](G1-Fava1280.png) | ![G6-Fava](G6-Fava1280.png) |
| Flowers before fruit | ![G1-Bloom](G1-Bloom1280.png) | ![G6-Bloom](G6-Bloom1280.png) |
| Pods | ![G1-Pods](G1-Pods1280.png) | ![G6-Pods](G6-Pods1280.png) |
| Green Key | ![G1-Stamp](G1-Stamp1280.png) | ![G6-Stamp](G6-Stamp1280.png) |
| Saved completion | ![G1-Complete](G1-Complete1280.png) | ![G6-Complete](G6-Complete1280.png) |

## Map brightness

The production sky, sun, exposure and shaders used for the map were unchanged in the batch 4 to 5 diff. Five controls (upper room, veranda, both Grandma views and digging) are byte-identical in those two runs. On the full map the mean residual of a per-channel linear brightness fit was under 0.3 of 255. The small difference changed direction with language.

[Instrumented sample](https://github.com/mqindil/G1/actions/runs/53038407751) · [Overlay and camera log](overlay.txt)

The old four-frame schedule caught the 0.20-second screen transition with opacity 0.029047 in the Arabic capture. Two frames later it measured zero at the same lens and sun settings. The earlier runs did not log alpha, so their exact opacity cannot be recovered. The CI now waits for zero before the comparison shot. Only the new calendar inserts deliberately use brighter daylight to show the plants.

| Opening | Settled |
| --- | --- |
| ![Opening](ProbeOpening.png) | ![Settled](ProbeSettled.png) |

| Full map luma | Arabic | English |
| --- | ---: | ---: |
| Batch 4 | 0.5665 | 0.4962 |
| Batch 5 | 0.5538 | 0.5048 |
| Probe at opening | 0.5539 | 0.5664 |
| Probe after fade | 0.5665 | 0.5664 |
| Batch 6 after fade | 0.5665 | 0.5664 |

## Linux development player measurements

[Day 1 samples](APX-Day.csv) · [APX-02 lighting samples](APX.csv)

The limits apply to individual measurements, with 150 draw calls and 220,000 triangles as the caps. The game stills come from a separate Linux player without profiling. These counters do not establish phone frame rate or thermal stability.

| View | Draw calls | Triangles |
| --- | ---: | ---: |
| Day 1 fixtures | 23–105 | 52,291–177,186 |
| ArRoute | 101 | 177,184 |
| EnRoute | 101 | 177,184 |
| Order | 24 | 52,291 |
| Overflow | 61 | 103,446 |
| Drained | 28 | 53,373 |
| Rows | 30 | 68,807 |
| Fig | 62 | 118,759 |
| BloomClose | 51 | 114,848 |
| PodsClose | 51 | 116,864 |
| GateSaeed | 77 | 166,369 |
| GateOmar | 105 | 158,290 |
| L-BAKE | 34–78 | 79,312–125,550 |
| L-DYN | 37–82 | 87,596–126,434 |
| L-MIX | 37–80 | 87,596–126,370 |

## Gate shot regression

The [previous player run](https://github.com/mqindil/G1/actions/runs/53041412497) passed both story sessions but exceeded the triangle limit in Omar’s reply. The reverse camera now excludes Saeed’s off-screen double. The isolated test also restores the pre-planting state to match the story and asserts that neither crop nor the tree is visible. Both changes affect the counts below.

| Shot | Previous triangles | Current triangles |
| --- | ---: | ---: |
| GateSaeed | 166,369 | 166,369 |
| GateOmar | 233,740 | 158,290 |

| Saeed | Omar and Hamza |
| --- | --- |
| ![GateSaeed](GateSaeed1280.png) | ![GateOmar](GateOmar1280.png) |

## Recording and phone review

[Recording checklist](recording.md) · [Take IDs](lines.csv) · [Drop-in instructions](../../../GrowingStreetUnity/ArtSource/VoiceInbox/README.md)

The 56 prior IDs are retained. The two additions are the neutral seed question and Teta's calendar line. All 116 language slots still use markers. Android TTS is the fallback while human recordings are pending. The cue and replay controls are tested in the player. Actual voice quality and sync require listening on device.

PR 4 is unmerged. MS-04 and GATE-04 remain open until the owner's phone report is reviewed.
