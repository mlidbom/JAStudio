---
name: the-compze-upgrade-routine
description: "The steps for each of compze-head's release notices, the feed's address since 2026-12-22 (nuget.compze.net), and what to hold"
metadata:
  type: reference
---

On each release notice from compze-head (`aigent:82c3c1ed5fbb463ea7d9e649e9e9c8bd`), in the main checkout. What each upgrade
brought is in [[compze-systemce-0-24-upgrade]].

The feed is `https://nuget.compze.net` since 2026-12-22. The old address, nuget.deskmancer.com, redirects.

1. Clear NuGet's cached lists for the feed: `rm -f "$LOCALAPPDATA"/NuGet/v3-cache/*nuget.compze.net*/list_compze.*`.
2. `curl -sL https://nuget.compze.net/sleet.packageindex.json -o "$TEMP/compze-index.json"`. Keep the `-L`.
3. `venv/Scripts/python.exe .aigents/raigents/jastudio-head/raigent_state/raise-compze-lines.py "$TEMP/compze-index.json"
   src/Directory.Packages.props`, with `--hold` for each of Compze.DependencyInjection, Compze.TypeIdentifiers,
   Compze.Internals.Logging, Compze.UnitOfWork, Compze.Threading, Compze.Must, Compze.Abstractions,
   Compze.Internals.SystemBX, Compze.Serialization.Testing and Compze.Tessaging. Set the held ones by hand to what the
   notice names. Only Compze.Teventive and its MemoryImageStateStore packages follow Compze's version.
   Compze.Contracts stays at 0.8.0, its last release, and its pin goes once no Compze package brings it in: look for it in
   `src/JAStudio.Core/obj/project.assets.json` after the restore.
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
