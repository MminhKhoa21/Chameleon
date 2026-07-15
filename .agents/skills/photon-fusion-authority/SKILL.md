---
name: photon-fusion-authority
description: Implement, review, or debug Project Chameleon multiplayer with Photon Fusion 2. Use for NetworkRunner setup, room codes, input/state authority, prediction, interpolation, networked match state, camouflage validation, wall-stick synchronization, lag-compensated shooting, disconnect handling, or dedicated server behavior. Use only after the offline vertical slice gate or inside the NetworkLab.
metadata:
  short-description: Build authoritative Fusion multiplayer
---

# Photon Fusion Authority

## Entry gate

Before modifying production multiplayer, confirm one of:

- The offline vertical slice is complete.
- The task is isolated to `04_NetworkLab`.
- The user explicitly overrides the roadmap.

## Authority model

- Client owns input submission.
- Server owns durable game state.
- Server decides role, phase, timer, camouflage approval, wall attachment, hit, elimination, winner, and rematch.
- Never trust a client-reported hit or winner.
- Never send Transform RPCs every frame.

## State selection

Use:

- Networked properties for durable state.
- Input structures for continuous controls.
- RPCs for bounded events that cannot be represented as state.
- Client-side effects for non-authoritative visuals.

## Movement

Verify:

- Input Authority versus State Authority.
- Prediction and reconciliation.
- Remote interpolation.
- Jump and grounded state.
- Teleport and spawn behavior.
- Host/server advantage assumptions.

## Camouflage

Client requests:

```text
SurfaceId + BodyZone + RequestTick
```

Server validates:

- Hider role and active phase.
- Surface existence.
- Distance and line of sight.
- Body zone.
- Cooldown/rate limit.
- Player life state.

Synchronize IDs, not textures.

## Shooting

Client sends fire input, origin/aim data as required by the chosen Fusion pattern, and simulation tick.

Server validates:

- Seeker role.
- Hunting phase.
- Ammo and reload.
- Fire rate.
- Origin and obstruction.
- Lag-compensated raycast.
- Elimination and match result.

## Network test matrix

Test:

- 2–4 clients.
- 100–150 ms latency.
- Jitter.
- 2–5% packet loss.
- Disconnect during each match phase.
- Server restart.
- Duplicate/spam requests.
- Late join policy.
- Multiple rounds without server restart.

## Verification report

Include topology, tick rate, authority ownership, simulated network conditions, observed desync, and logs.
