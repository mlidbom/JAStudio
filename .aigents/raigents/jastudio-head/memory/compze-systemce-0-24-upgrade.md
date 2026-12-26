---
name: compze-systemce-0-24-upgrade
description: "Done 2026-12-10 00:17: Compze SystemCE 0.25 and its set on main (1a2f2afe0..80e553a3e), corpus to LF (corpus 575601d34ad, source 3b80d2236); Teventive 0.21 since done too (8d40f8ae5, fb68b74a1)"
metadata:
  node_type: memory
  type: project
  originSessionId: e4e090ec-a428-4cb4-9fe7-112abcfa7ee1
  modified: 2026-12-19T13:42:54.489Z
---

**Done 2026-12-10 00:17,** by haigent `jastudio-compze-systemce-0-24` and me: SystemCE 0.25, Serialization.SystemTextJson
0.7.0, TypeIdentifiers 0.9.0, Must 0.15.0 and the patch set (`1a2f2afe0`), StringCE's char methods (`e5bd2298c`), Must's
`ContainExactlyInAnyOrder` (`80e553a3e`): 7 `todo:compze:` resolved. The corpus repository got `* text=auto eol=lf`
(`575601d34ad`, Magnus's go on 193db4554392418b8cba2a24a614b697, pointer in `3b80d2236`), since the serializer writes LF
on every system. His checkout, the headless-corpus worktree and the source's specifications' corpus were rewritten to
LF with `C:/Dev/Cloyt/src/give-the-checkouts-the-line-endings-git-checks-out.ps1`. Checked: the old code's full rebuild
changed nothing; the new code's `save_every_note` and `full_rebuild` left git status empty. Reported on 193db455 (closed
by me) and on the three wish topics. Magnus was told to start JAStudio again.

**Left at the code by the haigent:** 2 `todo:compze:` for Must's `BeEmpty` needing `ToList()` on
`JsonElement.ArrayEnumerator`, and 2 in `When_describing_what_the_heap_holds` for `Must().Be` comparing a long and an
int as boxed objects.

**Teventive 0.21, done 2026-12-10 00:50:** it came with the SystemCE 0.26 upgrade (`8d40f8ae5`); its analyzers
CompzeTeventive0001-0008 flag nothing in JAStudio, and the four tevent files' `#pragma warning disable CA1715` went in
`fb68b74a1`. See [[lower-case-on-purpose-haigent]].

**Teventive 0.22, done 2026-12-10 01:05** (`ab010f566`), on tevent-analyzers' note: with Tessaging.Abstractions 0.18,
Tessaging 0.40.2, Serialization.SystemTextJson 0.7.2, MemoryImageStateStore 0.20.3, MemoryPack 0.4.13. The analyzers now
reach every sproj that reaches Teventive: they flag nothing. full-build 0 warnings, every specification passed.

**Teventive 0.22.1 and Threading 0.25, done 2026-12-10 01:45** (`6e6f1513b`), on teventive-warnings-off-by-default's note:
the tevent-structure warnings are off by default, the analyzers reach a sproj once. Threading 0.25 adds
`task.TryWaitAsync(waitTimeout)`; `HeadlessJAStudioProcess.WaitUntilTheMcpServerListensAsync` races a `Task.Delay`,
left as is since TryWaitAsync throws on cancellation where that method disposes the process first.

**Teventive 0.23, done 2026-12-10 07:00** (`b10d0122e`), on compze-owner-rep's word that the tevent analyzers Magnus
signed off on are out, on by default: they find nothing in JAStudio. With it Tessaging 0.43.1, Tessaging.Abstractions 0.19,
Serialization.SystemTextJson 0.8.4, SystemCE 0.28, TypeIdentifiers 0.10, DependencyInjection 0.20. The hold on the
analyzers (Magnus, forwarded 01:09) ended with that word.

**Tessaging 0.44, done 2026-12-10 08:05** (`369ae735b`), on compze-owner-rep's note: publishing a taggregate's tevent
through a publisher now throws; JAStudio's three `IIndependentTeventPublisher` publishes are plain tevents, unaffected.

**The SystemCE split, done 2026-12-10 10:10** (`5043f76fb`), on compze-owner-rep's note: Compze.SystemCE 0.1.0-beta, the
stable half, now referenced; Internals.SystemCE 0.29 kept only in Core, Core.Specifications, Mcp.Discovery and UI (TaskCE,
DiagnosticsCE, ProcessIdentity). Done myself on a worktree, removed after; the worktree had no venv, so the add-on's specifications
ran only in the main checkout. The rebuilt Mcp.Discovery.dll scanned clean with MpCmdRun.

**Threading 0.26, done 2026-12-10 11:20** (`63ba1f19a`): TaskCE.RunAsync is Task.RunOnThreadPoolAsync; Core and UI dropped
Internals.SystemCE, which only Core.Specifications and Mcp.Discovery still use. `b39e979bc` sorted the usings the split had
left out of order. Done in the main checkout, nothing of Magnus's running.

