# The warnings of a build of JAStudio.slnx: what full-build.ps1, the Definition of Done, refuses any of, and what
# dev_scripts/the-warnings-of-every-sproj.ps1 tells while the work goes on. JAStudio builds at the strictest analysis level
# and makes no warning an error (src/Directory.Build.props): work in progress builds and runs with warnings, and none
# reaches main. The rules off until they are fixed are listed in .editorconfig.
#
# MSBuild reports a sproj's compiler warnings only in a build that compiles it, so a build that is to tell every warning
# compiles every sproj: --no-incremental, as full-build.ps1 builds.

# The arguments of dotnet build that have MSBuild's file logger write each warning the build reports to $Log: quiet, or
#   MSBuild would pass it every detail from each node.
function Get-TheArgumentsThatLogTheWarningsTo([string] $Log) {
   '-fileLogger', "-fileLoggerParameters:LogFile=$Log;WarningsOnly;Verbosity=quiet"
}

# Each warning in $Log, as MSBuild's file logger wrote it (Get-TheArgumentsThatLogTheWarningsTo), once: its Rule, such as
#   CA2000, its Sproj, by its sname, and its Line, as MSBuild writes a warning. MSBuild reports some warnings twice, as when
#   a sproj is built once for itself and once as a reference.
function Read-TheWarningsOfTheBuild([string] $Log) {
   if (-not (Test-Path -LiteralPath $Log)) { return }
   $seen = [Collections.Generic.HashSet[string]]::new()
   foreach ($line in Get-Content -LiteralPath $Log) {
      if ($line -notmatch ': warning ') { continue }
      $line = $line.Trim()
      if (-not $seen.Add($line)) { continue }
      $rule = if ($line -match ': warning (?<rule>[^:\s]*)\s*:') { $Matches.rule } else { '(no rule)' }
      $sproj = if ($line -match '\[(?<project>[^\]]+?\.\w+proj)(::[^\]]*)?\]\s*$') { [IO.Path]::GetFileNameWithoutExtension($Matches.project) } else { '' }
      [pscustomobject]@{ Rule = $rule; Sproj = $sproj; Line = $line }
   }
}

# What to say of $Warnings (Read-TheWarningsOfTheBuild): how many of each rule there are, most first, each with how many
#   are in each sproj, most first; then, unless -Counts, each warning, or the first $Most of them.
function Format-TheWarnings($Warnings, [int] $Most = [int]::MaxValue, [switch] $Counts) {
   foreach ($rule in @($Warnings) | Group-Object Rule | Sort-Object @{ Expression = 'Count'; Descending = $true }, Name) {
      $bySproj = ($rule.Group | Group-Object Sproj | Sort-Object @{ Expression = 'Count'; Descending = $true }, Name | ForEach-Object { "$($_.Name) $($_.Count)" }) -join ', '
      "{0,6} {1}: {2}" -f $rule.Count, $rule.Name, $bySproj
   }
   if ($Counts) { return }
   @($Warnings) | Select-Object -First $Most | ForEach-Object Line
   if (@($Warnings).Count -gt $Most) { "... and $(@($Warnings).Count - $Most) more." }
}

Export-ModuleMember -Function Get-TheArgumentsThatLogTheWarningsTo, Read-TheWarningsOfTheBuild, Format-TheWarnings
