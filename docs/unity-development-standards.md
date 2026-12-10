# Unity development standards

## Code and review
- Keep input, character movement, garden rules, and HUD rendering separate. Extract one responsibility at a time from GardenGame, preserving save keys, keyboard and touch controls, and Arabic and English behavior.
- Use descriptive C# names and consistent formatting. Keep gameplay data separate from presentation. Avoid adding dependencies unless the project benefits from a measured or demonstrated improvement.
- Cache component and asset references. Avoid repeated allocations, object creation, string formatting, and asset loading in Update, LateUpdate, and OnGUI. Update counters and labels when their values change.
- Keep generated Unity Library, Temp, Logs, and build output out of source control. Commit Unity .meta files alongside their assets.

## Art
- Keep original SVGs for simple icons and logos. Use transparent sprites in the current runtime HUD, with consistent padding and silhouettes. Group small sprites in an atlas when profiling shows texture switches matter.
- Use raster assets for detailed illustrations and textures. Set size and compression by actual screen usage and platform. Review Arabic readability and icon silhouettes in the landscape HUD on a phone.
- Model scenery and characters as reusable meshes and prefabs. Share materials, simplify distant meshes, and use simple colliders. Compare memory and draw calls before adopting mesh combining or instancing.

## Performance and release review
- Establish a baseline on a representative Android phone and in a supported WebGL browser. Record device, resolution, build ID, median and 95th-percentile frame time, peak memory, time to reach the garden, and download size. A provisional mobile target is stable 30 fps (33.3 ms per frame).
- Compare the same sequence: open the garden, walk and turn, open the bag, plant and water. Use Unity Profiler and Frame Debugger to investigate regressions before lowering visual quality. Verify the actual release build as well as the profiling build.
- For this garden, first measure scene creation, HUD allocations, scenery draw calls, and shadows. Preserve URP and WebGL build settings that have already run successfully unless a replacement is verified.

## References
- [Unity 6: Choose a draw-call optimization method](https://docs.unity3d.com/6000.0/Documentation/Manual/optimizing-draw-calls-choose-method.html)
- [Unity 6: Graphic and font assets preparation](https://docs.unity3d.com/6000.0/Documentation/Manual/best-practice-guides/ui-toolkit-for-advanced-unity-developers/graphic-and-font-assets-preparation.html)
