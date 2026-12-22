<#
.SYNOPSIS
Waits for CI's run on a commit of JAStudio, by default HEAD, and says how it ended: on a failure, the step that failed and, when it is the
specifications, why they failed.

.DESCRIPTION
Main's CI failed on every push for 2 1/2 days in December 2026 before anyone saw it: nobody looked once they had pushed. Run this after
pushing, in the background, and act on what it says.

GitHub starts a run for a push's last commit within seconds of the push. A push that changes nothing but .aigents starts none, as
ci.yml says: then, after waiting -SecondsForTheRunToStart, it says so and ends with exit code 2.

On a failure it prints the failing jobs and steps, and from the log the specifications' failures grouped by their message, as
run-the-specifications.ps1 prints them. Exit code 0 when the run succeeded, 1 when it didn't, 2 when no run started.

.EXAMPLE
.\dev_scripts\wait-for-ci.ps1
.\dev_scripts\wait-for-ci.ps1 -Commit 306cc61cc
#>
param(
   [string]$Commit = 'HEAD',
   [int]$SecondsForTheRunToStart = 120,
   [int]$MinutesForTheRun = 30
)

$ErrorActionPreference = 'Stop'
$repository = Split-Path -Parent $PSScriptRoot
$sha = (git -C $repository rev-parse $Commit).Trim()

function Get-TheRun {
   $runs = gh run list --repo mlidbom/JAStudio --workflow CI --commit $sha --event push --json 'databaseId,status,conclusion,url' | ConvertFrom-Json
   @($runs)[0]
}

<# The run once it has ended, or nothing after -MinutesForTheRun. It asks again and again, whatever goes wrong with one question, where
   gh run watch ended at the first error, such as a dropped connection, with the run still going. #>
function Wait-ForTheRunToEnd($runId) {
   $deadline = (Get-Date).AddMinutes($MinutesForTheRun)
   while((Get-Date) -lt $deadline) {
      $answer = gh run view $runId --repo mlidbom/JAStudio --json 'status,conclusion,jobs,url'
      if($LASTEXITCODE -eq 0) {
         $asked = $answer | ConvertFrom-Json
         if($asked.status -eq 'completed') { return $asked }
      }
      Start-Sleep -Seconds 30
   }
}

$waitedSince = Get-Date
$run = Get-TheRun
while(-not $run) {
   if(((Get-Date) - $waitedSince).TotalSeconds -ge $SecondsForTheRunToStart) {
      Write-Host "No CI run started for $($sha.Substring(0, 9)) in $SecondsForTheRunToStart s: was it pushed, and does it change more than .aigents?" -ForegroundColor Yellow
      exit 2
   }
   Start-Sleep -Seconds 10
   $run = Get-TheRun
}

Write-Host "CI's run for $($sha.Substring(0, 9)): $($run.url)"
$runId = $run.databaseId
$url = $run.url
$run = Wait-ForTheRunToEnd $runId
if(-not $run) {
   Write-Host "The run hasn't ended after $MinutesForTheRun minutes: $url" -ForegroundColor Red
   exit 1
}

if($run.conclusion -eq 'success') {
   Write-Host 'CI succeeded.' -ForegroundColor Green
   exit 0
}

Write-Host "CI ended: $($run.conclusion)." -ForegroundColor Red
foreach($failedJob in $run.jobs | Where-Object conclusion -ne 'success') {
   $failedSteps = @($failedJob.steps | Where-Object conclusion -eq 'failure' | ForEach-Object name)
   Write-Host "   $($failedJob.name): $($failedJob.conclusion), at $($failedSteps -join ', ')"
}

# The log's lines start with the job, the step and a time stamp, each followed by a tab.
$log = @(gh run view $runId --repo mlidbom/JAStudio --log-failed | ForEach-Object { $_ -replace '^[^\t]*\t[^\t]*\t\S+ ', '' })
$theFailures = [array]::FindIndex([string[]]$log, [Predicate[string]] { param($line) $line.StartsWith('The failures, by') })
if($theFailures -ge 0) { $log[$theFailures..($log.Count - 1)] | ForEach-Object { Write-Host $_ } }
else { $log | Select-Object -Last 40 | ForEach-Object { Write-Host $_ } }
exit 1
