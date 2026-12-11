<#
.SYNOPSIS
Runs the solution's specifications, and keeps every failure's name, message and stack trace in a report, with what the rest of
the machine was doing meanwhile.

.DESCRIPTION
Builds JAStudio.slnx, then runs dotnet test on each of its specification projects at once, each writing its TRX results file to
a folder of its own, in a run folder of its own under .spec-runs in the checkout. From the results files it writes report.md there:
how many specifications passed and failed in each project, and for each failure its full name, its message and its stack trace. A
failure that happens once under the full, parallel run, such as a race, can then be looked into afterwards; dotnet test's console
output gives only its name.

A specification project that leaves no results is named in the report, and fails the run unless -Filter is given, under which a
project may have no specification the filter matches. A single dotnet test of the whole solution would write every project's TRX file
to one folder, named by the second the project's run started, and projects starting in the same second overwrote each other's
files: a run reported 4 of the 8 projects and didn't say so. A project whose dotnet test fails with no failed specification in its
results, as when its test host crashes, is named too, and fails the run, filter or not.

With -Times, it runs the suite that many times in a row, building only before the first, and the report says how many of the
runs each failing specification failed in: the way to hunt a flaky one, and to confirm a fix to it under load.

Each run's report also says how much processor time the rest of the machine used meanwhile, and the processes that used the
most. Other sessions' builds and test runs, NCrunch and Rider share the machine, and a failure that comes only under load
shows here when it came.

.PARAMETER Times
How many times to run the suite in a row. 1 by default.

.PARAMETER Filter
A filter for dotnet test, such as "FullyQualifiedName~When_JAStudio_calls_Anki_over_HTTP", to run only those specifications.

.PARAMETER NoBuild
Runs the specifications as last built, without building first.

.EXAMPLE
.\dev_scripts\run-the-specifications.ps1

.EXAMPLE
.\dev_scripts\run-the-specifications.ps1 -Times 5 -NoBuild
#>
#Requires -Version 7.0
param(
   [int] $Times = 1,
   [string] $Filter,
   [switch] $NoBuild
)

$ErrorActionPreference = 'Stop'
$Checkout = Split-Path -Parent $PSScriptRoot
$Solution = Join-Path $Checkout 'JAStudio.slnx'
$SpecRuns = Join-Path $Checkout '.spec-runs'
$RunFolder = Join-Path $SpecRuns (Get-Date -Format 'yyyy-MM-dd_HH-mm-ss')
$TrxNamespace = @{ trx = 'http://microsoft.com/schemas/VisualStudio/TeamTest/2010' }

<# The solution's specification projects, by their project files: each one whose name ends in Specifications. #>
$SpecificationProjects = @(([xml](Get-Content -LiteralPath $Solution -Raw)).SelectNodes('//Project') |
                           Where-Object { $_.Path -like '*Specifications.csproj' } |
                           ForEach-Object { Get-Item -LiteralPath (Join-Path $Checkout $_.Path) })

function Get-ProcessorSecondsByProcess {
   $seconds = @{}
   foreach($process in Get-Process) {
      try { $seconds[[int]$process.Id] = [pscustomobject]@{ Name = $process.ProcessName; Seconds = $process.TotalProcessorTime.TotalSeconds } } catch { }
   }
   $seconds
}

<# Each running process's id and command line. On Windows in one query for them all, where PowerShell's CommandLine property of a process
   asks Windows for that process's alone; elsewhere, such as on CI's Linux, by that property. A process that exits while it's read is left
   out. #>
function Get-TheCommandLineOfEachProcess {
   if($IsWindows) {
      return Get-CimInstance Win32_Process | ForEach-Object { [pscustomobject]@{ Id = [int]$_.ProcessId; CommandLine = $_.CommandLine } }
   }
   foreach($process in Get-Process) {
      try { [pscustomobject]@{ Id = $process.Id; CommandLine = $process.CommandLine } } catch { }
   }
}

<# The processes that aren't this run's: neither this script nor a process whose command line names this checkout, as the specifications'
   test hosts and the builds do. A process of this run that exited before the end isn't seen, nor counted. The compiler server, VBCSCompiler,
   serves every build on the machine, this run's own too, so in a run that builds, much of its time may be this run's. #>
