# The standalone JAStudio

**JAStudio with its workspace window, as a program of its own** (Magnus, 2026-11-13), as it was inside Anki. It
runs from Rider, on the checkout Rider has open, so two checkouts' JAStudios, such as main's and a branch's, can
run side by side and be compared: Anki allows one instance at a time.

**Since 2026-11-15 it calls the Anki that runs beside it, over HTTP,** where it had no Anki at all: see
[What is Anki's](#what-is-ankis-it-calls-the-anki-that-runs-for) below. **Since 2026-12-02 it's the JAStudio**: the Anki
add-on no longer loads JAStudio into Anki, and asks the standalone JAStudio for what Anki shows of JAStudio
(`moving-jastudio-out-of-anki.md`, "The changeover, as built"). JAStudio inside Anki, and pythonnet, which loaded it, are
gone since the same day.

The project is `JAStudio.StandaloneHost`, beside `JAStudio.HeadlessHost`, the headless JAStudio, which has no screen
and serves JAStudio's MCP server.

## Running it

Run the Rider run configuration **Standalone JAStudio** (`.run/Standalone JAStudio.run.xml`). It builds
`JAStudio.StandaloneHost`, copies the build to the folder it runs from, and starts the copy on the checkout Rider has
open, `$PROJECT_DIR$`. Started by hand, it takes the checkout's folder as its one argument.

**It runs from a copy of its build,** `JAStudio.StandaloneHost/bin/copy-it-runs-from`, which
`copy-the-build-to-run-it-from.ps1` beside the project makes, through the run configuration **Copy the build of the
standalone JAStudio**. Run from its build output, it would lock the files it has loaded for as long as it runs, and
every build of the solution that recompiled them would fail on them (2026-11-15). So builds don't touch what runs, and
each start runs the newest build. The headless JAStudio and the MCP gateway run from copies for the same reason (see
`jastudio-mcp.md`). The copy takes about 0.3 s. While a standalone JAStudio of the checkout runs from the copy, the
script refuses to replace it, saying so.

What we found about Rider while setting this up (2026-11-16, and later where dated):

- **A shell-script configuration's interpreter must be a path to an existing file.** Before running the configuration as
  a step before launch, Rider checks it, and fails with only "cannot start before run task" when it isn't. A bare
  `pwsh` failed, and so would pwsh installed from the Microsoft Store, which is reachable only through an alias in the
  user's folder. So the copy runs in Windows PowerShell, at the same path on every Windows.
- **Rider took in a change made on disk to an existing run configuration only after the solution was reopened.** A
  new configuration file it found at once.
- **Rider refuses to start a configuration whose exe isn't there, before it runs the steps before launch** (2026-12-11).
  So in a checkout the standalone JAStudio hasn't run in yet, it says "Invalid exe path": build the solution and run
  **Copy the build of the standalone JAStudio** once, then **Standalone JAStudio** keeps the copy fresh. Making the copy
  in every build instead would cost each checkout another 342 MB, most of which never run it.
- **A rebuild in Rider still stops the running standalone JAStudio before it builds,** running from the copy or not:
  Rider stops a running configuration whose project it rebuilds. What the copy changed is every other build: one from
  the command line, such as the Definition of Done's or another session's, succeeds and leaves it running.

**Without Rider, `dev_scripts\start-the-standalone-jastudio.ps1` starts it from a copy of the build,** in
`bin\the-copy-that-runs`, which it brings up to date with `robocopy /MIR` first. A running JAStudio holds the files it
started from, so one started from the build makes every build of it fail until it closes. Started from the copy, it
leaves the build free: an aigent builds whenever work reaches `main`, and Magnus's next start takes it in (Magnus,
2026-12-11). His Start menu entry **JAStudio** runs the script with no console window:
`conhost.exe --headless "C:\Program Files\PowerShell\7\pwsh.exe" -NoProfile -ExecutionPolicy Bypass -File
"C:\Dev\JAStudio\dev_scripts\start-the-standalone-jastudio.ps1"`.

## What it works on

It works on the source checkout it was started on, so everything comes from the checkout's files:

