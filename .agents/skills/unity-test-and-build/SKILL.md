---
name: unity-test-and-build
description: Verify Project Chameleon Unity changes through compilation, EditMode tests, PlayMode tests, controlled runtime checks, client builds, dedicated-server builds, and log inspection. Use after features or fixes, before reporting completion, or when diagnosing build failures.
metadata:
  short-description: Test and build Unity safely
---

# Unity Test and Build

## Verification ladder

Run the narrowest relevant check first:

1. Static inspection and compile.
2. Targeted EditMode test.
3. Targeted PlayMode test.
4. Relevant test suite.
5. Controlled scene verification.
6. Windows client build.
7. Linux dedicated-server build when networking/server code changed.
8. Multi-client test when network behavior changed.

Do not run expensive broad checks when a narrow failing test already provides the needed signal.

## Bug workflow

1. Reproduce.
2. Capture expected versus actual behavior.
3. Add a regression test when practical.
4. Apply the smallest fix.
5. Run the regression test.
6. Run the relevant suite.
7. Inspect logs and diff.

## Evidence

Record:

- Unity editor version.
- Test names and results.
- Build target and result.
- Scene or scenario used.
- Runtime logs.
- Network conditions when applicable.
- Known checks that were not run.

## Failure handling

- Do not hide warnings relevant to the change.
- Separate pre-existing failures from newly introduced failures.
- Do not claim a build passed when only compilation was checked.
- Do not modify tests merely to make them pass unless requirements changed.

## Completion format

```text
Verification
- Compile:
- EditMode:
- PlayMode:
- Client build:
- Server build:
- Runtime scenario:
- Not run:
```