function Get-TheRestOfTheMachine($before, $after) {
   $ours = @{ [int]$PID = $true }
   foreach($process in Get-TheCommandLineOfEachProcess) {
      if($process.CommandLine -and $process.CommandLine.IndexOf($Checkout, [StringComparison]::OrdinalIgnoreCase) -ge 0) { $ours[$process.Id] = $true }
   }
   foreach($id in $after.Keys) {
      if($ours.ContainsKey($id)) { continue }
      $start = if($before.ContainsKey($id)) { $before[$id].Seconds } else { 0 }
      [pscustomobject]@{ Name = $after[$id].Name; Seconds = $after[$id].Seconds - $start }
   }
}

<# Every specification's result in the TRX files in $folder, the results folder of the specification project $project. #>
function Read-TheResults([string] $folder, [string] $project) {
   if(-not (Test-Path -LiteralPath $folder)) { return }
   foreach($file in Get-ChildItem -LiteralPath $folder -Filter *.trx) {
      [xml] $trx = Get-Content -LiteralPath $file.FullName -Raw -Encoding utf8
      foreach($result in (Select-Xml -Xml $trx -XPath '//trx:UnitTestResult' -Namespace $TrxNamespace).Node) {
         $errorInfo = $result.Output.ErrorInfo
         [pscustomobject]@{
            Project    = $project
            Name       = $result.testName
            Outcome    = $result.outcome
            Message    = if($errorInfo) { "$($errorInfo.Message)".Trim() } else { '' }
            StackTrace = if($errorInfo) { "$($errorInfo.StackTrace)".Trim() } else { '' }
         }
      }
   }
}

function Invoke-TheBuild {
   Write-Host 'Building...' -ForegroundColor Cyan
   # At most 8 of MSBuild's worker nodes, not one for each logical processor: JAStudio builds no slower with 8, and the processors it
   # leaves go to the other builds on the machine (timed 2026-11-29).
   & dotnet build $Solution --verbosity quiet -maxCpuCount:8 | Where-Object { $_ -match ': error ' } | ForEach-Object { Write-Host "  $_" }
   if($LASTEXITCODE -ne 0) { throw "The build of $Solution failed." }
}

<# Runs each specification project's specifications at once, each writing its results to a folder of its own under $folder, named after
   the project. Returns each project's dotnet test exit code: not 0 when a specification failed, nor when the run failed outside any, as
   when its test host crashed; 0 when the filter matched nothing in the project. #>
function Invoke-TheSpecificationProjects([string] $folder) {
   $SpecificationProjects | ForEach-Object -ThrottleLimit $SpecificationProjects.Count -Parallel {
      $arguments = @('test', $_.FullName, '--no-build', '--verbosity', 'quiet', '--logger', 'trx', '--results-directory', (Join-Path $using:folder $_.BaseName))
      if($using:Filter) { $arguments += @('--filter', $using:Filter) }
      $project = $_.BaseName
      # Standard error too, into the pipeline: dotnet test writes each failure's line there, and under $ErrorActionPreference = 'Stop' a line on
      # the error stream ended the whole run at the first failure, with no report.
      & dotnet @arguments 2>&1 | ForEach-Object { "$_" } | Where-Object { $_ -match '^\s*(Passed!|Failed!)' -or $_ -match 'error|aborted|crashed' } | ForEach-Object { "  ${project}: $($_.Trim())" }
      [pscustomobject]@{ Project = $project; ExitCode = $LASTEXITCODE }
   } | ForEach-Object { if($_ -is [string]) { Write-Host $_ } else { $_ } }
}