**Teventive 0.27 and the whole set, done 2026-12-11 09:15** (`2feae4b31`), on compze-owner-rep's note: every Compze
package to the report's newest, Threading 0.27 and Must 0.17 among them. No code change: the new CompzeTeventive0015 and
0016 flag nothing. NuGet's audit had flagged Microsoft.Extensions.Validation 10.0.1, which MudBlazor brings
(GHSA-rqwp-67g9-2w53, published 2026-12-10): pinned to 10.0.16 in `bf9b48dd0`, the line to drop once MudBlazor requires it.

**Teventive 0.31 and the whole set, done 2026-12-12 12:00** (`db5ba0965`), on compze-owner-rep's note: the new
CompzeTeventive0017 (a nested tevent without its whole nesting) flags nothing; no code change; CI green.

**Tessaging 0.52.1, done 2026-12-12 19:20** (`1cba24be6`): a fix for endpoints served over TCP, which JAStudio's own
code doesn't use; Serialization.SystemTextJson 0.9.5 with it. CI green.

**Tessaging 0.53, done 2026-12-14 09:45** (`b311df40e`), with Teventive 0.31.1 and its stores: by the skill's new steps,
`dotnet package list --outdated`, since C-Upgrade-CompzePackages ran a script in Compze's checkout, which the code
standard "An fproj's checkout is private to it" now rules out. machine-manager's yes for the suite.

**Tessaging 0.54, done 2026-12-14 11:30** (`6e048de52`): transport protocol 5, which JAStudio, using no Tessaging
transport, does not feel. The skill now reads the shared feed's index (`sleet.packageindex.json`).

**Tessaging 0.54.1, done 2026-12-14 12:55** (`6d62b2183`), with Internals.SystemCE 0.36.1: a fix for async units of work
that publish exactly-once.

**Tessaging 0.55.1, done 2026-12-14 14:20** (`5520a4ec3`), with Teventive 0.31.2 and its stores: async table writes in a
unit of work; JAStudio's stores are files, unchanged.

**Tessaging 0.56.1, done 2026-12-14 16:55** (`76eb4d7d4`), with Serialization.SystemTextJson 0.9.15; 0.56.0 skipped as 0.56.1 followed at once. Batches over transport protocol 6 and an outbox recovery fix: JAStudio uses no transport. CI green.

**Tessaging 0.56.2, done 2026-12-14 17:30** (`462e55886`), with Serialization.SystemTextJson 0.9.16: a dynamic observer
created while a unit of work commits observes it, which JAStudio's UI observers gain. The Utilities lines held: raised
by hand, not with my script, which would raise them. CI green.

**The new Utilities, done 2026-12-14 18:25** (`e74d8afbf`, rules and docs `7edb1d43a`), on compze-owner-rep's word
that Compze and DbPool were released on them, which ended its hold on the Utilities lines (from 17:04): every line
together, Tessaging 0.57, Teventive 0.32, Threading 0.29, Unit 0.8, Must 0.20, xUnit 0.17. Compze.SystemCE is
Compze.SystemBX 0.5.0-beta and Compze.Internals.SystemCE is Compze.Internals.SystemBX 0.37.0-internal: BX marks a bux.
The renames, by perl over 141 files: the namespaces, `LazyBX`, `ReactiveBX`, `CollectionsBX.GenericBX`, `DiagnosticsBX`,
`ThreadingBX.TasksBX`; `Unit` is in the namespace `Compze`, which only `MediaFileIndex` needed a using for. CI green.

**Tessaging 0.57.1, done 2026-12-14 20:35** (`a4ee350d7`), with Serialization.SystemTextJson 0.10.1: an exactly-once tessage an endpoint can't deserialize fails at its first try; JAStudio uses no transport. CI green.

**Tessaging 0.57.2, done 2026-12-14 21:20** (`44c64cef2`), with Serialization.SystemTextJson 0.10.2: an at-least-once tommand an endpoint can't deserialize fails at its first try; JAStudio uses no transport. CI green.

**Teventive 0.32.1, done 2026-12-15 12:10** (`7ab5d724a`), with Serialization.SystemTextJson 0.10.3, MemoryImageStateStore 0.27.1 and MemoryPack 0.6.1: CompzeTeventive0017 about 100 times cheaper per compile. Hosting 0.23 (2026-12-15 07:56) needed nothing: JAStudio references no Hosting package. CI green.

**Tessaging 0.60.1 and SystemBX 0.6, done 2026-12-17 05:20** (`17e47aa31`), on compze-owner-rep's notes since 2026-12-15 (Hosting 0.23 to 0.24.4, Tessaging 0.58 to 0.60.1, Serialization.SystemTextJson 0.10.7 to 0.11.1, SystemBX 0.6.0), taken in one raise: with MemoryImageStateStore.MemoryPack 0.7.0. Endpoint hand-over, a v3 same-machine registry, SQL outbox changes, unknown members skipped in received tevents: JAStudio uses no transport, registry, SQL or generated JSON context. CI green.

