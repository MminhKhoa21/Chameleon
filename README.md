# Project Chameleon

Offline prototype for Windows PC, built with Unity 6.0 LTS and URP. The current slice includes the Sprint 1 foundation, Hider/Seeker roles, and the Week 5 offline match loop.

## Open and bootstrap

1. Install Unity `6000.0.79f1` with Windows Build Support.
2. Open this directory from Unity Hub and allow packages to resolve.
3. The project bootstrap creates the five scenes, graybox arena, materials, player prefab, and build scene list once scripts compile. It can also be rerun from **Chameleon > Bootstrap Sprint 1**. Use **Chameleon > Build Week 5 Match Prototype** to regenerate only the match-enabled arena.
4. Open `Assets/_Game/Scenes/02_PrototypeArena.unity` and enter Play Mode.

Controls: `R` selects Hider or Seeker while waiting, and Enter starts a round or rematch. WASD / left stick moves, mouse / right stick looks, Left Shift / left-stick press runs, Space / south gamepad button jumps, and Escape releases the cursor. Hider uses a third-person camera; Seeker uses a first-person camera.

Run **Chameleon > Build > Windows Prototype 0.0.2** to create `Builds/Windows/Chameleon_Prototype_0.0.2.exe`.