function Invoke-ARun([int] $number) {
   $folder = Join-Path $RunFolder "run-$number"
   Write-Host "Run $number of $Times..." -ForegroundColor Cyan
   $before = Get-ProcessorSecondsByProcess
   $stopwatch = [Diagnostics.Stopwatch]::StartNew()
   $exitCodes = @(Invoke-TheSpecificationProjects $folder)
   $seconds = $stopwatch.Elapsed.TotalSeconds
   $others = @(Get-TheRestOfTheMachine $before (Get-ProcessorSecondsByProcess))

   $results = @($SpecificationProjects | ForEach-Object { Read-TheResults (Join-Path $folder $_.BaseName) $_.BaseName })
   $projectsWithResults = @($results | ForEach-Object Project | Select-Object -Unique)
   $failures = @($results | Where-Object Outcome -ne 'Passed' | Where-Object Outcome -ne 'NotExecuted')
   $projectsWithFailures = @($failures | ForEach-Object Project | Select-Object -Unique)
   [pscustomobject]@{
      Number                                 = $number
      Seconds                                = [math]::Round($seconds, 1)
      Results                                = $results
      ProjectsWithNoResults                  = @($SpecificationProjects | ForEach-Object BaseName | Where-Object { $_ -notin $projectsWithResults })
      Failures                               = $failures
      ProjectsFailingOutsideAnySpecification = @($exitCodes | Where-Object { $_.ExitCode -ne 0 -and $_.Project -notin $projectsWithFailures } | ForEach-Object Project)
      OtherProcessorSeconds                  = [math]::Round(($others | Measure-Object Seconds -Sum).Sum, 1)
      OthersUsingTheMost                     = ($others | Sort-Object Seconds -Descending | Select-Object -First 5 | ForEach-Object { "$($_.Name) $([math]::Round($_.Seconds, 1)) s" }) -join ', '
   }
}

function Write-TheReport($runs) {
   $lines = [Collections.Generic.List[string]]::new()
   $failing = @($runs | ForEach-Object { $_.Failures } | Group-Object Name | Sort-Object Name)
   $lines.Add("# The specifications, $(Split-Path -Leaf $RunFolder)")
   $lines.Add('')
   $runsDone = if($runs.Count -eq 1) { '1 run of the suite' } else { "$($runs.Count) runs of the suite" }
   $filtered = if($Filter) { ', filtered by ' + [char]96 + $Filter + [char]96 } else { '' }
   $failedOutsideAnySpecification = @($runs | ForEach-Object { $_.ProjectsFailingOutsideAnySpecification } | Select-Object -Unique)
   $outcome = if($failing.Count -eq 1) { '1 specification failed.' }
              elseif($failing.Count -gt 1) { "$($failing.Count) specifications failed." }
              elseif($failedOutsideAnySpecification.Count -gt 0) { 'No specification failed, but a project failed outside any.' }
              else { 'Every specification passed.' }
   $lines.Add("$runsDone$filtered, in $Checkout. $outcome")
   $leftNoResults = @($runs | ForEach-Object { $_.ProjectsWithNoResults } | Select-Object -Unique)
   if($leftNoResults.Count -gt 0) {
      $lines.Add('')
      $lines.Add("**Specification projects that left no results** in at least one run: $($leftNoResults -join ', ').")
   }
   if($failedOutsideAnySpecification.Count -gt 0) {
      $lines.Add('')
      $lines.Add("**Specification projects that failed outside any specification**, as when a test host crashed, in at least one run: $($failedOutsideAnySpecification -join ', ').")
   }
   if($failing.Count -gt 0) {
      $lines.Add('')
      foreach($group in $failing) { $lines.Add("- **$($group.Name)**: failed in $($group.Count) of $($runs.Count)") }
   }

   foreach($run in $runs) {
      $lines.Add('')
      $lines.Add("## Run $($run.Number): $($run.Failures.Count) failed, in $($run.Seconds) s")
      $lines.Add('')
      $lines.Add("The rest of the machine used $($run.OtherProcessorSeconds) processor-seconds meanwhile; the most: $($run.OthersUsingTheMost).")
      $lines.Add('')
      if($run.ProjectsWithNoResults.Count -gt 0) {
         $why = if($Filter) { 'no specification in them matched the filter, or they failed before running any' } else { 'they failed before running any specification' }
         $lines.Add("**Left no results:** $($run.ProjectsWithNoResults -join ', '): $why.")
         $lines.Add('')
      }
      if($run.ProjectsFailingOutsideAnySpecification.Count -gt 0) {
         $lines.Add("**Failed outside any specification:** $($run.ProjectsFailingOutsideAnySpecification -join ', '): dotnet test failed with no failed specification in the results, as when a test host crashed. The console output says why.")
         $lines.Add('')
      }
      $lines.Add('| Project | Passed | Failed |')
      $lines.Add('|---|---|---|')
      foreach($project in $run.Results | Group-Object Project | Sort-Object Name) {
         $lines.Add("| $($project.Name) | $(@($project.Group | Where-Object Outcome -eq 'Passed').Count) | $(@($project.Group | Where-Object { $_.Outcome -ne 'Passed' -and $_.Outcome -ne 'NotExecuted' }).Count) |")
      }
      foreach($failure in $run.Failures) {
         $lines.Add('')
         $lines.Add("### $($failure.Name)")
         $lines.Add('')
         $lines.Add("$($failure.Project), $($failure.Outcome)")
         $lines.Add('')
         $lines.Add('```')
         $lines.Add($failure.Message)
         $lines.Add('')
         $lines.Add($failure.StackTrace)
         $lines.Add('```')
      }
   }

   $report = Join-Path $RunFolder 'report.md'
   Set-Content -LiteralPath $report -Value $lines -Encoding utf8
   Copy-Item $report (Join-Path $SpecRuns 'latest-report.md')
   $report
}

