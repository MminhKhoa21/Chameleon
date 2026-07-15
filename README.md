# Project Chameleon

Offline prototype for Windows PC, built with Unity 6.0 LTS and URP. The current slice includes the Sprint 1 foundation and the Week 4 Hider/Seeker role prototype.

## Open and bootstrap

1. Install Unity `6000.0.79f1` with Windows Build Support.
2. Open this directory from Unity Hub and allow packages to resolve.
3. The project bootstrap creates the five scenes, graybox arena, materials, player prefab, and build scene list once scripts compile. It can also be rerun from **Chameleon > Bootstrap Sprint 1**. Use **Chameleon > Build Week 4 Role Prototype** to regenerate only the role-enabled arena.
4. Open `Assets/_Game/Scenes/02_PrototypeArena.unity` and enter Play Mode.

Controls: WASD / left stick to move, mouse / right stick to look, Left Shift / left-stick press to run, Space / south gamepad button to jump, `R` to switch between Hider and Seeker in the offline harness, and Escape to release the cursor. Hider uses a third-person camera; Seeker uses a first-person camera.

Run **Chameleon > Build > Windows Prototype 0.0.1** to create `Builds/Windows/Chameleon_Prototype_0.0.1.exe`.