**Tessaging 0.61 and Threading 0.30, done 2026-12-17 22:35** (`5b7b9aeac`), every line together: Teventive 0.32.2,
MemoryImageStateStore 0.28.0. `IFileSystemInMemory.LetTimePass` is gone, and in-memory files take the container's
TimeProvider: JAStudio uses neither. CI green.

**Tessaging 0.62, done 2026-12-18 12:05** (`8908c300b`), with Serialization.SystemTextJson 0.11.3: `ExactlyOnceEndpointBuilder.PartitionTheHandlingOrderBy`, additive; JAStudio declares no endpoint. CI green.

**Tessaging 0.63, done 2026-12-18 14:12** (`9b4e113bd`), with Serialization.SystemTextJson 0.11.4: order per key, release 2; JAStudio declares no endpoint. CI green.

**Threading 0.31, done 2026-12-18 15:45** (`71d777315`), with Threading.Interprocess 0.31.0: `IAwaitableCriticalSection.Await` and `AwaitAsync`, additive. CI green.

**Tessaging 0.63.2 and Threading.Interprocess 0.32, done 2026-12-18 16:58** (`d14784b42`), with Serialization.SystemTextJson 0.11.6, 0.63.1 taken with them: process locks serve their waiters in order across processes, as the primary-instance lock and UniDic use them. CI green.

**Compze 0.64.0-alpha, done 2026-12-18 17:15** (`e43f43fa4`): all 50 of Compze's packages now release at one version (Magnus's decision), so the 16 JAStudio uses from Compze's repository go together; the Utilities lines (Threading, Interprocess, Must, xUnit, SystemBX, Contracts, Underscore, Unit) keep their own. Restore first failed NU1102 on NuGet's cached lists: deleting the 16 lists fixed it.

**Compze 0.65.0-alpha, done 2026-12-18 18:25** (`58a4f2cbc`): a synchronous Dispose of a container or scope refuses while it owns an async-only component or a running Tessaging engine; JAStudio disposes only through `CoreAppHost.Dispose`, the generic host's Dispose, which disposes the provider asynchronously. No NU1102 this time.

**Compze 0.66.0-alpha, done 2026-12-18 19:00:** Compze's environment variables renamed `COMPZE_...`; JAStudio names none. Nothing else changed.

**Compze 0.67.0-alpha, done 2026-12-18 19:53** (`cded1b6d5`): adds the optional Compze.Serialization.SystemTextJson.Testing, which JAStudio adopts: see [[serialization-samples-of-the-notes-haigent]].

**Compze 0.68.0-alpha, done 2026-12-18 21:15:** 17 lines now, Serialization.SystemTextJson.Testing among them; the samples' new `In` and member check, see [[serialization-samples-of-the-notes-haigent]].

**Compze 0.69.0-alpha, done 2026-12-19 13:05** (`fe9ab90de`): a container's dispose no longer stops the tessaging engine and throws while it runs, so `JAStudio.Core.StoppingTheTessagingEngine`, a hosted service of CoreAppHost's host, stops it; Compze.UnitOfWork is the 18th line. My wish to have Compze's host integration do it was declined: [[an-application-owns-its-shutdown]] in the fproj's memory.