# The failures' messages, grouped by their first line, the commonest first, each with one specification it failed and the start of
# its stack trace: so that where the report can't be read, as in CI's log, the console still says why, and one cause failing
# thousands of specifications shows as one group.
function Write-TheCommonestFailures($failures) {
   $groups = @($failures | Group-Object { "$($_.Message)".Trim().Split("`n")[0].Trim() } | Sort-Object Count -Descending)
   Write-Host ''
   Write-Host "The failures, by their message's first line: $($groups.Count) distinct, the commonest $([math]::Min(5, $groups.Count)) here." -ForegroundColor Red
   foreach($group in $groups | Select-Object -First 5) {
      $example = $group.Group[0]
      Write-Host ''
      Write-Host "$($group.Count) x $($group.Name)" -ForegroundColor Red
      Write-Host "   such as $($example.Project): $($example.Name)"
      $message = @("$($example.Message)".Trim().Split("`n") | Select-Object -Skip 1 -First 10)
      $stack = @("$($example.StackTrace)".Trim().Split("`n") | Select-Object -First 15)
      foreach($line in $message + $stack) { Write-Host "   $($line.Trim())" }
   }
}

New-Item -ItemType Directory -Force $RunFolder | Out-Null
if(-not $NoBuild) { Invoke-TheBuild }
$runs = @(for($number = 1; $number -le $Times; $number++) { Invoke-ARun $number })
$report = Write-TheReport $runs
$failed = @($runs | ForEach-Object { $_.Failures })
$failedOnes = @($failed | Group-Object Name).Count
$projectsLeavingNoResults = @($runs | ForEach-Object { $_.ProjectsWithNoResults } | Select-Object -Unique)
$missingResultsFail = $projectsLeavingNoResults.Count -gt 0 -and -not $Filter
$failedOutsideAnySpecification = @($runs | ForEach-Object { $_.ProjectsFailingOutsideAnySpecification } | Select-Object -Unique)
$passed = $failed.Count -eq 0 -and $failedOutsideAnySpecification.Count -eq 0 -and -not $missingResultsFail
Write-Host ''
if($failedOnes -eq 1) { Write-Host '1 specification failed: see the report.' -ForegroundColor Red }
elseif($failedOnes -gt 1) { Write-Host "$failedOnes specifications failed: see the report." -ForegroundColor Red }
if($failed.Count -gt 0) { Write-TheCommonestFailures $failed }
if($failedOutsideAnySpecification.Count -gt 0) { Write-Host "Failed outside any specification, as when a test host crashed: $($failedOutsideAnySpecification -join ', ')." -ForegroundColor Red }
if($projectsLeavingNoResults.Count -gt 0) { Write-Host "Left no results: $($projectsLeavingNoResults -join ', ')." -ForegroundColor $(if($missingResultsFail) { 'Red' } else { 'Yellow' }) }
if($passed) { Write-Host "Every specification passed in $Times run$(if($Times -ne 1) { 's' })." -ForegroundColor Green }
Write-Host "Report: $report"
exit $(if($passed) { 0 } else { 1 })
