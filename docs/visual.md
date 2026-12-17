# Sunlit Maadi · 18 December 2026

Continue on feature/maadi-restoration from C12 4813ad0. Resolve each full SHA with `git log --format="%H %s" -- docs/visual.md`. See [station acceptance](stations.md) for session limitations. Use the courtyard for daytime materials and the dark view for matching lights. The map illustration has conflicting numbers. The appendix and playable anchors govern. No change to v1 or What If. No Unity or APK capture here. Each block uses the reference Android development compile against 2021.3.33 modules and PhoneUI, without Unity 6 import, shader compilation, measurements or visual signoff.

## A · Lighting

Four points on the existing day clock, cooler fill at night, sunset lamp fade, softer sunlight and a local reflected-light approximation under both gate lamps using the existing paving pass. No additional lights or shadow maps. Reference build, Space, PhoneUI and C01–12 model checks passed. Growing Street → Inspect Courtyard → CourtyardLight steps 1–4 capture morning, afternoon, sunset and night from the same position. On phone walk to the garden gate, then finish fig watering and follow Sleep. Inspect windows, doorway, walking shadows and the morning return.

## B · Warm limestone, market joinery and foliage

Parent `89fb8f8375c502f3a68dbc6060c1f526b3872e47`. Blender rebuilt the existing packet, adding 1,800 compressed bytes. Matching gold and ivory canvas and scallops, crate returns, warm stone, rough loam and plaster, reduced metal and glass gloss, shaded palm colours. Space, 6,408 trips, 129,600 shoe placements and tool clearance passed. No collider changes. Walk through the arch to the market, rotate both ways, check canopy seams, shadow contact and crate edges.

## C · Refine Hamza and shared portrait shading

Parent `4471faec7bf92dfa02221a2dc6e14d8e6c156d5c`. Updated the face, hair, hoodie, hands and shoulder seams without changing the rig. [Blender inspection](validation/hamza-blender.jpg) uses the exported mesh with approximate materials, not Unity. Reference C# compile, PhoneUI, Space and StrideTest passed. Rechecked shoe clearance and tool poses after seam corrections. On phone choose Hamza, walk, turn, stop and water the fig. Inspect cheek and eyelid shading, backpack straps, planted soles and grip. Repeat with Omar. NPC improvements here are shared portrait and shader changes only.

## D · Clear the third-person sight line and strengthen the route

Parent `ffbc66d7eef81ab557ced281e6dd5e41128b08b5`. Forward shader screen-door fade for canopy and Family surfaces on the boom, with the near-player region reserved. No control, camera transform or shadow pass changes. Reference compile, PhoneUI, Space, StrideTest passed including 6,408 route trips. On phone enable the route, orbit near foliage and a bystander then switch camera and open Map. Check gold line, dark rim, stable character and no fade in other views. Shader compilation, occlusion and GPU cost need Unity.
