<#
.SYNOPSIS
Builds JAStudio.slnx, every sproj compiled, and tells its warnings: how many of each rule, most first, with how many are in
each sproj; then each warning, or with -Rule only those of the rules it names.

.DESCRIPTION
full-build.ps1, the Definition of Done, refuses any warning. This tells them while working, as it counts them: for working down
the rules turned off until they are fixed, under OFF ONLY UNTIL FIXED in .editorconfig, delete the rule's line, run this, and
fix what it tells.

It compiles every sproj (--no-incremental), as full-build.ps1 does: MSBuild reports a sproj's compiler warnings only in a build
that compiles it. It ends with the count, and exits 1 while there is any warning.

.PARAMETER Rule
The rules to tell the warnings of, such as CA2000, CA2213. Every rule by default.

.PARAMETER Counts
Tells only how many of each rule there are, not each warning.

.EXAMPLE
.\dev_scripts\the-warnings-of-every-sproj.ps1 -Counts

.EXAMPLE
.\dev_scripts\the-warnings-of-every-sproj.ps1 -Rule CA2000
#>
param([string[]] $Rule, [switch] $Counts, [string] $Configuration = 'Debug')
$Rule = @($Rule | ForEach-Object { $_ -split ',' } | ForEach-Object Trim | Where-Object { $_ }) # pwsh -File passes "CA2000,CA2213" as one string.

$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'WarningsOfTheBuild.psm1') -Force
$solution = Join-Path (Split-Path $PSScriptRoot -Parent) 'JAStudio.slnx'
$log = Join-Path ([IO.Path]::GetTempPath()) "jastudio-warnings-of-a-build-$(Get-Date -Format 'yyyyMMdd-HHmmss-fff').log"

try {
   # At most 8 of MSBuild's worker nodes, as full-build.ps1 builds.
   $said = @(dotnet build $solution -c $Configuration --no-incremental -maxCpuCount:8 (Get-TheArgumentsThatLogTheWarningsTo $log))
   if ($LASTEXITCODE -ne 0) { throw "The build failed:`n$(($said | Where-Object { $_ -match ': error ' } | ForEach-Object Trim | Select-Object -Unique) -join "`n")" }
   $every = @(Read-TheWarningsOfTheBuild $log)
}
finally {
   Remove-Item -LiteralPath $log -ErrorAction Ignore
}

$told = if ($Rule) { @($every | Where-Object Rule -in $Rule) } else { $every }
Format-TheWarnings $told -Counts:$Counts
"Warnings in JAStudio.slnx: $($every.Count)$(if ($Rule) { ", of which $($told.Count) of $($Rule -join ', ')" })."
if ($every.Count -gt 0) { exit 1 }