**Compze 0.69.1-alpha, done 2026-12-19 14:45** (`38a77cbdc`), on compze-head's note (compze-owner-rep until then):
Compze no longer releases Compze.DependencyInjection*, and requires DI 0.69.1-alpha at a minimum, so the four DI lines
went to 0.69.1-alpha with it (the script's `--hold`, then by hand). Its fix is for SQL Server cancellation; no code
change. All 3,347 specifications passed, on machine-manager's yes; CI green.

**Compze 0.70.0-alpha, done 2026-12-19 15:40** (`90dbdceaa`), on compze-head's note: the type identifiers' work.
`ITypeMap` gained members (JAStudio implements none), SQL interning backends (no SQL here), and Compze.TypeIdentifiers
no longer brings Internals.SystemBX (JAStudio references it directly). DI held at 0.69.1-alpha, still Compze's minimum.
No code change; all 3,347 specifications passed on machine-manager's yes; CI green.

**Compze 0.70.1-alpha, done 2026-12-19 16:40** (`155e17d14`), on compze-head's note: one fix, in
Compze.Tessaging.Hosting.Testing, which JAStudio doesn't reference; the first Compze without the type identifiers,
now ti-head's. DI held at 0.69.1-alpha and the type identifiers at 0.70.0-alpha, Compze's minimums. No code change;
all 3,347 specifications passed on machine-manager's yes; CI green.

**Compze 0.71.0-alpha, done 2026-12-19 18:00** (`fcad69130`), on compze-head's note: with SystemBX 0.7.0-beta and the
type identifiers 0.70.1-alpha, both now Compze's minimums, raised by hand after the script's holds (SystemBX the script
raised). `DateTimeBX.ToUniversalTimeSafely` gone from Internals.SystemBX: JAStudio never called it. DI held at
0.69.1-alpha; di-head's 0.69.2-alpha, a fix, may be taken once served (compze-head). machine-manager held the suite
for load, then gave the go; all 3,347 specifications passed. No code change; CI green.

**Compze 0.72.0-alpha, done 2026-12-19 18:25** (`2e14d374a`), on compze-head's note: with DI 0.69.2-alpha, now
Compze's minimum, all six DI packages at one version from now on; fixes only. The restore failed NU1102 on NuGet's
cached lists again: `rm -f "$LOCALAPPDATA"/NuGet/v3-cache/*nuget.deskmancer.com*/list_compze.*` (110 files) fixed it.
TI held at 0.70.1-alpha. All 3,347 specifications passed on machine-manager's yes. No code change; CI green.

**Compze 0.73.0-alpha, done 2026-12-19 18:55** (`a1c111a18`), on compze-head's note: Compze.Sql's last release from
Compze, before it moves to the new fproj Compze.Internals (Compze.Infrastructure since that evening). `IConfigurationParameterProvider` and some transaction types
of Internals.SystemBX removed: JAStudio uses none. DI and TI held, Compze's minimums unchanged. I deleted the cached
lists before restoring this time, and the restore was clean. All 3,347 specifications passed on machine-manager's yes.
No code change; CI green.

**Compze 0.74.0-alpha, done 2026-12-19 19:15** (`0e8a30690`), on compze-head's note: the last release from Compze of
the SQL plumbing and of Compze.Internals.Logging, before both move to Compze.Internals. `SqlWarnings` and
`CompzeLogger.WarningWriterFor` removed: JAStudio uses neither. DI and TI held. All 3,347 specifications passed on
machine-manager's yes. No code change; CI green.

**Compze 0.75.0-alpha, done 2026-12-19 19:30** (`569253740`), on compze-head's note: a unit of work refuses to start
inside an existing ambient transaction, throwing `InvalidOperationException`; JAStudio starts them only in
`NoteUnitsOfWork`, which already asserts there is none. DI and TI held. All 3,347 specifications passed on
machine-manager's yes. No code change; CI green. Committed while 0.74's CI ran, pushed after it went green.
**Coming:** Compze.Internals.Sql.* and Compze.Internals.Logging move to a repository of their own; 0.75.0-alpha is
Compze's last release of them, and later notices name their version. JAStudio pins Compze.Internals.Logging, so from
the next release on hold it too (`--hold Compze.Internals.Logging`) and set it to the version the notice names.

**Compze 0.76.0-alpha, done 2026-12-19 21:05** (`0616d99a0`), on compze-head's note (Magnus's topic
bf9f7a24874f42aaa8792a01640df4b9): Compze's serializer moved into Compze.Internals.Serialization and each component
builds its own. `AppBootStrapper` no longer declares `SystemTextJsonTaggregateSnapshotSerializer()`, JAStudio.Core no
longer references Compze.Serialization.SystemTextJson, and the samples package is Compze.Serialization.Testing. The
samples read back unchanged; since they check shapes, not bytes, I compared the two `CompzesJsonSerializerOptions.New`
with sherlock: identical, so the corpus files are written as before. DI, TI and Internals.Logging (0.75.0-alpha) held.
All 3,347 specifications passed on machine-manager's yes; CI green.

**Compze 0.77.0-alpha, done 2026-12-19 22:10** (`c6846ccdc`), on compze-head's note: with DI 0.70.0-alpha, all six DI
packages at one version from now on, and Compze.TypeIdentifiers 0.70.2-alpha; TypeIdentifiers.DependencyInjection
stayed at 0.70.1-alpha and Internals.Logging at 0.75.0-alpha, as the notice named them, each set by hand after the
holds. DI's `ComponentSetExclusivityGuard` went internal (unused here); a scope's failed async cleanup is reported at the
container's dispose, or rethrown on the thread pool after it closes: every specification disposes JAStudio's host, and
all 3,347 passed on machine-manager's yes. No code change; CI green.

**Compze 0.78.0-alpha, done 2026-12-19 23:50** (`0d04cc564`), on compze-head's note, which ended the hold on
Compze.UnitOfWork: it is Compze.Infrastructure's now (infra-head), at 0.78.0-alpha, same id and namespaces, so
`NoteUnitsOfWork` needed no change; Compze.Internals.UnitOfWork comes with it. Internals.SystemBX's System.Transactions
helpers moved to Compze.Internals.TransactionsBX: unused here. DI, TI and Internals.Logging unchanged. All 3,347
specifications passed on machine-manager's yes. No code change; CI green.

**Compze 0.79.0-alpha, done 2026-12-20 08:10** (`70023789f`), on compze-head's note: a store kept in tables holds rows
by TypeId (`ClassNamed` gone), and `FolderOf<T>()` with no name names a files folder by its TypeId; JAStudio names its
folders, unchanged, see [[taggregate-class-names-by-typeid]]. Held lines unchanged. machine-manager held the suite for
load, then gave the go; all 3,347 specifications passed. No code change; CI green.

