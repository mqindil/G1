# MS-04 · Batch 8 · Unity player review

[Draft PR 4](https://github.com/mqindil/G1/pull/4) · [Tested game 33db2be8](https://github.com/mqindil/G1/commit/33db2be86605b9547fdce0f99801c0dcdb0bff8c) · [Unity](https://github.com/mqindil/G1/actions/runs/53184192301) · [.NET](https://github.com/mqindil/G1/actions/runs/53184192316) · [Archived APK test](https://github.com/mqindil/G1/actions/runs/53179071794) · [دليل الموبايل](phone.md)

Both connected Day 1 routes and cold restarts passed. The owner still needs to review the art and approve any further Android build. No Android retry, merge, gate closure or MS-05 work.

## Faces

The sheets use actual Linux Unity player frames. The legacy crops come from Cover.jpg and Lobby.jpg on main. The three supporting adults have no direct portrait in the originals, so their rows use the closest adult style reference. Batch 6 uses its previous surfaces and shader. Each pair on the right uses the new rig under matching light and camera settings.

![Legacy art, Batch 6, neutral and smile for nine portraits](Faces.jpg)

Hamza progresses from round cheeks and bright eyes to a longer face with straighter brows, a narrower jaw and a closed smile. Omar has a higher forehead, shorter nose and chin, round eyes and a gap in the grin. Teta's smile narrows her eyes and lifts her cheeks. Gedo has softer drooping lids, a fuller white moustache in both detail levels and a small tilted smile. Saeed raises one corner, Walker has angular brows and a short open smile, and Neighbour has hooded eyes and a closed smile. The approved clothes, hijab, hair and body proportions remain.

**Visual review.** The difference between the youngest and oldest pupils reads more clearly than the two adjacent ages. Omar and Teta are the strongest departures from the shared smile. The key art still has softer gradients around the nose and cheeks and finer hair. Gedo's moustache silhouette looks angular at this distance, and it hides part of the worried mouth. Check his brows and speech at phone size.

![Surprise, worry, speech and mid-blink in the Unity player](Expressions.jpg)

The first three columns show the strengthened poses at full weight. The last freezes the in-game lid movement at 63%. The surprised eyes are particularly pronounced on Omar. The dialogue frames below show normal framing in both language modes.

![Gate dialogue during both connected playthroughs](Dialogue.jpg)

## Movement and visibility

[Watch the 33.6-second movement clip](Motion.mp4) · [Grade 1 times](G1-motion.csv) · [Grade 6 times](G6-motion.csv) · [Original CI evidence](https://github.com/mqindil/G1/actions/runs/53184192301/artifacts/18420312759)

The silent clip shows the pump lesson, moving trolley and bed transition in that order for each grade. It uses the staging side camera and 420 consecutive frames across six excerpts. Each frame represents 80 ms of game time and plays for 80 ms at 12.5 fps. No interpolation. This measures animation timing only.

Gedo walks to the equipment and pushes with a shorter stride. The longer handle puts him 12.4 cm farther from the trolley while he holds it. Hamza pivots into the bed from a seated position. Contact monitoring uses active triangle indices to ignore hidden equipment and scans all referenced vertices for these two contacts. The opening test waits 22 frames before tapping. The old frame-12 warning did not recur. The watchdog recognizes stamp, What If, comparison and gate dialogue transitions separately with the existing 440-frame limit.

| Connected route | Penetration | Gedo sliding | Hamza movement flags | Objective ray hits | Restart |
| --- | ---: | ---: | --- | --- | --- |
| [Grade 1 Arabic](G1-checks.txt) | 0 | 0 | 2996, 3005 | 1 Cedar, 3 Standing water | Pass |
| [Grade 6 English](G6-checks.txt) | 0 | 0 | 2938 | 1 Cedar, 4 Standing water | Pass |

The remaining movement flags coincide with sitting and turning the legs onto the bed. The captured frames show no clear penetration. The shift onto the mattress is quick and still merits a device check. All line-of-sight flags target the objective. No camera, fall, stuck or scene voice flags appeared. Check the opening, marker visibility, grip, sliding and mattress contact in the phone guide.

## Home garden at sunset

![Matched original and warmer home garden soil](Sunset.jpg)

The study stays in this garden at sunset. The revised surface brings back the red-brown tone while retaining a smoother texture. The matched view moves from 78 draws and 126,104 triangles to 81 and 132,296. Across the [Day 1 samples](APX-Day.csv) and [lighting views](APX.csv), peak draws were 107 at GateOmar and peak triangles were 177,156 on the route. These are separate maxima within the 150 and 220,000 limits. Mobile pacing and thermals remain unmeasured.

## Android hold

[Failure log, exact test output, fallback coverage and installation precautions](signing.md). The exact error from [run 53169166297](https://github.com/mqindil/G1/actions/runs/53169166297) was

```text
2027-01-01T17:14:02.7360161Z ##[error]Process completed with exit code 1.
```

The log does not establish which assertion exited. The old active workflow remains untouched. The revised verifier passed a read-only test on the archived MS-03 APK and fixtures. Future signer compatibility is unknown. Leave the existing installation and data intact. A different valid signer requires a separate device only.
