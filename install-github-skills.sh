#!/usr/bin/env bash
set -euo pipefail

if ! command -v node >/dev/null 2>&1; then
  echo "Node.js LTS is required." >&2
  exit 1
fi

skills=(
  unity-csharp-scripting
  unity-input-system
  unity-physics
  unity-animation
  unity-scriptableobjects
  unity-build-pipeline
  shader-programming
  physics-tuning
  level-design
  camera-systems
  game-ui-ux
  game-feel
  performance-optimization
  fps-shooter
  prototype-fast
)

args=(
  skills add
  gamedev-skills/awesome-gamedev-agent-skills
  -a codex
)

for skill in "${skills[@]}"; do
  args+=( -s "$skill" )
done

npx -y "${args[@]}"

echo
echo "Done. Restart Codex, then run /skills."