| What | Where |
|---|---|
| The notes | the checkout's corpus checkout, `corpus` |
| The readings mappings | `corpus/readings-mappings.txt` (`FileReadingsMappingsSource`) |
| The configuration | `user-files/configuration.json` (`ConfigurationFile`) |
| Every window's size and place | `user-files/window-places.json` (`RememberedWindowPlaces`) |
| The workspace's tabs and search | `user-files/workspace-state.json` (`SavedWorkspaceState`) |

The workspace window is the same one, made by the same call (`UIApp.InitializeWorkspaceWindow`), with the same main
menu. It shows at once, and the collection loads in the background.

The configuration was Anki's to keep until 2026-11-13, as the add-on's config in `src/meta.json`. JAStudio keeps it
itself now, in `configuration.json` among its user files (`ConfigurationFile`). Until 2026-12-03 it started from what Anki
kept where it found no `configuration.json`; by then every checkout with a configuration of Anki's had taken it over.

## What is Anki's, it calls the Anki that runs for

Anki is a program beside it, which starts, ends and opens another profile on its own. The standalone JAStudio
finds the Anki that runs through the access file the Anki add-on writes, and calls it over HTTP (`AnkiOverHttp`).
How it's built is in `moving-jastudio-out-of-anki.md`,
under "The standalone JAStudio calls the Anki that runs, as built".

- **While Anki runs with a profile open,** it has what JAStudio inside Anki had of Anki: the study-notes, read as
  it loads and at each sync, with their studying statuses and Anki tags; the Sync button; importing; Anki's
  browser and previewer; suspending and unsuspending cards.
- **While Anki can't be used,** it loads all the same, with no study-notes: every note shows as not studied, none
  has Anki tags (`anki::`, the priority tags), a kanji has no default primary vocab, and searches on studying
  find nothing. Nothing saved to the corpus depends on these. The Sync button, asked to sync, says why Anki can't
  be used. Once it can, a sync reads the study-notes.
- **It works with the collection Anki had open at its first call.** When Anki opens another profile, the Sync
  button says so, and offers to use the collection Anki has open instead.
- **Whichever checkout it runs on, it calls the one Anki that runs.** A sync from a branch's standalone JAStudio
  writes the study-notes that differ from that checkout's corpus into Anki, and runs the import profiles that run
  automatically, which take their raw notes out of Anki and into that checkout's corpus.
- **What Anki shows of JAStudio comes from the primary JAStudio,** the first started of the JAStudios that run: the
  cards' pages, the note view shortcuts, Ctrl+S, Ctrl+Shift+O and Ctrl+O, the JA Studio menu, and the settings of
  Anki's scheduling and reviewer. While none runs, Anki's cards of JAStudio's note types say so.

The seams: `SRSAvailability` (`AnkisAvailabilityOverHttp`), `ISRSStudyNotes`, `ISRSTagOperations`, `ISRSWindows`,
`ISRSMedia` and `IAnkiRawNotes`, each implemented by the Anki integration, `JAStudio.Anki`.

## One JAStudio per corpus checkout

Two JAStudios saving notes to one corpus checkout would each overwrite the other's edits. So every JAStudio, inside
Anki, standalone or headless, holds the corpus checkout it works on for as long as it runs (`CorpusCheckoutLock`, in
`CoreApp`), and one started on a checkout another holds refuses to start, saying so.

The hold is a lock between processes, Compze's `IProcessLock`, on a file beside the corpus checkout, `corpus.lock`. The
system lets go of it when the process ends, however it ends, so a crash leaves no lock behind. The file stays, with
`corpus.lock.holder` beside it, which says which JAStudio held it last: a JAStudio refused the checkout names the one
that holds it.

## Its MCP server

It runs JAStudio's MCP server from its start, before the collection has loaded, and announces it among the running
JAStudios (`RunningJAStudios`), so Claude can connect to it, as `standalone-<branch>`, such as `standalone-unidic`, and
to several JAStudios at once, such as to compare how two branches parse (Magnus, 2026-11-13). See `jastudio-mcp.md`.

## Closing it

Closing the workspace ends the standalone JAStudio, after saving the workspace's state and the window's place
(`WorkspaceWindow.ClosingItEndsJAStudio`, from Avalonia's shutdown mode). Ctrl+Shift+O, in the workspace or in Anki,
minimizes it, where JAStudio inside Anki hid it: hidden, the standalone JAStudio would have no window left to bring it
back from while Anki doesn't run, and would hold its corpus checkout unseen.
