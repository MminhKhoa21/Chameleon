# Project Chameleon

Offline prototype for Windows PC, built with Unity 6.0 LTS and URP. The current slice includes the offline match loop and Week 6 environmental surface sampling.

## Open and bootstrap

1. Install Unity `6000.0.79f1` with Windows Build Support.
2. Open this directory from Unity Hub and allow packages to resolve.
3. The project bootstrap creates the five scenes, graybox arena, materials, player prefab, and build scene list once scripts compile. It can also be rerun from **Chameleon > Bootstrap Sprint 1**. Use **Chameleon > Build Week 6 Surface Sampling Prototype** to regenerate only the sampling-enabled arena.
4. Open `Assets/_Game/Scenes/02_PrototypeArena.unity` and enter Play Mode.

Controls: `R` selects Hider or Seeker while waiting, and Enter starts a round or rematch. WASD / left stick moves, mouse / right stick looks, Left Shift runs, Space jumps, and `E` samples the aimed surface as Hider during Hiding or Hunting. Escape releases the cursor.

Week 6 stores and previews the sampled `SurfaceId`; applying samples to six body zones is the Week 7 milestone.

Run **Chameleon > Build > Windows Prototype 0.0.3** to create `Builds/Windows/Chameleon_Prototype_0.0.3.exe`.
