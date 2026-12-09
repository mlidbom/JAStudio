---
name: anki-addon-will-drop-dotnet-for-http
description: "The Anki add-on has no .NET (changeover f588a0b2f, 2026-12-02, Magnus's trial passed) and pythonnet is deleted the same day: try the add-on in an Anki of its own"
metadata:
  node_type: memory
  type: project
  originSessionId: a6bfc42f-7848-4e08-9bf1-a1cf1115cbf1
  modified: 2026-12-02T10:00:00.000Z
---

.NET is out of the Anki add-on: Anki talks HTTP with JAStudio, which runs as a program of its own, the standalone JAStudio (Magnus, 2026-11-14: "no .NET will be removed from the anki addon. Anki will talk http with jastudio"). The changeover, commit f588a0b2f, was built 2026-12-02, and Magnus tried it in his own Anki that day: "It all just works!" (topic 4e566e5bd455f9a940633f28ac09aed0). He then had pythonnet and all that only it used deleted at once: "I want it all gone now. We are not going back :)" (topic 3307cfc1aa8641e698680b738f9e16d4, branch `delete-pythonnet`).

**Why:** it continues the move toward running JAStudio without Anki (the standalone and headless JAStudios, JAStudio keeping its own configuration since 2026-11-13).

**How to apply:**
- There is no way back through a revert: don't propose one.
- The add-on in a real Anki is tried in an Anki of its own (`dev_scripts/start-an-anki-of-its-own.ps1`, driven by `run-in-the-anki-of-its-own.ps1`), never by clicking on Magnus's desktop.
- The design, with what is decided, what is deferred and what's left (step 7: starting, installing and publishing JAStudio), is in `dev_docs/moving-jastudio-out-of-anki.md`: read it before any work on the Anki add-on or on what crosses between Anki and JAStudio.
