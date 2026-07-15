---
name: unity-project-bootstrap
description: Initialize, inspect, or repair the Project Chameleon Unity 6 LTS URP repository. Use for project creation, folder structure, package setup, serialization settings, Git/Git LFS setup, lab scenes, or clone reproducibility. Do not use for ordinary gameplay feature work.
metadata:
  short-description: Bootstrap Unity project safely
---

# Unity Project Bootstrap

## Goal

Create a reproducible Unity project without breaking GUIDs, package locks, or unrelated assets.

## Workflow

1. Inspect:
   - `ProjectSettings/ProjectVersion.txt`
   - `Packages/manifest.json`
   - `Packages/packages-lock.json`
   - existing `Assets/_Game` layout
   - `.gitignore` and `.gitattributes`
2. State the exact setup change and success criteria.
3. Make the smallest required changes.
4. Validate project structure, package resolution, compilation, and asset references.
5. Review the diff for unexpected scene, prefab, package-lock, or `.meta` changes.

## Project baseline

Prefer:

```text
Assets/_Game/
├── Art
├── Audio
├── Config
├── Core
├── Gameplay
├── Networking
├── Prefabs
├── Rendering
├── Scenes
├── Tests
└── UI
```

Initial scenes:

```text
00_Boot
01_MainMenu
02_PrototypeArena
03_CamouflageLab
04_NetworkLab
```

## Safety rules

- Pin the Unity editor version.
- Use Visible Meta Files and Force Text serialization.
- Never edit `.meta` GUIDs manually.
- Never upgrade Unity or packages as a side effect.
- Preserve `packages-lock.json`.
- Do not generate speculative module folders or asmdefs.
- Do not commit `Library`, `Temp`, `Logs`, `Obj`, or builds.
- Use Git LFS only for actual large binary assets.

## Verification

Report:

- Editor version.
- Packages added or changed.
- Files created or changed.
- Compilation result.
- Project reopen or batch validation result.
- Any unresolved warnings.
