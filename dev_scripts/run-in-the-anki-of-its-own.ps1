#!/usr/bin/env pwsh
<#
.SYNOPSIS
Runs a Python script inside the Anki of its own (start-an-anki-of-its-own.ps1), on Anki's main thread, and prints what it printed, or the
exception it raised: how an aigent drives that Anki without the keyboard or the mouse, which are Magnus's.

.DESCRIPTION
The Anki of its own's driver add-on (dev_scripts/anki_of_its_own/ankis_driver) runs the script: see it for what a script gets. Fails when no
answer comes within the timeout, as when that Anki doesn't run.

.EXAMPLE
.\dev_scripts\run-in-the-anki-of-its-own.ps1 -Script $env:TEMP\what-the-reviewer-shows.py
.\dev_scripts\run-in-the-anki-of-its-own.ps1 -Code "print(mw.state)"
#>
param(
    # A Python file to run.
    [string]$Script,
    # Python to run, in place of a file.
    [string]$Code,
    # The base folder of the Anki of its own.
    [string]$BaseFolder = (Join-Path $env:TEMP "anki-of-its-own"),
    [int]$TimeoutSeconds = 60
)

$ErrorActionPreference = "Stop"

if (-not $Script -and -not $Code) { throw "Give -Script or -Code." }
$python = if ($Code) { $Code } else { Get-Content -Raw -Encoding utf8 $Script }

$inbox = Join-Path $BaseFolder "driver\inbox"
$outbox = Join-Path $BaseFolder "driver\outbox"
if (-not (Test-Path $inbox)) { throw "The Anki of its own on $BaseFolder has no driver inbox: it hasn't started with its driver add-on." }

$name = "run-$([DateTime]::Now.ToString('HHmmss'))-$([Guid]::NewGuid().ToString('N').Substring(0, 8))"
$answer = Join-Path $outbox "$name.out"
# Written whole under another name first: the driver takes only .py files.
$beingWritten = Join-Path $inbox "$name.being-written"
[IO.File]::WriteAllText($beingWritten, $python, [Text.UTF8Encoding]::new($false))
Move-Item $beingWritten (Join-Path $inbox "$name.py")

$deadline = [DateTime]::Now.AddSeconds($TimeoutSeconds)
while (-not (Test-Path $answer)) {
    if ([DateTime]::Now -gt $deadline) { throw "The Anki of its own didn't run $name.py within $TimeoutSeconds seconds: does it run?" }
    Start-Sleep -Milliseconds 100
}
Get-Content -Raw -Encoding utf8 $answer
Remove-Item $answer
