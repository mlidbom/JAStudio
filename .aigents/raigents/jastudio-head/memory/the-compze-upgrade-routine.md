---
name: the-compze-upgrade-routine
description: "The steps for each of compze-head's release notices: set the versions it names, build, test, push; the feed's address since 2026-12-22 (nuget.compze.net)"
metadata:
  type: reference
---

On each release notice from compze-head (`aigent:82c3c1ed5fbb463ea7d9e649e9e9c8bd`), in the main checkout. What each upgrade
brought is in [[compze-systemce-0-24-upgrade]].

The feed is `https://nuget.compze.net` since 2026-12-22. The old address, nuget.deskmancer.com, redirects.

1. Clear NuGet's cached lists for the feed: `rm -f "$LOCALAPPDATA"/NuGet/v3-cache/*nuget.compze.net*/list_compze.*`.
2. Set each package the notice names to the version it names, in `src/Directory.Packages.props`, all of them together, and
   leave the others. Every fproj of Compze has versions of its own, so never raise a line to the feed's newest.
3. The other heads announce their releases before the Compze release that is built on them. Until the notice names them,
   note them in `raigent_state/current-state.md`, and wait.
4. Follow the renames: the notice, each package's nuspec `releaseNotes` in `~/.nuget/packages`, and a grep of code and
   dev_docs. JAStudio's own names in the old wording follow too.
5. `dotnet restore JAStudio.slnx`, then `full-build.ps1` and pytest side by side.
6. `dev_scripts/run-the-specifications.ps1 -NoBuild`, which can start once `full-build.ps1` has built .NET and runs
   basedpyright. It takes about 20 seconds since the heap tools went (8aa80ff67,
   2026-12-22), so it no longer needs machine-manager's yes, which is for heavy load of more than a minute.
7. Commit by path, push main, build `src/JAStudio.StandaloneHost`, and run `dev_scripts/wait-for-ci.ps1 -Commit <sha>` in
   the background.
8. When CI is green: the entry in [[compze-systemce-0-24-upgrade]], its `MEMORY.md` line, and the report to compze-head.

A release that brings JAStudio nothing may be skipped when compze-head says so: tell it, and take it along with the next.
