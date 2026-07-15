---
name: unity-performance-audit
description: Profile and optimize Project Chameleon client, rendering, physics, memory, server tick, or network bandwidth. Use for FPS drops, GC spikes, excessive draw calls, material leaks, RenderTexture memory, physics cost, unstable dedicated-server simulation, or high Photon traffic. Do not use for speculative optimization without measured symptoms.
metadata:
  short-description: Profile Unity performance
---

# Unity Performance Audit

## Rule

Measure before changing code.

## Establish the scenario

Record:

- Scene and match phase.
- Number of players.
- Build type and target hardware.
- Resolution and graphics settings.
- Network topology and simulated conditions.
- Duration of capture.
- Expected performance target.

## Inspect client

- Main thread frame time.
- Render thread.
- GPU frame time.
- GC allocations per frame.
- Managed heap growth.
- Draw calls and SetPass calls.
- Active materials and material instances.
- Physics and Animator cost.
- RenderTexture count and memory.
- Expensive per-frame searches or component lookups.

## Inspect server

- Simulation tick duration.
- Tick overruns.
- Physics cost.
- Allocations per tick.
- Player count scaling.
- Log volume.
- CPU and memory growth across repeated rounds.

## Inspect network

- Bytes per tick per player.
- Networked property frequency.
- RPC count and payload.
- Repeated unchanged state.
- Texture or oversized payload mistakes.
- Disconnect/reconnect behavior.

## Optimization rules

- Fix the measured bottleneck, not a nearby guess.
- Preserve gameplay and authority semantics.
- Prefer removing work before micro-optimizing it.
- Avoid pooling unless allocation evidence justifies it.
- Do not lower quality blindly without a configurable target.
- Keep before/after captures under the same scenario.

## Report

```text
Baseline
- ...

Bottleneck
- ...

Change
- ...

After
- ...

Tradeoffs
- ...
```