**Compze 0.80.0-alpha, done 2026-12-20 08:25** (`20d2d111b`), on compze-head's note, right after 0.79.0-alpha:
`ISerializationSamples.Snapshot<TTaggregate, TSnapshot>(snapshot)` with no name knows samples by TypeId. JAStudio keeps
the named overload, matching its store's named folders. Suite held for load once more, then all 3,347 passed on
machine-manager's go. No code change; CI green.

**Compze 0.81.0-alpha, done 2026-12-20 10:55** (`683918548`), on compze-head's note: with Compze.TypeIdentifiers
0.71.0-alpha (adds `TypeId.Guid`), set by hand after the hold; TypeIdentifiers.DependencyInjection 0.70.1-alpha,
UnitOfWork 0.78.0-alpha, DI and Internals.Logging unchanged. All 3,347 specifications passed on machine-manager's yes.
No code change; CI green.

**Compze 0.82.0-alpha, done 2026-12-20 11:50** (`9c5af1639`), on compze-head's note, step 5 of Magnus's data
migrations: serialization samples record the serialized data versions they were stored at. JAStudio declares no
`[assembly: SerializedDataVersion(n)]`, so its samples stay at version 0 and the run stored none. Internals.Serialization
0.78.0-alpha and the new Compze.SerializedData 0.1.0-alpha come transitively (infra-head's). All 3,347 specifications
passed on machine-manager's yes. No code change; CI green.

**Compze 0.83.0-alpha, done 2026-12-20 12:30** (`b7ae19856`), on compze-head's note: an exactly-once endpoint's SQL
inbox and outbox delete what they have handled; JAStudio runs none. All 3,347 specifications passed on machine-manager's
yes. No code change; CI green.

**Compze 0.84.0-alpha, done 2026-12-20 13:00** (`21c67b507`), on compze-head's note, step 4 of Magnus's data
migrations: migrators for the store in tables and for SQL inboxes and outboxes, and a domain database's container
checks its serialized data versions; JAStudio keeps files and has no domain database. All 3,347 specifications passed
on machine-manager's yes. No code change; CI green.

**Compze 0.85.0-alpha, done 2026-12-20 13:30** (`ccac1885d`), on compze-head's note: migrators for the SQL tevent
store and document db; JAStudio uses neither. Suite held for load, then all 3,347 passed on machine-manager's go. No
code change; CI green (the first wait-for-ci.ps1 quit with an empty result while the run was in progress; a second wait
saw it succeed). **0.86.0-alpha is on hold:** until its notice says otherwise, JAStudio keeps `[JsonPropertyName]` for
renames and doesn't name removed members, as the skill `changing-what-the-corpus-stores` says; Compze.SerializedData's
`[RenamedFrom]`/`[RemovedMember]` apply only to a domain database's migration, and nothing migrates files.

**Compze 0.86.0-alpha, done 2026-12-20 14:40** (`6573758fd`), on compze-head's note, which settled the hold: the
samples' advice is per store, and snapshots in JSON files, all of JAStudio's, keep `[JsonPropertyName]` and
`[RemovedMembers]`. Its specifications waited for Cloyt's renaming reload (13:30) and my held sends (14:35); all 3,347
passed on machine-manager's yes. No code change; CI green.
**Coming (ti-head, 14:34):** Compze.TypeIdentifiers 0.72.0-alpha and Interning 0.73.0-alpha rename four `ITypeMap`
members, which JAStudio doesn't use; take them only with Compze.Infrastructure's and Compze's next packages, at the
versions compze-head's notice names, or Internals.Serialization fails at run time.

**Compze 0.87.0-alpha, done 2026-12-20 15:40** (`c71f7e9b6`), on compze-head's note: Compze moves onto
TypeIdentifiers 0.72.0-alpha (set by hand after the hold; TypeIdentifiers.DependencyInjection stays 0.70.1-alpha) and
Infrastructure's Internals.Serialization 0.79.0-alpha, transitively. JAStudio has no `UseStableNameStrategyForAssemblyContaining`
nor any renamed `ITypeMap` member. All 3,347 specifications passed on machine-manager's yes. No code change; CI green.
0.87.1-alpha (15:42), a fix for exactly-once endpoints whose start fails, which JAStudio doesn't use: folded into the
next upgrade, as 0.68.1-alpha was.

**Compze 0.88.0-alpha, done 2026-12-20 17:05** (`2478efa6b`), on compze-head's note: Magnus's terminology review
renamed Compze's public snames (the skill `standard-snames-and-terms` lists them in pairs). JAStudio followed in six
files: `StoreInJsonFiles`, `GetAllReferences`, and `ITaggregateJsonFiles.GetPath` / `FindTaggregate`; its own `PathOf`
methods (MediaStore, the JSON diffs, JAStudioIdentity) stay. dev_docs/taggregates/shared/the-migration.md lists the new
names. No stored or sent spelling changed. It brought 0.87.1-alpha's fix. Suite held for load, then all 3,347 passed on
machine-manager's go. CI green.

**Compze 0.89.0-alpha and 0.90.0-alpha together, done 2026-12-20 18:30** (`78240c7b9`), on compze-head's notes: 0.89
logs an at-least-once tommand's failed attempts; 0.90 is groups 4-11 of Magnus's public renames. JAStudio followed in
18 files: `ForTeventsPerUnitOfWork`, `IInMemoryFileSystem`, `UseInMemoryFileSystem`, `GetFileText`,
`DeserializeTaggregate`, `TaggregateFileIdentity`, `StorageChanges`, `UseFolder` (CorpusNoteFiles only; MediaStore's
`FolderOf` is its own), `UseMemoryPackCache`. JAStudio's own names in the old wording took the standard term too:
`CorpusNoteFiles.DeclareOnAnInMemoryFileSystemIn`, and `TeventsObservedOnTheUIThread.Registrar.ForTeventsPerUnitOfWork`.
changes-view.md and the migration document follow. Suite held for load, then all 3,347 passed on machine-manager's go. CI green.

**Compze 0.91.0-alpha, done 2026-12-20 19:18** (`a2f8b251c`), on compze-head's note: it requires DI 0.71.0-alpha, which
removes `IDependencyInjectionContainerCE` and `IServiceScopeCE`; JAStudio uses neither, so only the versions changed.
infra-head's UnitOfWork 0.79.0-alpha (container-level `ExecuteUnitOfWork` removed) is on the feed but waits for a
Compze notice to name it; `NoteUnitsOfWork.Run` already calls it on `IScopeFactory`. All 3,347 specifications passed on
machine-manager's yes. CI green.

**Compze 0.92.0-alpha, done 2026-12-20 21:15** (`b2f864d30`), on compze-head's note: with DI 0.72.0-alpha (the
concrete containers, ServiceResolver and ScopeResolver internal) and UnitOfWork 0.79.0-alpha (container-level
`ExecuteUnitOfWork` gone); groups 12 and 13 of the public renames. JAStudio followed one: `SnapshotRoundTrip.FindDifferences`
in CopiesOfTheNotes.cs. The full rename list is in the package's nuspec `releaseNotes`
(`~/.nuget/packages/compze.teventive/<version>/compze.teventive.nuspec`): check it there, not only compze-head's survey.
The migration document lists the renames. All 3,347 specifications passed on machine-manager's yes. CI green.

