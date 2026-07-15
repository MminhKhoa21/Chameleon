---
name: unity-camouflage-system
description: Design, implement, debug, or optimize Project Chameleon's environmental camouflage mechanics. Use for CamouflageSurface, stable SurfaceId data, raycast sampling, body-zone material application, MaterialPropertyBlock usage, pose, wall-stick, camouflage serialization, or preparing camouflage state for multiplayer.
metadata:
  short-description: Build camouflage gameplay
---

# Unity Camouflage System

## MVP order

Implement in this order:

1. Stable `CamouflageSurface.SurfaceId`.
2. Raycast sampling with layer, distance, and line-of-sight constraints.
3. Sample preview.
4. Six body zones.
5. Material Property Block rendering.
6. Pose.
7. Wall-stick.
8. Network validation.
9. Free UV painting only after closed alpha.

Do not jump directly to RenderTexture free painting.

## Logical state

Use compact logical data:

```text
BodyZone + SurfaceId
```

The environment and every client resolve `SurfaceId` to presentation data.

Do not synchronize full textures.

## Rendering rules

- Reuse shared materials.
- Apply per-player values with Material Property Block.
- Do not instantiate a material for every paint action.
- Avoid CPU texture reads in frame loops.
- Keep color-space handling consistent.
- Separate gameplay state from visual blending.

## Wall-stick validation

Check:

- Role and player state.
- Maximum distance.
- Surface normal and allowed angle.
- Collision clearance.
- Snap position and rotation.
- Attach cooldown.
- Reliable detach.
- No per-frame rebuild of a skinned MeshCollider.

## Network preparation

Even in offline code:

- Use stable IDs, not Unity object references, as durable state.
- Keep request validation separable from presentation.
- Ensure the same state can be reconstructed for a late-joining client.

## Verification

- Each body zone changes independently.
- All zones reset correctly.
- Shared materials are not mutated globally.
- No material leak across repeated rounds.
- Wall-stick cannot place the player inside geometry.
- The same `SurfaceId` produces deterministic presentation.
