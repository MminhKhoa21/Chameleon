# Repository Guidelines

## Project Structure

Project-owned Unity content belongs under `Assets/_Game`. Use the existing module folders: `Core`, `Gameplay`, `Rendering`, `Networking`, `UI`, `Tests`, `Scenes`, `Prefabs`, `Art`, `Audio`, and `Config`. Do not edit third-party package source. Keep experimental systems in dedicated lab scenes.

Read `PROJECT_PLAN.md` for roadmap and architecture. Before any non-trivial task, read `CODEX.md`; it is the canonical engineering policy.

## Build and Test Workflow

Inspect `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json` before changing packages or project settings. Use the Unity Editor version pinned by the repository. Run the narrowest relevant EditMode or PlayMode tests, then the applicable suite. For gameplay changes, verify behavior in a controlled scene. For network changes, test multiple clients with latency and packet loss. Never report success without test, build, log, or runtime evidence.

## Coding Style

Use C# with four-space indentation. Public types and methods use `PascalCase`; private fields use `_camelCase`. Prefer `[SerializeField] private` inspector fields, cached component references, explicit dependencies, and small components. Avoid per-frame allocations, repeated scene searches, speculative abstractions, and unrelated refactors.

## Unity Asset Safety

Do not edit `.meta` GUIDs manually. Do not reserialize unrelated scenes, prefabs, materials, animations, or ScriptableObjects. Review YAML and package-lock diffs carefully. Never commit `Library`, `Temp`, `Logs`, `Obj`, or generated builds.

## Gameplay and Networking

Complete the offline vertical slice before integrating production multiplayer. Camouflage MVP uses stable `SurfaceId` values and six body zones; do not synchronize textures. In multiplayer, the server owns role, timer, camouflage approval, wall attachment, shooting, elimination, winner, and rematch. Never trust client-reported hits or send Transform RPCs every frame.

## Commits and Pull Requests

Use scoped branches such as `feature/...`, `fix/...`, `test/...`, or `chore/...`. Keep diffs surgical. PRs must describe the change, rationale, verification, visible evidence, risks, and known limitations.


## Agent Skill Selection

Project-local skills live under `.agents/skills`. Prefer the specialized Project Chameleon skill whose description matches the task. External GitHub skills are supporting references only. When guidance conflicts, follow `CODEX.md` and the repository's pinned Unity/package versions.

Before Sprint 1 work, use `unity-project-bootstrap`. Do not use `photon-fusion-authority` until the offline vertical slice is complete or the task is explicitly isolated to `04_NetworkLab`.
