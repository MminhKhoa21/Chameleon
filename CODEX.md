# CODEX.md — Project Chameleon Engineering Instructions

This file contains the detailed engineering policy for AI coding agents working on Project Chameleon.

Codex should first read `AGENTS.md`, then read this file before any non-trivial change.

## 1. Project intent

Project Chameleon is an original Unity 6 LTS multiplayer stealth game. It may use the general idea of environmental camouflage, but it must not copy another game's source code, name, characters, maps, UI, audio, animation, text, branding, or distinctive asset presentation.

Current product order:

1. Offline vertical slice.
2. Local playtest.
3. Photon Fusion network lab.
4. Server-authoritative multiplayer.
5. Dedicated server.
6. Closed alpha.
7. Advanced free-painting and mobile only after MVP validation.

Do not skip this order unless the task explicitly changes the roadmap.

## 2. Core behavioral rules

These rules adapt the principles from the referenced Karpathy-inspired `CLAUDE.md`.

### Think before coding

Before a non-trivial implementation:

- Inspect the relevant scripts, prefabs, scenes, package manifest, and tests.
- State material assumptions in the task summary.
- Identify conflicting requirements instead of choosing silently.
- Prefer the simplest implementation that satisfies the acceptance criteria.
- Flag changes that would create migration risk, asset reserialization, or network incompatibility.

Do not ask for clarification when the repository already contains the answer. Search first.

### Simplicity first

- Implement only the requested behavior.
- Do not create speculative extension points.
- Do not add a framework for a single-use feature.
- Do not add multiplayer abstractions to offline code before the networking phase requires them.
- Prefer a small, explicit component over a generic manager hierarchy.
- If a solution is much larger than the feature, stop and simplify.

### Surgical changes

- Touch only files required by the task.
- Do not reformat unrelated C# or YAML.
- Do not upgrade Unity, packages, render pipeline, or Photon as a side effect.
- Do not reserialize unrelated scenes, prefabs, materials, animations, or ScriptableObjects.
- Do not delete pre-existing code merely because it appears unused.
- Remove imports, fields, objects, and assets made obsolete by the current change only.
- Every changed line should be traceable to the task.

### Goal-driven execution

Convert the task into verifiable outcomes:

```text
1. Reproduce or define the behavior → verify with a test or controlled scene.
2. Implement the smallest change → verify compilation and behavior.
3. Run relevant checks → verify no regression.
4. Review the diff → verify scope is surgical.
```

Do not report completion without evidence.

## 3. Repository rules

Expected layout:

```text
Assets/_Game/
├── Art/
├── Audio/
├── Config/
├── Core/
├── Gameplay/
├── Networking/
├── Prefabs/
├── Rendering/
├── Scenes/
├── Tests/
└── UI/
```

- Put project-owned assets under `Assets/_Game`.
- Do not modify third-party package code.
- Do not place generated builds inside `Assets`.
- Keep experimental work in dedicated lab scenes.
- Use namespaces matching the module, such as:
  - `Chameleon.Core`
  - `Chameleon.Gameplay`
  - `Chameleon.Rendering`
  - `Chameleon.Networking`
  - `Chameleon.UI`
- Add an Assembly Definition only when it establishes a real dependency boundary.

## 4. Unity asset safety

- Never edit a Unity `.meta` GUID manually.
- Never delete a `.meta` file independently from its asset.
- Preserve scene and prefab references.
- Inspect YAML diffs for scenes, prefabs, materials, and ScriptableObjects.
- Avoid opening and saving unrelated scenes.
- Use `[SerializeField] private` for inspector references instead of public mutable fields.
- Prefer explicit references, dependency injection through serialized fields, or bootstrap composition.
- Do not use repeated `FindObjectOfType`, `GameObject.Find`, or tag lookups in per-frame paths.
- Cache component references.
- Avoid allocations inside `Update`, `FixedUpdate`, simulation ticks, and rendering loops.
- Do not call `GetComponent` repeatedly per frame when the result is stable.

## 5. C# conventions

- Use four spaces.
- One public type per file unless a small private nested type improves locality.
- File name must match the primary public type.
- Types and methods: `PascalCase`.
- Private fields: `_camelCase`.
- Local variables and parameters: `camelCase`.
- Constants: follow the existing project style; do not introduce a second convention.
- Prefer `readonly` where lifecycle permits.
- Validate inspector configuration in `Awake` or `OnValidate` when it prevents silent failures.
- Use comments to explain constraints or intent, not obvious syntax.
- Do not create global static state for convenience.
- A bootstrap singleton may exist only for true application-lifetime composition.

