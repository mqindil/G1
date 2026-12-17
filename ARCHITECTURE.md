# Runtime and asset architecture

**17 December · V2** — [Current station implementation, acceptance checks and open decisions](docs/stations.md). The branch history gives the exact checkpoint for each station. Earlier plans below are historical.

## 17 December 2026 · What If recovery

DecisionPlayback owns nested enumerators. Optional stills allow four yielded frames and discard only a failed photo slot. Voluntary Simulation replays have a separate 22-second active playback budget using capped FilmDelta. On failure the comparison or tentative choice remains available. Waiting for a choice resets the outer 45-second timer. Suspension and manual pause do not advance playback. A required failure unwinds the driver and presents Play with the existing checkpoint. Only the original WatchOnce and CloseReview transitions record viewing and completion. These budgets depend on Unity continuing to advance frames.

## Archived plastic preview • base 2a647521d

Editor-only PlasticPreview builds a three-cut Timeline bound to the existing game camera through CinemachineBrain. The frame clock samples bottle and fish motion. Recorder or an explicit URP camera request exports numbered PNGs. All preview saves stay in the existing inspection store. Gameplay consequence path is unchanged.

## V3 • NILE • moving boats and river review • parent 39d373dc9

MaadiSkyline supplies the two mesh-local pivots to Distance.shader. Alpha tags select a path. Space.py checks full sweep bounds. RiverMotion.Sample uses the lesson clock and a constant-radius turn between the approach and exit. Simulation photographs the same frame without resetting the school.

## V3 • FIG • root clearance • parent 02089e962

GardenReach.CoverEdge defines practice and lesson coordinates. StrideTest reads Boulevard.bytes and projects the working end onto the final radial axis at each whole degree of tilt. Only fig cover redirects soil inward.

## V3 • PUMP • service trolley • parent 5c80fd0b9

GardenReach.HoseJoint supplies the same 34 local links to RecoveryYard and StrideTest. The first joint attaches to the outlet and the tail travels along the dock axis. The trolley and pusher share the absolute pose during paused lesson seeks.

## V3 • HOME-01 • HOME-02 • parent 11160745d

Bedroom retains the shared shell, baked static furniture and existing colliders. The adornments add no colliders. The Blender validation image lives outside Assets.

## V3 • STATE-01 • FILM-01 • parent 6c86aa2a8

DecisionPlayback.OptionalStill bounds only the nested snapshot renderer to four yielded frames and disposes it independently. The full educational film, watch flag and review commit remain owned by DecisionRun. A failed still leaves the comparison interactive.

## V3 • MAP-01 • STATE-01 • parent 177f48596

StorySpawn, GardenSpawn and MarketSpawn are shared by lobby preview and gameplay. PreviewCheckpoint positions the disabled lobby actor once on entry and uses the story survey. LeaveOverview restores the stand. UnlockedStages gates saved counts on ReadyForNextLevel.

## V3 • NAV-01 • STATE-01 • UX-01

StreetGuidance now shares PatioRoute, course and the dynamic ground mesh between story and single-player garden navigation. GardenRouting excludes the lobby and challenge. DistrictMap offsets orthographic pan about the moving pinch centre. RevisitOutcome runs through DecisionRun and Simulation without advancing Restoration. Comparison image repair keeps ReviewInput open.

## V3 • PUMP-01

The trolley owns the complete pump. DeployHose is relative to the dock and follows the demonstration clock. Control is reserved for Grandpa. The walker remains available for the separate final handover.

## V3 • MAP-01 • MAP-02 • NAV-01

GardenOverview projects the gameplay scene with the existing camera. DistrictMap keeps the illustrated station directory and supplies map gestures. The gameplay overlay cannot replace a mandatory story objective.

## Project boundary

The Unity root is GrowingStreetUnity. ProjectSettings/ProjectVersion.txt records 6000.0.58f2. The last verified cloud baseline used 6000.7.0f1. Packages/manifest.json pins Universal RP 17.0.4 and audio, IMGUI, physics and Android JNI modules 1.0.0. The lightweight repo relies on editor-generated defaults for other settings. Preserve the manifest, scene list and scene GUID. There is one enabled scene, Assets/Scenes/Courtyard.unity. Runtime geometry is constructed by code and packed assets. No external prefab pack is required.

Assets/Editor/StreetRenderSetup.cs creates StreetRenderer and StreetURP in Assets/Rendering plus Resources/Art/CourtyardLit.mat, applies them across quality settings and handles WebGL compilation. StreetEditor.cs provides project menu actions. Keep transient Library caches, machine settings, credentials, logs and exports out of source.

## V2 integration

- The house local axes use Bedroom.Origin. The two storeys share one rear wall plane. Walkable treads, foot support, landing points, minimap and ground ribbon use the same FlightZ and measured run. GardenReach.AlongRim removes inward horizontal movement before the capsule sweep.
- PatioRoute reserves the road except at the crossing. Straight tests every touched survey cell, FirstTurn checks continuous departure, and NeighbourhoodTraffic plus MovePlayer reserve the crossing at runtime. The camera and edge hint never own the destination transform. MaadiSkyline still emits four distant batches.
- Restoration derives RiverToken and AtRiverBranch from the v1 fields. StreetDecisions drives nested Film and Review iterators through DecisionPlayback. Active playback has a watchdog. ReviewInput owns the unlimited choice wait. StreetInspection injects input through the normal hit areas and shadows saves only in development.

