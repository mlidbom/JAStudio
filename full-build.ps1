#!/usr/bin/env pwsh
# Full build: compile .NET, run basedpyright and lint the Python code with ruff.
# Use this as a pre-commit validation.
#
# For a fast build that only compiles .NET, run:
#   dotnet build JAStudio.slnx -c Debug

param(
    [string]$Configuration = "Debug"
)

$ErrorActionPreference = "Stop"
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Push-Location $ScriptDir

try {
    # 1. Build .NET, every project compiled: an incremental build skips the projects that didn't change, and with them their warnings,
    #    so a warning could stand in the code while the build reported none. It costs about 6 seconds (1.8 s against 7.5 s, 2026-11-18).
    #    At most 8 of MSBuild's worker nodes, not one for each logical processor: JAStudio builds no slower with 8, and the
    #    processors it leaves go to the other builds on the machine (timed 2026-11-29).
    Write-Host "`n=== Building .NET ($Configuration) ===" -ForegroundColor Cyan
    dotnet build "JAStudio.slnx" -c $Configuration --no-incremental -maxCpuCount:8
    if ($LASTEXITCODE -ne 0) { throw "dotnet build failed" }

    # 2. Run basedpyright
    Write-Host "`n=== Running basedpyright ===" -ForegroundColor Cyan
    if ($IsWindows -or (-not (Test-Path variable:IsWindows))) {
        cmd /c "$ScriptDir\basedpyright-wrapper.bat"
    } else {
        & "$ScriptDir/basedpyright-wrapper.sh"
    }
    if ($LASTEXITCODE -ne 0) { throw "basedpyright reported errors" }

    # 3. Lint the Python code with ruff, the venv's
    Write-Host "`n=== Running ruff ===" -ForegroundColor Cyan
    $ruff = if ($IsWindows -or (-not (Test-Path variable:IsWindows))) { Join-Path $ScriptDir "venv\Scripts\ruff.exe" } else { Join-Path $ScriptDir "venv/bin/ruff" }
    & $ruff check
    if ($LASTEXITCODE -ne 0) { throw "ruff reported problems: 'ruff check --fix' fixes most of them" }

    Write-Host "`n=== Full build succeeded ===" -ForegroundColor Green
}
finally {
    Pop-Location
}