**Compze 0.93.0-alpha, done 2026-12-20 23:20** (`c6ad19942`), on compze-head's note: group 14 of the public renames;
the other repositories' versions unchanged from 0.92. JAStudio followed two: `ProcessIdentity.Current` in
RunningJAStudio.cs, `ISerializationSamples.FromFolder` in A_note_file_an_earlier_build_wrote.cs. Every package's nuspec
`releaseNotes` checked: nothing else used. Suite held for load, then all 3,347 passed on machine-manager's go. CI green.

**Hold Compze.Threading too, from 2026-12-20 23:21:** compze-head's heads-up: Threading 0.32.0 (Interprocess
0.33.0-alpha) renames breakingly and is raised together with the Compze release that follows it, never alone. So add
`--hold Compze.Threading` to the script's holds, and set it to what a Compze notice names. Hold `Compze.Must` with it
(`--hold Compze.Must`): utilities-head, 23:39, Must 0.21.0 goes with Threading 0.32.0, as Must 0.20.0 fails on it. JAStudio uses none of the
renamed members it named (`TakeLockTimeoutException`, `…ResumingOnTheThreadPool`, `IMutex.Global`/`Local`), nor TI's
`MapsEveryTypeThatCanBeAValue`.

**Compze 0.96.0-alpha (0.94 and 0.95 in the same move), done 2026-12-21 00:40** (`d7349ffb8`), on compze-head's note:
with TypeIdentifiers 0.73.0-alpha (TI.DependencyInjection stays 0.70.1-alpha) and UnitOfWork 0.80.0-alpha, xUnit and
xUnitBDD 0.18.0-beta; Threading, Must and DI held. No C# changed: the `CE` → `MI` extension classes need only a rebuild.
The migration document lists them; .editorconfig's stale `StringCE` became `StringBX`. All 3,347 specifications passed
on machine-manager's yes. CI green.

**Compze 0.97.0-alpha, the move onto Threading 0.32, done 2026-12-21 02:38** (`f988d08e0`), on compze-head's note: Threading
0.32.0 is a binary break, a package built on 0.31 fails at run time wherever it awaits through `caf()`, so the whole set
moved in one step: Threading 0.32.1, Interprocess 0.33.2-alpha, DI 0.73.0-alpha, Must 0.21.0, UnitOfWork 0.81.0-alpha,
Internals.Logging 0.76.0-alpha. JAStudio's one edit: `IProcessLock.FindLastHolderDescription()` in `CorpusCheckoutLock.On`,
whose zero-timeout take Interprocess 0.33.1 fixed on Linux. Before the suite, checked the built Compze DLLs for the old
type names (`ResumingOnTheThreadPool`): none. Suite held for load, then all 3,347 passed on machine-manager's go. CI green.