## Runtime ownership

All paths below are in Assets/Scripts. The partial GardenGame MonoBehaviour is launched after Courtyard loads. Awake loads the interface and adventure. EnsureGarden constructs a single shared scene. Update dispatches input, interaction and CharacterController movement. LateUpdate poses actors and frames the view. OnGUI paints IMGUI controls within the safe area. busy blocks conflicting commands during action coroutines. No server or personal account is required in the game.

| Files | Responsibility |
| --- | --- |
| CourtyardArt, StreetDetails, Bedroom, RecoveryYard, Orchard | Scene geometry, material cache and static batching, room, kiosk, sorting, pump and tree |
| Canopy, MaadiSkyline, Limestone, CourtyardPot, Boulevard, StreetMesh | Plants, skyline and Nile, surfaces, packed geometry and colored procedural meshes |
| FamilyRig, FamilyWalk, Stride, StrideSamples, GardenReach, CourtyardCharacter | Skinned residents, two-link reach, stride sampling, contact and clothing |
| StreetWalks, NeighbourhoodTraffic | People and traffic separated from the play space |
| GardenGame, GardenActions, GardenCamera | Controller, sockets, approach, strokes, water jets, guarded camera arm, first-person view |
| AdventureScreens, MaadiLobby, StreetInterface, GardenGuide, GardenOverview, DistrictMap | Profile, screens, menus, controls, bag, radar, live camera overview and ten-stop illustration |
| Restoration, StoryJourney, PatioRoute | Pure serializable progress, guarded transitions, save/checkpoint orchestration, goal and 25 cm routing grid |
| StoryGarden, StoryFilm, StoryHud, StoryArabic | Tutorial camera, overlays, actions and shaped Arabic atlas lookups |
| StreetGuidance | First walk, family introductions, projected labels and continuous route mesh following the same course as the radar |
| StreetDecisions, WasteJourney, StreetOutcomes | Neutral destination stills, supervised pump, service handoffs, review, isolated stand-ins, film history and safe return |
| GardenAtmosphere, DayCycle, GardenBean | Ambient sound, changing sky, windows and plant growth |
| LunchRound, MarketTrip | Two-lunch choices, gate and market access |

The controller operates in metres with Y up. The Nile is west, nursery north-west, blue tap east and market south. Patrols are defined in StreetWalks. New colliders must be included in the path survey and tested with stride and camera clearance. Cache reusable effects. Batch only static objects. Keep moving props, interactive models and changing materials outside static groups.

## Route, equipment and review boundaries

StreetGuidance joins the outdoor PatioRoute survey with house links and samples the flight at tread heights. StoryHud projects that course. Destination placement uses the mission object independently. Space.py can export two equipment layouts for the same solver in StoryTest. The survey does not emulate the Unity physics scene.

The adult travels with the existing cart and connects the hose after docking. The pump and clean tap have distinct state. GardenReach supplies contact dimensions shared by the tool rig, lesson and model checks. FamilyWalk lowers the pelvis before solving both legs for ground-level work. Raised bean beds retain their original reach.

ReviewInput in StreetNavigation.cs is shared by Update and Pointer. StreetDecisions runs nested decision sequences, excludes wait time from its playback limit and restores the saved state through Home if a film fails.

## Save contract

The December extension retains version 1 and all task numbers. The field guide defaults to zero for old profiles. A fresh start enters 1, family introductions use 8–10 and 11 means finished. The separate street.gps preference controls ground markers. The waterPlan field is valid only during Pump. Zero requests a decision, 1 targets Grandpa, 2 targets the lookout and 3 requires Grandpa at the equipment.

The pendingReview field is one-based. Values 1–4 record completed deliveries and 5 records completed pumping. The seen mask uses four bits shared by the five decisions. The two contaminated-water choices address bit 3. The review checkpoint gates the next action. Loading an interrupted comparison restores the summary after a recorded film. A voluntary replay operates on temporary scene objects. A failed route returns the player to the station or observer position and reconstructs props from saved state.

PlayerPrefs uses street.maadi.v1 and street.maadi.v1.previous. The serializable world stores version, task, sorted bit mask, carried ID, delivered count and current choice. TaskId values must keep their serialized numbers. Add explicit migrations before changing their interpretation. One six-bit mask retains item identity. Delivery order is paper, bottles, film, then tank. Awards are derived from irreversible progress. Rebuild visual objects after a completed transition. The in-flight action is replayable. Camera pose and exact footsteps are transient.

Legacy keys include street.completedStages, bed0 through bed2, water, seeds, day, harvest, street.plantObservations, street.language and street.maadiLanguage. Do not clear saves. Real-world observation, adventure, virtual time and two-player turns have distinct rules. A clone restores the game source. A device's PlayerPrefs remain local.

## Dependencies and provenance

