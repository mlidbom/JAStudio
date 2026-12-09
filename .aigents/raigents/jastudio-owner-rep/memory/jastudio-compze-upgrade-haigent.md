---
name: jastudio-compze-upgrade-haigent
description: "Compze upgraded to Tessaging 0.40 and the rest, 2026-12-09 (main 6ebc8f15c); reported on topic 64b58379d782442a9aef0b1211038bc5; 7 todo:compze: and 10 CA2000 pragmas left"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T12:22:05.166Z
---

**Done 2026-12-09 13:20:** the haigent `jastudio-compze-upgrade` raised every Compze package to its newest (Tessaging
0.40, Teventive 0.20, Threading 0.24.1, Serialization.SystemTextJson 0.5.0, SystemCE 0.23.0-internal, ...; main
12b8eef4e), deleted EntityIdExtensions (8367bf487), and replaced `ExclusiveHoldOnAFile` with Compze's `IProcessLock` for
the corpus checkout lock and the primary JAStudio (6ebc8f15c: lock files and `.holder` files now stay; a refusal names
the holder). Reported to Magnus on 64b58379d782442a9aef0b1211038bc5 with the restart; machine-manager told.

**Left:**
- **All 10 CA2000 pragmas stay:** CA2000's own blind spot for ownership handed on in a try/catch, not something
  Compze's suppressor could cover.
- **7 `todo:compze:` comments stay:** five wait on Compze.Must (no release past 0.14.0), and two on SystemCE helpers
  it doesn't have (SubsetsExtensions, ZipArchiveEntryExtensions).
- **Untested:** whether a JAStudio on old code and one on new code keep each other off a corpus checkout during the
  change-over. The haigent reasoned that they do.
