Zar3a, MS-04 batch 7 on feature/zar3a-ms04 (draft PR #4). This is one combined message and supersedes my separate unsent prompts. Start from the latest branch head; this review is based on f7b97ab2. Combine related changes into as few free CI runs as possible to save credits.

A. Review of batch 6
Approved overall. The fig now has broad lobed leaves and a raised basin, fava flowers and pods are visible, both seed choices start neutral, the puzzle icons are clear, the sprouts are easier to see, and the Uncle Saeed gate scene is present. Unity and .NET checks passed, both connected playthroughs passed, and the map brightness explanation is accepted. Keep these improvements.

Fix or verify these remaining points:
1. End of Day 1 state. In G6-Complete1280 and G1-Complete1280, after the child has sorted all items, planted, watched the weeks montage and received the Green Key, the HUD still shows «ظرف عمر» / "Omar's envelope" and 0/4, with «ارجع لنقطة التجميع» in Arabic and "Go to the bins" in English. Verify whether this is a stale objective or a regression, including after closing and reopening the game. The child should see a clear end-of-day state that matches across both languages.
2. Green Key timing. In both connected logs, the Green Key stamp capture appears only after the weeks montage, although V4 gives the Green Key stamp as the C01 reward for cleaning the drain. Check when the reward is actually granted and shown, and align it with V4. The reward card says «اعتني بشجرتك» even though it appears after the weeks montage; check that its wording fits the moment it appears.
3. Character and plant clearance. In G6-Complete1280 the player character's face is covered by the fig leaves while standing at the edge of the fig basin. In G1-Complete1280 the character stands at the same edge. When control returns after the montage, place Hamza and Omar somewhere clear of the mature plants, and keep the gameplay camera from hiding the hero behind plants.
4. Dialogue framing. The large dialogue panel hides most of the characters' bodies and gestures in G1/G6-Saeed and G1/G6-Omar. Reduce its height or adjust the framing so Saeed's gesture and the boys' upper bodies are visible, while keeping text readable on a landscape phone in both languages.
5. Plants and soil. The fava pods are now visible but are very large, bright yellow-green and look pasted onto the front of the stalks. Make them slightly smaller and more natural in color, position and attachment, keeping them readable on a phone. The fig leaves are quite flat and overlap each other, with very thick, pale veins; add gentle curvature and separate them. The furrows look like flat-topped rectangular planks sitting on the ground; blend their edges into the surrounding soil. Keep the approved growth timeline (rocket before fava, flowers before pods).
6. Watering and drainage. In WaterMeter, G1-Water1280 and Drained1280, the panel covers the lower furrow, and in G1-Water1280 the watering can is mostly cut off at the right edge. Keep both rows and the water action visible during watering and draining. The excess water in Overflow1280 looks like an opaque light-blue surface; make it read more like water.
7. Earlier leftover language note. story_labels.py still has «املأ من الحنفية النظيفة» alongside the agreed Egyptian form «املا من الحنفية النضيفة». Unify this and check for other old labels that still show formal Arabic spellings. Sync the recording checklist if any recorded line changes.
8. Face quality, the highest-priority art item. I find the in-game faces unappealing; the faces in the original pre-V4 key art on main were much better (GrowingStreetUnity/ArtSource/Legacy/Cover.jpg and Lobby.jpg). Compare them with G6-Omar1280, GateSaeed1280 and G6-Complete1280. The current faces look flat and stiff: small features with little shape, almost no eyebrow or eyelid definition, weak nose and mouth forms, no cheek or lip shading, and neutral expressions. Hamza in particular looks pale and expressionless next to Omar. Use the legacy key art as the face-style reference (warm, appealing, expressive stylized faces with larger readable eyes with highlights, clear eyebrows, soft cheek and nose shading, friendly mouths), adapted to real-time 3D; do not copy the 2D images. Apply it to Hamza (all 3 grade variants), Omar, Teta, Gedo, Uncle Saeed and other visible NPCs, using painted face textures, normal detail, soft face shading, blinking, and a few blendshape expressions (smile, surprise, worry, talking mouth) in dialogue and cutscenes. Keep the approved body proportions, head ratios, hair, clothing and Teta's hijab, and stay within budget. Deliver close-up before/after portraits of every character from the actual Unity player, plus one dialogue shot.
Earlier notes that are resolved should stay as they are: approved character designs and proportions, Teta's hijab, restored plaster walls, tree canopies, and the more readable digging clods. Record the optional softer tree-canopy edges as a later polish item.

B. Debug-only Developer Tools
Add an in-game Developer Tools layer to debug builds only, fully stripped from release builds, opened by a hidden gesture such as a 3-finger long press. The goal is to let me test on my phone and send one complete report.
1. Live overlay (toggle): FPS and frame-time graph (average, 1% low), draw calls, triangles, SetPass calls, RAM/VRAM used, battery temperature or thermal state, current scene/station/day/grade/language. If Android does not expose a metric, report it as unavailable.
2. Collision and clipping monitor: log and flash a marker when the camera clips into walls or props, when any character's mesh penetrates walls, furniture, or other characters, when a character gets stuck or falls through the floor, and when an object blocks the view of the hero or the current objective. Store a timestamp and position for each event.
3. Animation and cutscene check: log missing or broken animation states, T-poses, sliding feet (moving without a walk animation), and cutscene skips or desyncs between voice and subtitles. Mark checks that are heuristic or cannot be verified.
4. Jump menu: jump to any day, station, cutscene, grade (1 to 6), and language (AR/EN); toggle a free camera; replay the current cutscene. Use a separate test profile for these jumps so my normal saved progress is preserved.
5. Bug button: one tap captures a screenshot plus the last 30 seconds of stats and events, with an optional text note.
6. Report export: export the 10-minute soak test and the full session log as one file (stats summary, all events, screenshots, Console errors/warnings, device model, Android version, GPU, resolution, build commit) through the Android share sheet. Keep "Copy report" as a fallback. Show a small export button on screen at all times in debug builds, not only after 10 minutes. Keep reports local until I choose to share them.
7. Add the same clipping and camera-occlusion checks to the automated CI playthrough, and report counts in each batch.
Keep performance cost near zero when hidden. This message authorizes one fresh debug APK through the free build path at the end of this batch, because my current diagnostic APK predates the Day 1 changes. Keep the same application identifier and compatible signing so it installs over the previous build without losing saves. Send the artifact link and a short guide in simple Egyptian Arabic on opening the tools, running the test, and sending the report.

C. Art-director test, one scene only
Take full art-director freedom on one scene only: the home garden at sunset. Make it professional, beautiful, chic, visually comfortable and modern, with the highest quality you can achieve within the mobile budget. You may choose the lighting, atmosphere, materials and small details yourself. Preserve the approved character designs, the approved story, existing functions and save data. Prioritize the repeated soil texture and simple plant surfaces if they are the biggest visual weakness.
Keep this test separable so it can be reverted. Deliver one matched before/after pair from the actual Unity player, plus the performance numbers for that view. Do not spread it to other scenes until I review it.
For this batch, critique the actual Unity screenshots yourself before sending them to me, and fix what you can find.

D. Repository handover
I will probably continue from another account in a few days. Any new account must understand the whole project from the repository alone.
1. Save the attached visual polish package (zar3a_visual_polish_package.zip) under docs/visual-polish/. Label it as a reference: I previously found some of its AI-generated character and place images too obviously AI, and the start screen and menus were not good enough, so they are not to be copied directly.
2. Add the current owner decisions to DECISIONS.md and save this prompt, including the earlier review history in section E below, as a review history. Current decisions: ZAR3A_V4_MASTER.md and Appendix A are the main reference, with the later owner decisions recorded in this section; keep Unity 6 URP and the approved story and implemented functions; free path only (GitHub Actions + GameCI) unless I approve a paid service; human recordings of Egyptian Arabic voices are planned, with placeholders and TTS until they arrive; the developer tools and the single-scene art test above; a short phone test of about 10 minutes at the end of each milestone; cutscenes are built with each day and their final polish comes later; never merge PR #4 or close MS-04 until my phone test report is reviewed.
3. Make HANDOVER.md the single starting point: where we are, what is finished, what is approved, what remains open, the latest tested commit, the latest APK, and the exact next step. Update it at every batch.
4. Fix the conflicting entry points. README.md on feature/zar3a-ms04 still calls feature/maadi-restoration the active branch. AGENTS.md and PROJECT_STATE.md still describe MS-02 as active. AGENTS.md also has an old cross-account recovery section pointing to feature/maadi-restoration. Put the current active branch feature/zar3a-ms04 and the V4 authority first, and mark older instructions as historical. Do the same for other status files that contradict the current state, and separate current open issues from old ones in KNOWN_ISSUES.md.
5. The default branch main is outdated, and PR #1 and PR #4 are still open drafts. Document the full branch and PR chain (MS-01 through MS-03 are merged into feature/zar3a-ms01; MS-04 is on feature/zar3a-ms04) and recommend a safe way to give new accounts a correct entry point. Do not change the default branch or merge anything without my approval.
6. The repository is public. Do not commit credentials, signing keys, children's data, or private phone reports.

Constraints and delivery
Stay within 150 draw calls and 220,000 triangles, and aim for 30 FPS on a mid-range Android phone in landscape. Run Unity and Blender, inspect the actual results, and fix errors iteratively; do not edit blindly. Use only free tools and free CI. Keep TTS and placeholders until my human voice recordings arrive. Do not start MS-05, do not merge PR #4, and do not close MS-04 or GATE-04 until my phone test report is reviewed.
Reply with the PR link, CI links, matched before/after screenshots, the debug APK link, and the Arabic guide. Stop there for my review and phone test.

E. Earlier review history, for the repository record only
Do not reapply old instructions that conflict with the current ones above. Record the following superseded reviews as historical.

Historical review 1:
Review of PR #3: strong progress. Performance (82 draw calls, 120k tris) and Hamza's 3 grade variants are approved in principle. Ground, carpet and dirt materials are good. Before GATE-03 art lock, on the same branch, fix ONLY:
1. Foliage: bougainvillea is made of small cubes and the sunset trees are chunky green blobs. Rebuild them per the foliage spec in GRAPHICS_SPECIFICATIONS.md (sculpted canopy clusters with soft/transferred normals, leaf cards where needed, painterly color variation), within budget.
2. The adult character in the sunset shot (Gedo/Teta) is faceless and unfinished. Bring all visible family characters to the same quality level as Hamza (face, hair, clothing detail, natural proportions).
3. Garden bench and paving: replace the box-like bench and flat tile squares with properly shaped, textured props (bevels, wood/limestone materials).
4. Hamza: soften the stiff arm/hand pose and blocky limbs (relaxed idle pose, slightly rounder limb shapes), without changing his approved look.
5. Head proportions: Hamza's head reads too big, especially on older variants. Target head-to-body ratio: grades 1–2 about 1:5, grades 3–4 about 1:5.7, grades 5–6 about 1:6.5. Reduce curly hair volume by ~10–15%. Keep his face and look.
6. Bunduq: in the title/lobby it stands on the open stamp book edge; perch it on the table surface or book spine so it doesn't look like it's floating or clipping.
7. Keep the "Development Build" watermark only in debug builds, never in release.
Keep the performance budgets. No new video. Do not start MS-04 and do not merge PR #3. The phone test is pending from the owner. Reply with updated PR link, CI run, and before/after screenshots of the sunset house, courtyard and characters.

Historical review 2:
Review of updated PR #3 (Blender previews): characters approved: head proportions, hair, relaxed hands, Teta, Gedo, and Omar as the younger 6-year-old brother. Bougainvillea, arch and bench approved.
Remaining before GATE-03:
1. Tree canopy: still chunky low-poly blobs, and there are dark/black square artifacts on the leaves (likely bad UVs, normals, or an alpha/texture issue). Fix the artifacts and soften the silhouette per the foliage spec (more clusters, smaller leaf masses, soft normals, painterly color variation), within budget.
2. CI is stuck in the GitHub queue. Check for a concurrency group, cancelled or duplicate runs, or runner labels blocking it, and re-run. Once it passes, post the Unity in-engine screenshots (sunset house, courtyard, lobby, characters in scene) and the final performance numbers.
Do not start MS-04 and do not merge. The phone test is still pending from the owner. Reply with the PR link, CI run, and in-engine before/after screenshots.

Historical review 3:
Review of PR #3 in-engine screenshots: MS-03 art is approved. Merge PR #3 into the working branch.
Phone test: the owner will do it later, before MS-04 is closed. Build one debug APK artifact now, keep the in-game 10-minute test and "Copy report" button working, and send the APK link.

Then start MS-04 / VP-04 (Game Feel & Day 1) per ZAR3A_V4_MASTER.md and VISUAL_POLISH_ROADMAP.md, in small batches with CI screenshots. Include these two small polish notes:
1. Upper-floor house walls are flat white. Add painted plaster texture, subtle grime/edge variation and trim detail, within budget.
2. Teta's hijab looks thick with hard edges in close-up. Soften the edge bevels and thin the silhouette slightly, keeping her look.
Respect budgets and public-repo license rules. No video unless needed for animation review. Do not close MS-04 until the owner's phone test report is reviewed. Reply with the PR link, CI run, APK link and before/after screenshots.

Historical review 4:
Review of PR #4, MS-04 batch 1 (1948f391): do not approve this batch as is. CI passed and performance is within budget (peak 82 draw calls, 126,170 triangles), but the Unity screenshots in docs/ms04-review show regressions against the approved MS-03 baseline (8680341).
1. Upper-floor walls: the "after" Upper shot is flatter than the "before" shot, which already showed visible plaster texture. Restore at least the previous level of detail and make the painted plaster, subtle wear and trim readable in bright morning light, while keeping the new skirting. The ceiling in this room is also blown out to near-white in both shots; reduce the overexposure if you can do so without changing the approved lighting elsewhere.
2. Teta's hijab: the original teal layers and distinct cream inner border have been replaced by a blurred gradient. Restore the approved colors and a clean, distinct cream border, and only soften the edge bevels and slightly thin the silhouette. Check both the near and far versions of the model.
3. The Grandma before and after captures use different framing. Capture all comparisons from identical cameras and lighting.
4. The exterior Veranda shot shows almost no change. Check that the upper exterior walls keep consistent detail.
Refine the fix yourself and review the actual Unity screenshots against the approved baseline before posting. Include the correction in your next small batch without blocking the planned Day 1 and game-feel work. Preserve all other approved art, stay within budgets, and use only the free CI path. Do not merge PR #4, and do not close MS-04 until my phone test report is reviewed. Reply with the PR link, CI run and matched before/after screenshots.

Historical review 5:
Review of PR #4, MS-04 batch 2 (020c4790): this batch fixes the previous wall and hijab regressions. Keep the restored plaster, trim and teal scarf with its cream border, and continue with Day 1 C01-C02, tool feedback and bilingual narration. Include these two small fixes in the next batch:
1. Day 1 digging: soil now detaches independently from the scoop, but the clods are much smaller and darker than in MS-03 and blend into the ground and the trowel. Make them readable from the normal gameplay camera on a phone with slightly larger, irregular clods and a soil tone that still looks natural, for both digging and covering. Do not return to the pale round balls.
2. Teta's hijab: the new dark teal lining forms a heavy, uneven gap between her face and the cream border, mostly on the right side of the image, in both near and far meshes. Narrow and soften it so the scarf sits naturally against her face without bringing back the exposed ear fragments.
Refine both yourself and review actual Unity screenshots against the approved baseline. Preserve the rest of the approved art, stay within budgets, and use only the free CI path. Do not merge PR #4, and do not close MS-04 until my phone test report is reviewed. Reply with the PR link, CI run and matched before/after screenshots, including a digging capture from the normal gameplay camera.

Historical review 6:
Review of PR #4, MS-04 batch 3 (4d643b1b): approved overall. Teta's hijab lining and cream border are good, the letter intro screen and per-tool instructions are good, and performance is within budget.
Next batch:
1. Digging clods are still hard to read from the normal gameplay camera. Increase size/count slightly and add a brief lighter soil puff or dust so the scoop action reads on a phone, keeping natural soil color.
2. Voiceover: Android TTS will likely not sound Egyptian. Keep it only as a fallback. Build a pipeline for pre-recorded Egyptian Arabic and English voice clips (one file per line, keyed to the dialogue IDs, compressed for mobile), with placeholder clips for now. Do not add any paid service or secrets. List free options for producing the clips in your report and wait for my choice.
3. Continue completing Day 1 C01 and C02 per V4.
Preserve approved art, stay within budgets, free CI only. Do not merge PR #4 and do not close MS-04 until my phone test report is reviewed. Reply with the PR link, CI run, and matched before/after screenshots.

Historical review 7:
Review of PR #4, MS-04 batch 4 (3dcbebb7): good progress. Digging clods and dust now read well, the Day 1 puzzles and the moisture meter work, and the voice pipeline is ready. Fix these in the next batch:
1. Plant growth realism (V4 science rule): fava beans and rocket appear fully leafed the moment they are sown, and both use the same leaf mesh. Show sown seeds/soil first, then sprouting over in-game days per V4's corrected timeline (rocket sprouts noticeably faster than fava), with distinct leaf shapes (fava: oval leaflets on a thick upright stem; rocket: lobed rosette leaves).
2. Fig sapling reads as a generic bush. Use broad lobed fig leaves on a woody stem.
3. Planting-order puzzle: the correct card is highlighted from the start, so the puzzle solves itself. Highlight only as a hint after a wrong attempt or after the grade-based hint delay.
4. Full Maadi map is at 142/150 draw calls. Bring it down with comfortable headroom (target 120 or less) without visible quality loss.
5. Dialogue consistency: use one Egyptian Arabic form throughout (e.g. «الجوانتي» everywhere instead of «القفازات», and «النضيفة» everywhere). Review all 56 lines for consistent colloquial spelling. Fix English "Watch the adult" to a natural line like "Watch Grandpa from a safe distance".
6. Voiceover: plan for human recordings of the Egyptian lines with a free phone recorder (Fossify Voice Recorder) plus Audacity cleanup. Prepare a simple recording script/checklist per character from lines.csv with file names, and a drop-in folder, so clips can be added without code changes. Keep placeholders and TTS as a fallback until real clips arrive.
Then run a connected full Day 1 playthrough (C01 to C02) and capture key screenshots. Preserve approved art, stay within budgets, free CI only. Do not merge PR #4 and do not close MS-04 until my phone test report is reviewed. Reply with the PR link, CI run, and matched before/after screenshots.

Historical review 8:
Review of PR #4, MS-04 batch 5 (8eec3067): approved overall. Correct germination order (rocket day 6, fava day 12), distinct plant shapes, the puzzle no longer reveals the answer, map draw calls down to 102, unified dialogue, and connected Day 1 PASS for G1 AR and G6 EN. Next batch:
1. Fig sapling: leaves are still small and oak-like. Use larger, broad palmate fig leaves (3 to 5 rounded lobes) on the woody stem. Replace the flat dark disc around it with a shallow soil basin with a raised rim.
2. Fava maturity: the claimed pods are not visible in Rows1280. Mature fava should be taller and upright with grey-green oval leaflets, white flowers with a dark spot before pods, then visible pods. Add a close capture of each stage.
3. Order puzzle icons: "Dig a hole" shows a brown bar and "Lower the roots" shows a leaf. Use clear icons (shovel/hole, roots going into a hole, soil over roots, trowel for loosening).
4. Seed choice: both options are valid, so don't pre-highlight "Sow fava beans" in amber. Use equal styling until the child picks.
5. Fix the camera angles that partly hide the sprouts, and finish the Uncle Saeed cinematic.
6. Confirm the brightness difference between batch 4 and 5 shots is capture-only, not a lighting regression.
Then continue the remaining MS-04 scope. Keep budgets, free CI only, and keep TTS/placeholders until my human voice recordings arrive. Do not merge PR #4 and do not close MS-04 until my phone test report is reviewed. Reply with the PR link, CI run, and matched before/after screenshots.