| Material | Location and regeneration | Terms and gaps |
| --- | --- | --- |
| Family meshes | Resources/Maadi/Hamza, Omar, Grandma, Grandpa, Walker, Vendor .bytes. Run ArtSource/family.py with NumPy and SciPy when editing | Procedural authoring code in repo. No separate project-wide redistribution grant assumed |
| Motion curves | StrideSamples.cs via ArtSource/locomotion.py using Blender 4.3. Original GLB is unnecessary for play | KayKit Character Animations 1.1 by Kay Lousberg, CC0 per source header. Original URL, pinned mirror and SHA-256 in the script |
| Environment | Boulevard.bytes via Blender ArtSource/boulevard.py. Clay.bytes via pottery.py. Weather.bytes via weather.py. Five Maadi shaders under Resources | Preserve generated assets and source together. Check script imports before regenerating |
| Fonts and text | Manrope and Barlow Condensed TTF, Arabic images, MarketAR and StoryAR. Noto Kufi Arabic Bold for offline shaping with Pillow and RAQM | Bundled OFL notices in Assets/manrope-OFL.txt and barlow-condensed-OFL.txt. The build consumes Arabic rasters without a system font |
| Illustrations | Navigation.svg, market.py, portraits.py, Resources/Maadi PNG and JPG, ArtSource/Legacy | Inkscape, ImageMagick and Python are offline tools. Inherited District, Tools and texture image origins require owner confirmation for wider distribution |
| Audio | Resources/Maadi/Bloom, Click and LeavesRustle plus Resources/Sound/pour and step WAV | Shipped files are in the project. Original creator and licensing evidence are not fully documented |
| Engine and tests | Unity packages via manifest, separate .NET 8 console harness and Python 3 checks | Editor access and platform modules need their own authorized installation. Console tests do not require a Unity license |

No large model download is required to play the existing game. Small generated binaries remain in ordinary Git. For future large, changing binaries use a narrowly scoped LFS pattern before adding files, verify quota, commit .gitattributes and confirm a clean LFS checkout. Avoid retroactive migration or rewriting history.

PatioRoute reuses its reverse path field when the goal cell and expanded obstacle mask match. Only the sliding door is omitted for advance planning inside the room. The physical collision and door interaction stay active. A checkpoint serializes the prior validated in-memory record before advancing. RuntimeCheck under ArtSource is an optional compile-only .NET project outside the player.

The optional v1 harvestedLater and packedLater flags start false. MarkLaterVisit requires both missions and is idempotent. The subsequent normal Save call flushes these flags with the corresponding legacy harvest or lunch keys. They never change points. The local duel cannot set them.

## Villa circulation and markers

Bedroom.Shell uses the existing scaled facade. Bedroom.Hall and Furnish work in world metres. The stair slope follows the 17 wooden treads. The controller walks the slope while FamilyWalk samples tread tops. HouseLinks joins the two storeys to the outdoor survey without changing serialized task IDs. Arrival, sleep and door checks include height. MarkerAnchor addresses the interaction object, while Goal is the standing point and LeadPoint is used only for direction. The radar zooms to the villa and door while the large map keeps the garden destination. GardenFocus separates the nearby interaction from the pinned site. Pickup locks a target until collection. Deliberately collecting another nearby item retains the original free ordering.


## Lessons and inspection

LessonSequence owns the ordered clip, framing, phase, result and objective binding. StoryLessons drives the tool socket without any wrist, reusable equipment, litter, pump, orchard and water stream. One temporary set of neutral samples is released after the collection lesson. Each entry poses its current step from scratch. SyncProps reconstructs the checkpoint after a preview. Only the existing StoryGarden coroutine checkpoints the introduction. Pickup, sort, use and delivery still require their original interactions. No lesson cursor is serialized.

StreetInspection is excluded from production players. In the Editor or a development player the nested preferences store redirects all GardenGame reads and writes to memory before LoadAdventure for a named inspection. Normal sessions delegate to UnityEngine.PlayerPrefs. Use the same path for any new save keys. The Editor window supplies a one-session scenario. Command-line sessions work without the window. See BUILD_GUIDE.

The lobby draws the same DistrictMap route in preview and full-screen modes. Only the latter registers station hit areas. StreetNavigation.Opens guards release against cancellation and any drag. Inventory inspection keeps the equipped mesh on its original transform, rotates it in camera space and restores the normal grip and actor on exit. No additional render texture or camera is allocated.

BedLessons borrows the existing crop meshes and basket builder. A temporary bed covers the saved bed during practice previews. The result cursor replays each shot from its local time, then holds the outcome. Practice binds the three viewing flags to sowing, harvest and lunch respectively. They track viewing only. Saves, growth and harvesting still belong to the original game. Local challenge time excludes teaching by keeping automatic introductions out of timed turns.

Generate only Hamza with `python3 ArtSource/family.py --only Hamza` from GrowingStreetUnity. The other residents retain their packed meshes. Shoulder and hip blends use the original bind coordinates. Stair cycles blend toward two treads per cycle. Stride.StairSupport projects both ends of the sole to the high side of a step. GardenActions can add a reach-limited left brace while watering or filling with a free second hand.
