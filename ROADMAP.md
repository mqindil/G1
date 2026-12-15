# Delivery roadmap

## Corrective checklist • baseline 61e6098

Section numbers follow the final brief in MASTER_PROMPT. Checked boxes indicate implemented source with external checks. Visual acceptance, URP import and Android are tracked separately.

- [x] 1. Lobby improvements
- [x] 2. Lobby map preview and full-screen map
- [x] 3. Navigation guidance, arrows and mini-map
- [x] 4. Progressive onboarding
- [x] 5. Character and NPC introductions
- [x] 6. Text and instructional UI
- [x] 7. House interior and architecture
- [x] 8. Garden restructuring
- [x] 9. Village identity and distant environment
- [x] 10. Gate, street and exterior destinations
- [x] 11. What If and environmental choice system
- [x] 12. Specific consequence scenarios
- [x] 13. Grandpa assistance and pump interaction
- [x] 14. Cutscenes and animation-first educational quality
- [x] 15. Hand, tool and first-person interaction fixes
- [x] 16. Planting and soil visual logic
- [x] 17. Critical What If freeze and progression blocker
- [x] 18. Coherent mission flow
- [ ] 19. Focused QA and acceptance criteria
- [x] 20. Execution order, resource efficiency and persistent progress

## Current acceptance gate

Source 93f5ffb passed the clean external checks. For section 19, start with ReviewTouch, RetryToPlant and FigPractice. Then verify the remaining views, motion probes, both player journeys and landscape device performance in Unity. The owner handles the Android build separately. Keep the remaining village stops provisional.

## Current milestones

| Priority | Work and status | Exit test |
| --- | --- | --- |
| Recovery | Fetched source 93f5ffb passed a clean checkout. Repeat Recovery.py after changes. | Fresh clone at the remote SHA, complete metadata, no credentials, reproducible checks |
| Teaching | Seven animated previews with a numbered cursor, pause and practice | Confirm visual comprehension, object contact, old saves and no rewards from previews |
| Lobby | Five live previews, second-tap confirmation, movable equipment and isolated inspection entries in source | Check landscape cutouts, feet, equipment, cancel and return on a phone |
| A | Upstairs bedroom, stair flight, hall, door, camera, state and fixed destination in source | Walk out in both views, leave the route, recover around a person and return through the doorway |
| B | Cleaning and supervised water collection in source | All six pickups in arbitrary order, wrong tray retained, interrupted carry restored, tank sealed |
| C | Tree actions, animated lessons, dusk, sleep and weeks in source | Require each tool and clean dose. Check first-person framing, body-to-bed contact and continuing care |
| D | Adult assistance and four disposal decisions with shared simulations in source | Try both routes for every material, check no remote reward, no forced replay or accidental second delivery |
| E | Stateful world, scoring, legacy profiles and progression in source | Restart at each transition, restore previous good state after corrupt input, verify later effects and isolated duel |
| F | External geometry, compile and model tests passed at baseline. Unity player and release validation pending | Compare with the earlier package and record device performance, upgrade and visual results |
| Classroom | Pending teacher review | Check comprehension without adult hints, accessibility for younger readers, local disposal assumptions, and the optional seven-day observation |

## Following the first level

1. Keep the bean-care loop, harvest, lunchbox, free garden and local challenge playable. Verify that the planted tree and earlier results are visible during later visits. Resolve any save migration regression before adding more content.
2. Detail the remaining story pairs with the project owner and classroom material. The provisional sequence in GAME_DESIGN.md awaits approval. Share world state and delayed feedback. Extend task IDs without renumbering saves. Give each new stop an outcome, a safe retry and an observable change.
3. Keep levels 4–10 locked until their activities exist and are tested. Extend the same map and tool architecture. Revisit intelligent resource use, mobile draw calls and gesture conflicts before increasing density.
4. Before wider distribution resolve licensing gaps, package identity and signing continuity. Preserve offline play. No paid deployment or purchases were authorized.

The first delayed results are implemented at stops 2 and 3. Verify them in the nursery and journal in both languages and after restart. Further water activities should build on the specialist pickup.