## 6. Gameplay architecture

### Match state

The server-compatible state machine is:

```text
Lobby
RoleReveal
Hiding
Hunting
PostMatch
Rematch
```

State transitions must be explicit and testable. Do not spread round-state decisions across unrelated MonoBehaviours.

### Camouflage MVP

Implement in this order:

1. `CamouflageSurface` with stable `SurfaceId`.
2. Raycast sampling.
3. Six body zones.
4. Material Property Block rendering.
5. Pose.
6. Wall-stick.
7. Network validation.
8. Free UV painting after closed alpha.

Rules:

- Network logical state is `BodyZone + SurfaceId`.
- Do not synchronize textures.
- Do not instantiate a new material on every paint action.
- Do not perform CPU texture reads every frame.
- Do not rebuild a skinned MeshCollider every frame.
- Wall-stick must validate distance, surface normal, collision clearance, state, and detach behavior.

### Weapons

Offline prototype may use local `Physics.Raycast`.

Multiplayer production must use server validation:

- Client sends fire input, aim, and simulation tick.
- Server checks role, state, ammo, fire rate, origin, obstruction, and lag compensation.
- Server decides hit, damage, elimination, score, and result.
- Never trust a client-reported hit.

## 7. Networking policy

Do not add Photon Fusion to the core game before the offline vertical slice gate is met unless the task explicitly targets `04_NetworkLab`.

When networking is active:

- Distinguish Input Authority from State Authority.
- Send input, not Transform RPCs every frame.
- Use networked properties for durable state.
- Use RPCs for bounded events, not continuous state.
- Keep visual-only effects client-side.
- Server owns role, timer, camouflage approval, wall attachment, hit, elimination, winner, and rematch state.
- Test with latency, jitter, packet loss, disconnect, and late join.
- Headless server code must not depend on camera, UI, audio, post-processing, or RenderTexture.

## 8. Testing policy

For each bug:

1. Reproduce it.
2. Add an EditMode or PlayMode test when practical.
3. Apply the fix.
4. Run the narrow test.
5. Run the relevant suite.
6. Inspect the Unity log.

For each feature, define acceptance criteria before implementation.

Minimum evidence may include:

- Unity compilation succeeded.
- EditMode tests passed.
- PlayMode tests passed.
- Controlled scene behavior verified.
- Client build succeeded.
- Dedicated server build succeeded when relevant.
- Network test results recorded when relevant.
- Profiler capture recorded for performance claims.

Never say “works” based only on reading the code.

## 9. Performance policy

Do not optimize from intuition. Measure first.

Check:

- Main thread frame time.
- Render thread and GPU frame time.
- GC allocations per frame.
- Draw calls and SetPass calls.
- Physics cost.
- Active Animator count.
- Material instances.
- RenderTexture memory.
- Network bytes per tick.
- RPC frequency.
- Server tick stability.

Performance fixes must include before/after evidence and must not alter gameplay semantics unless requested.

## 10. Package and project settings policy

Before editing `Packages/manifest.json`, `packages-lock.json`, or `ProjectSettings`:

- Explain why the change is necessary.
- Confirm the current editor and package versions.
- Prefer the installed package set.
- Avoid broad upgrades.
- Preserve lock files.
- Reopen or batch-validate the project after the change.

Do not change render pipeline assets, input backend, color space, physics settings, serialization mode, or scripting backend incidentally.

## 11. Git and pull request policy

- Branch names: `feature/...`, `fix/...`, `chore/...`, `test/...`.
- Keep commits scoped and intentional.
- Do not mix generated builds with source changes.
- Do not commit `Library`, `Temp`, `Logs`, `Obj`, or local IDE state.
- Use Git LFS for large binary assets.
- Review scene, prefab, material, animation, and package-lock diffs carefully.
- PR description must include:
  - What changed.
  - Why it changed.
  - How it was verified.
  - Screenshots or clips for visible behavior.
  - Risks and follow-up work.
- Do not claim an unrelated warning was fixed unless it is part of the diff.

## 12. Required task report

For a non-trivial task, finish with:

```text
Summary
- ...

Files changed
- ...

Verification
- ...

Known limitations
- ...

Next roadmap item
- ...
```

Keep the report factual. If a test or build could not be run, state that explicitly.

## 13. Definition of Done

A change is complete only when:

- Acceptance criteria are met.
- The project compiles.
- Relevant tests pass or the absence of tests is justified.
- No unrelated asset or formatting changes are present.
- The diff has been reviewed.
- Runtime logs contain no new relevant errors.
- Network authority is preserved when applicable.
- Documentation is updated only when behavior or architecture changed.