**Compze 0.98.0-alpha, done 2026-12-21 10:01** (`af9d09efc`), on compze-head's note: only Compze's nine lines, no code;
`AssertEachReadsBack` now also requires samples of at-least-once tommands, of which JAStudio stores none. All 3,347
specifications passed on machine-manager's yes. CI green.

**Compze 0.99.0-alpha, done 2026-12-21 10:41** (`f95c82353`), on compze-head's note: only Compze's nine lines, no code;
`ISerializationSamples.FromFolder` split in two overloads, JAStudio's call unchanged. Suite held for load, then all 3,347
passed on machine-manager's go. CI green.

**Compze 0.100.0-alpha, skipped 2026-12-21 14:52:** compze-head said skipping it until the next release is fine: typermedia
addressed to one of several endpoints, and renames in the administration API, none of it JAStudio's. The next upgrade takes
it along.

**Compze 0.101.0-alpha, with the skipped 0.100.0-alpha, done 2026-12-22 20:57** (`108fd73b2`), on compze-head's note: only
Compze's nine lines, no code; both change typermedia and the administration API, which JAStudio doesn't use. All 3,347
specifications passed on machine-manager's yes. CI green.

**Compze 0.102.0-alpha, skipped 2026-12-23 15:07:** compze-head offered it: timer fixes in endpoints, and the SQL packages,
neither used here. 0.103.0-alpha is to follow with DI 0.74.0-alpha, and takes it along.

**Compze 0.103.0-alpha, with the skipped 0.102.0-alpha, done 2026-12-23 15:23** (`e8594b62e`), on compze-head's note: with
DI 0.74.0-alpha; only versions, no code. nuget.config names nuget.compze.net (`9d1e737da`). All 3,287 specifications
passed. CI green.

**Compze 0.104.0-alpha, skipped 2026-12-23 16:26:** compze-head offered it: exactly-once endpoints, and migrations of a
domain database, neither used here. The next upgrade takes it along.

**Compze 0.105.0-alpha, with the skipped 0.104.0-alpha, done 2026-12-23 19:46** (`d48872b07`), on compze-head's note: the
local tessaging engine checks at its first use that the container can supply what every handler and observer takes as
parameters, so a handler taking an unregistered component stops JAStudio's start (`CoreAppHost` resolves the engine). Only
versions changed. All 3,287 specifications passed, and a headless JAStudio started. CI green.

**Compze 0.108.0-alpha, with the skipped 0.106.0-alpha and 0.107.0-alpha, done 2026-12-24 06:04** (`a6cbd96f9`), on
compze-head's note: with Compze.xUnit and Compze.xUnitBDD 0.18.1-beta. A specification declares the stores of its samples:
`A_note_file_an_earlier_build_wrote` takes `stores => stores.MemoryImageStateStore()` from the new package
Compze.Teventive.MemoryImageStateStore.Testing; the pin of TeventStore.Abstractions is gone. `ITevent` lost its internal
member, so CA1040 (Avoid empty interfaces) flags a tevent interface without members: suppressed on `IConfigurationChanged`
with a `todo:compze:`, and the wish that Compze's analyzers suppress it is on Magnus's topic
b4c2a6901a0e4b3b987c7e698d039250. All 3,287 specifications passed. CI green.

**Compze 0.109.0-alpha, skipped 2026-12-24 12:29:** compze-head offered it: how exactly-once tevents are sampled, and
JAStudio samples only snapshots. The next upgrade takes it along. That one brings the CA1040 wish, which Magnus approved
(compze-head, 12:29): delete the suppression and its `todo:compze:` in Configuration/IConfigurationChanged.cs with it.

**Compze 0.110.0-alpha, with the skipped 0.109.0-alpha, done 2026-12-24 13:25** (`e22bacaa1`), on compze-head's note: with
infra-head's Compze.Abstractions and Compze.Internals.SystemBX 0.110.0-alpha, which no longer follow Compze's version.
The CA1040 wish is granted, and the suppression at `IConfigurationChanged` is gone. All 3,287 specifications passed. CI green.

**Compze 0.111.0-alpha, done 2026-12-24 14:22** (`f7d5a03ab`), on compze-head's note: transport protocol 7, and the
original exception's type and message on `TessageHandlerFailedException`; JAStudio uses neither. Only Compze's seven lines
changed. All 3,287 specifications passed. CI green.

**Compze.Internals.Contracts 0.9.0 replaces Compze.Contracts, done 2026-12-24 15:15** (`ecbc531cf`), on utilities-head's
note: with Compze.SystemBX 0.8.0-beta and Compze.Must 0.22.0. The namespace is renamed in 67 files. Compze.Contracts 0.8.0,
its last release, stays pinned among the packages that come only through others, since some still bring it in: a using of
the old namespace compiles, so grep for it. All specifications passed on CI.

