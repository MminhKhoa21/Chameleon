---
name: unity-gameplay-feature
description: Implement or fix a Project Chameleon offline gameplay feature in Unity, including player movement, cameras, roles, match state, weapons, elimination, spectator, gameplay UI, pose, or wall interactions. Use when the task changes player-visible gameplay outside the specialized camouflage or Photon networking workflows.
metadata:
  short-description: Build Unity gameplay features
---

# Unity Gameplay Feature

## Workflow

1. Locate the current scene, prefab, scripts, tests, and input actions.
2. Write acceptance criteria in observable terms.
3. Identify the smallest component boundary that can own the behavior.
4. Implement without unrelated refactors.
5. Add or update EditMode/PlayMode tests when practical.
6. Verify in a controlled scene.
7. Review the diff and runtime log.

## Architecture rules

- Match state transitions are explicit:
  `Lobby → RoleReveal → Hiding → Hunting → PostMatch → Rematch`.
- Avoid one large `GameManager` containing unrelated systems.
- Prefer focused components and explicit serialized dependencies.
- Cache stable component references.
- Avoid allocations and scene searches in per-frame paths.
- Keep presentation separate from authoritative gameplay state.
- Do not introduce Photon types into offline gameplay unless the networking phase requires them.

## Unity asset rules

- Do not reserialize unrelated scenes or prefabs.
- Do not modify third-party assets.
- Preserve `.meta` files and serialized field names when migration is not part of the task.
- When renaming serialized fields, use a safe migration strategy.

## Verification

At minimum:

- Unity compilation succeeds.
- Acceptance behavior is demonstrated.
- Relevant test passes or the absence of a test is explained.
- No new relevant console errors.
- Diff contains no unrelated formatting or asset churn.
