#!/usr/bin/env pwsh
<#
.SYNOPSIS
Starts an Anki of its own, beside Magnus's: Anki with a base folder of its own (anki -b), holding a copy of one of his profiles' collections,
and the JAStudio add-on of a checkout. Nothing it does reaches his own Anki's profiles.

.DESCRIPTION
For trying the Anki add-on of a checkout in a real Anki without touching Magnus's: his Anki's add-on is a link to the main checkout's anki-addon/addon, and
his profiles are his data.

- The base folder is created the first time, with a profile of the same name as the one copied, and with no sync login: nothing syncs with
  AnkiWeb.
- The profile gets a copy of the collection of that profile of Magnus's, without its media. -Fresh copies it anew; otherwise the copy is kept,
  with what was done in it.
- Its add-ons folder holds only JAStudio's add-on, a junction to the checkout's anki-addon/addon, and its driver, which runs Python scripts inside it for an
  aigent, without the keyboard or the mouse: see run-in-the-anki-of-its-own.ps1.

Copying a collection Anki has open could copy it half written, so the script refuses while an Anki on Magnus's own base folder runs.
JAStudio is started separately, such as the standalone JAStudio from Rider: the add-on asks the primary JAStudio, whichever Anki it runs in.

.EXAMPLE
.\dev_scripts\start-an-anki-of-its-own.ps1
.\dev_scripts\start-an-anki-of-its-own.ps1 -Profile Anki-Development -Fresh
#>
param(
    # The profile of Magnus's whose collection is copied, and the name of the profile in the Anki of its own.
    [string]$Profile = "Anki-Development",
    # The folder Anki of its own keeps its profiles, preferences and add-ons in.
    [string]$BaseFolder = (Join-Path $env:TEMP "anki-of-its-own"),
    # The add-on folder its JAStudio add-on is: a checkout's anki-addon/addon. This script's checkout's by default.
    [string]$AddOnFolder = (Join-Path (Split-Path -Parent $PSScriptRoot) "anki-addon" "addon"),
    # Copies the collection anew, discarding what was done in the copy.
    [switch]$Fresh
)

$ErrorActionPreference = "Stop"

$ankisOwnBaseFolder = Join-Path $env:APPDATA "Anki2"
$anki = Join-Path $env:LOCALAPPDATA "Programs\Anki\Anki.exe"
$python = Join-Path (Split-Path -Parent $PSScriptRoot) "venv\Scripts\python.exe"
$collectionToCopy = Join-Path $ankisOwnBaseFolder "$Profile\collection.anki2"
$profileFolder = Join-Path $BaseFolder $Profile
$addOnLink = Join-Path $BaseFolder "addons21\jastudio_module"

function Test-AnAnkiRunsOnMagnussOwnBaseFolder {
    $ankis = Get-CimInstance Win32_Process -Filter "Name = 'anki.exe' OR Name = 'Anki.exe' OR Name = 'pythonw.exe' OR Name = 'python.exe'" |
             Where-Object { $_.CommandLine -match 'anki' -and $_.CommandLine -notmatch [regex]::Escape($BaseFolder) }
    return [bool]$ankis
}

if (-not (Test-Path $collectionToCopy)) { throw "Magnus's Anki has no profile $Profile`: $collectionToCopy isn't there." }
if (-not (Test-Path (Join-Path $AddOnFolder "__init__.py"))) { throw "$AddOnFolder isn't an Anki add-on folder: it has no __init__.py." }

if (-not (Test-Path (Join-Path $BaseFolder "prefs21.db"))) {
    New-Item -ItemType Directory -Force $BaseFolder | Out-Null
    # Anki's own code writes the preferences, with the profile and no sync login, and a language, which Anki asks for in a dialog otherwise, or
    # fails to start without when started on a profile.
    & $python -c "import sys; from pathlib import Path; from aqt.profiles import ProfileManager; pm = ProfileManager(Path(sys.argv[1])); pm.setupMeta(); pm.setLang('en_US'); pm.create(sys.argv[2])" $BaseFolder $Profile
    if ($LASTEXITCODE -ne 0) { throw "Creating the preferences of the Anki of its own failed." }
    Write-Host "Created the base folder $BaseFolder, with the profile $Profile"
}

if ($Fresh -or -not (Test-Path (Join-Path $profileFolder "collection.anki2"))) {
    if (Test-AnAnkiRunsOnMagnussOwnBaseFolder) { throw "An Anki runs on Magnus's own base folder: copying $collectionToCopy now could copy it half written. Close it first." }
    if (Test-Path $profileFolder) { Remove-Item -Recurse -Force $profileFolder }
    New-Item -ItemType Directory -Force (Join-Path $profileFolder "collection.media") | Out-Null
    Copy-Item $collectionToCopy (Join-Path $profileFolder "collection.anki2")
    Write-Host "Copied the collection of $Profile, without its media"
}

function Set-AnAddOnLink([string]$link, [string]$folder) {
    $resolved = (Resolve-Path $folder).Path
    if (Test-Path $link) {
        $existing = Get-Item $link -Force
        if ($existing.Target -ne $resolved) { $existing.Delete() }
    }
    if (-not (Test-Path $link)) {
        New-Item -ItemType Directory -Force (Split-Path -Parent $link) | Out-Null
        New-Item -ItemType Junction -Path $link -Target $resolved | Out-Null
        Write-Host "Its add-on $(Split-Path -Leaf $link) is $resolved"
    }
}

Set-AnAddOnLink $addOnLink $AddOnFolder
Set-AnAddOnLink (Join-Path $BaseFolder "addons21\ankis_driver") (Join-Path $PSScriptRoot "anki_of_its_own\ankis_driver")

$started = Start-Process -FilePath $anki -ArgumentList @("-b", "`"$BaseFolder`"", "-p", $Profile) -PassThru
Write-Host "Started an Anki of its own on $BaseFolder, process $($started.Id)"