**Compze 0.114.0-alpha, with the skipped 0.112.0-alpha and 0.113.0-alpha, done 2026-12-24 16:01** (`2eceff121`), on
compze-head's note: Compze is built on Compze.Internals.Contracts, with infra-head's Abstractions and Internals.SystemBX
0.111.0-alpha, Internals.Logging 0.77.0-alpha and UnitOfWork 0.82.0-alpha. Only DependencyInjection, Threading and
TypeIdentifiers still bring in Compze.Contracts and throw its exception types: a `catch` or a specification naming an
assertion's exception of theirs must name `InvalidOperationException` or `ArgumentException`, from which both packages'
types derive. All 3,287 specifications passed. CI green.

**Compze 0.116.0-alpha, with the skipped 0.115.0-alpha, done 2026-12-24 16:42** (`b2e95b7ee`), on compze-head's note:
Compze.Serialization.Testing, infra-head's from now on, replaces Compze.Teventive.MemoryImageStateStore.Testing, whose
package and pin are gone. The namespace of that name lives on in Compze.Teventive.MemoryImageStateStore, for the file
system in memory, so its other usings stay. `A_note_file_an_earlier_build_wrote` lists each snapshot with `Sample`, and
requires a sample of every class derived from `CorpusNoteDto`. The stored samples are unchanged, in `Snapshots`; a new one
goes directly in `SerializationSamples`. All 3,287 specifications passed. CI green.

**Compze 0.117.0-alpha, done 2026-12-24 17:40** (`ecad68622`), on compze-head's note: only Compze.Teventive and its two
MemoryImageStateStore packages. Compze.Tessaging and Compze.Tessaging.Abstractions stay at 0.116.0-alpha: they are
released by tessaging-head from now on, with versions of their own. No code of what JAStudio uses changed. All 3,287
specifications passed. CI green.

**Compze 0.118.0-alpha, done 2026-12-24 19:27** (`15f857106`), on compze-head's note: no package brings in Compze.Contracts
any more, and its pin is gone. With it, everything it requires, each at the version the note named: Tessaging, its
Abstractions and Serialization.Testing 0.117.0-alpha, Threading 0.33.0, Threading.Interprocess 0.34.0-alpha, Must 0.23.0,
DependencyInjection 0.75.0-alpha, TypeIdentifiers 0.74.0-alpha and its DependencyInjection 0.71.0-alpha, Abstractions and
Internals.SystemBX 0.112.0-alpha, Internals.Logging 0.78.0-alpha and UnitOfWork 0.83.0-alpha. No code changed. All 3,287
specifications passed. CI green.

**Compze 0.120.0-alpha, with the skipped 0.119.0-alpha, done 2026-12-24 22:13** (`db3be48d0`), on the note from
compze-head: Teventive and its two MemoryImageStateStore packages, with Compze.Tessaging and Compze.Tessaging.Abstractions
0.119.0-alpha. It breaks only `TypermediaClient`, and which exception a call throws when its handler is unavailable:
JAStudio uses neither. No code changed. All 3,287 specifications passed. CI green.

**Compze 0.121.0-alpha, done 2026-12-24 23:58** (`b57eee5ac`), on the note from compze-head: Teventive and its two
MemoryImageStateStore packages, with Compze.Tessaging and Compze.Tessaging.Abstractions 0.121.0-alpha,
DependencyInjection's four packages 0.76.0-alpha and UnitOfWork 0.84.0-alpha. Async work passed to
`IScopeFactoryUnitOfWorkRunner.ExecuteUnitOfWork`, `IScopeFactoryMI.ExecuteInIsolatedScope` or `TransactionScopeBX` is
compile error CS0619: JAStudio does it nowhere. No code changed. All 3,287 specifications passed. CI green.

**Compze 0.123.0-alpha, with the skipped 0.122.0-alpha, done 2026-12-25 22:47** (`7206af211`), on the note from
compze-head, which came with the code change as a diff: only Teventive and its two MemoryImageStateStore packages. Each
class of note and its indexes are declared where they are persisted, in `CorpusNoteFiles`, no longer in `AppBootstrapper`;
`UseFolder` is gone; `IEnvironmentSpecificDependenciesRegistrar.DeclareWhereTheNotesAreKept` is `DeclareNotesIn`. The
headless JAStudio loaded all 79,896 notes and changed no file. All 3,287 specifications passed. CI green.

**Compze 0.125.0-alpha, with the skipped 0.124.0-alpha, done 2026-12-26 14:37** (`0aaea5201`), on the note from
compze-head: Teventive and its two MemoryImageStateStore packages, with Compze.Tessaging and Compze.Tessaging.Abstractions
0.121.3-alpha and Compze.Abstractions 0.113.0-alpha. Taggregates are equal by actual type and id, `==` included, so
`Note.JPNote` no longer has an `Equals` and `GetHashCode` of its own. Equal notes can hold different states: whether a note
changed is a question for `ReferenceEquals`. JAStudio's compiled code uses `==` on notes only against null. All 3,287
specifications passed. CI green.

**At every upgrade, set each package to the version the Compze notice names,** and leave the others: since 0.117.0-alpha
only Teventive's three packages have Compze's version. Several require one exact version of another, so a mix gives NU1608
(detected package version outside of dependency constraint).
