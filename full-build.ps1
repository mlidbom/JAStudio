#!/usr/bin/env pwsh
# Full build: compile .NET, refusing any warning, run basedpyright and lint the Python code with ruff.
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
    #    Any warning fails it: JAStudio builds at the strictest analysis level, and the rules off are in .editorconfig
    #    (src/Directory.Build.props). .\dev_scripts\the-warnings-of-every-sproj.ps1 tells them while working.
    Write-Host "`n=== Building .NET ($Configuration) ===" -ForegroundColor Cyan
    Import-Module (Join-Path $ScriptDir "dev_scripts/WarningsOfTheBuild.psm1") -Force
    $warningsLog = Join-Path ([IO.Path]::GetTempPath()) "jastudio-full-build-warnings-$(Get-Date -Format 'yyyyMMdd-HHmmss-fff').log"
    try {
        dotnet build "JAStudio.slnx" -c $Configuration --no-incremental -maxCpuCount:8 (Get-TheArgumentsThatLogTheWarningsTo $warningsLog)
        if ($LASTEXITCODE -ne 0) { throw "dotnet build failed" }
        $warnings = @(Read-TheWarningsOfTheBuild $warningsLog)
    }
    finally {
        Remove-Item -LiteralPath $warningsLog -ErrorAction Ignore
    }
    if ($warnings.Count -gt 0) {
        Format-TheWarnings $warnings -Most 50 | Write-Host
        throw "The build has $($warnings.Count) warnings, and the Definition of Done allows none: fix them. .\dev_scripts\the-warnings-of-every-sproj.ps1 tells them."
    }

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
