<#
.SYNOPSIS
Starts a checkout's standalone JAStudio from a copy of its build, so that building it again never collides with the JAStudio that runs.

.DESCRIPTION
The build of JAStudio.StandaloneHost, in its bin\Debug\net11.0\win-x64, is mirrored to bin\the-copy-that-runs beside it, and JAStudio
starts from that copy, on the checkout. A running program holds the files it was started from, so a build into the folder of a running
JAStudio fails. Started from a copy, JAStudio leaves the build free to replace its files at any time, and each start takes in the newest build.

While a JAStudio runs from the copy, the copy is left as it is and JAStudio is started anyway: it refuses to start on a checkout another
JAStudio holds, and says so.

Magnus's Start menu entry "JAStudio" runs this script: see "Running it" in dev_docs/standalone-jastudio.md.
#>
param(
   # The checkout whose JAStudio to start: by default the one holding this script.
   [string]$Checkout = (Split-Path $PSScriptRoot -Parent)
)

$ErrorActionPreference = 'Stop'

$sproj = Join-Path $Checkout 'src\JAStudio.StandaloneHost'
$build = Join-Path $sproj 'bin\Debug\net11.0\win-x64'
$copy = Join-Path $sproj 'bin\the-copy-that-runs'
$programFile = 'JAStudio.StandaloneHost.exe'
$programInTheCopy = Join-Path $copy $programFile

# The Start menu runs this script with no console, so a failure is shown in a window of its own.
function Show-WhyJAStudioDidNotStart([string]$why) {
   Add-Type -AssemblyName System.Windows.Forms
   [System.Windows.Forms.MessageBox]::Show($why, 'JAStudio did not start') | Out-Null
   exit 1
}

function Test-AJAStudioRunsFromTheCopy {
   $null -ne (Get-Process ([IO.Path]::GetFileNameWithoutExtension($programFile)) -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $programInTheCopy })
}

if(-not (Test-Path (Join-Path $build $programFile))) {
   Show-WhyJAStudioDidNotStart "There is no build of JAStudio in $build. Build it in $Checkout with: dotnet build src\JAStudio.StandaloneHost\JAStudio.StandaloneHost.csproj -c Debug"
}

if(-not (Test-AJAStudioRunsFromTheCopy)) {
   robocopy $build $copy /MIR /R:0 /W:0 /NFL /NDL /NJH /NJS /NP | Out-Null
   if($LASTEXITCODE -ge 8) { Show-WhyJAStudioDidNotStart "Copying the build in $build to $copy failed: robocopy's exit code was $LASTEXITCODE." }
}

Start-Process -FilePath $programInTheCopy -ArgumentList "`"$Checkout`"" -WorkingDirectory $copy
