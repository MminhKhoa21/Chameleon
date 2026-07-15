$ErrorActionPreference = "Stop"

Write-Host "Project Chameleon - installing selected GitHub game-dev skills for Codex..." -ForegroundColor Cyan

if (-not (Get-Command node -ErrorAction SilentlyContinue)) {
    throw "Node.js is required. Install Node.js LTS, reopen PowerShell, then run this script again."
}

if (-not (Get-Command npx -ErrorAction SilentlyContinue)) {
    throw "npx was not found. Reinstall Node.js LTS with npm included."
}

$skills = @(
    "unity-csharp-scripting",
    "unity-input-system",
    "unity-physics",
    "unity-animation",
    "unity-scriptableobjects",
    "unity-build-pipeline",
    "shader-programming",
    "physics-tuning",
    "level-design",
    "camera-systems",
    "game-ui-ux",
    "game-feel",
    "performance-optimization",
    "fps-shooter",
    "prototype-fast"
)

$npxArgs = @(
    "skills",
    "add",
    "gamedev-skills/awesome-gamedev-agent-skills",
    "-a",
    "codex"
)

foreach ($skill in $skills) {
    $npxArgs += @("-s", $skill)
}

Write-Host "Installing $($skills.Count) selected skills..." -ForegroundColor Yellow
& npx -y @npxArgs

if ($LASTEXITCODE -ne 0) {
    throw "GitHub skill installation failed with exit code $LASTEXITCODE."
}

Write-Host ""
Write-Host "Installed project custom skills:" -ForegroundColor Green
Get-ChildItem ".agents/skills" -Directory -ErrorAction SilentlyContinue |
    Sort-Object Name |
    ForEach-Object { Write-Host " - $($_.Name)" }

Write-Host ""
Write-Host "Done. Restart Codex, then run /skills." -ForegroundColor Cyan
