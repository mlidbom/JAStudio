---
name: minimum-screen-1920x1080
description: "JAStudio may require a screen of at least 1920×1080; don't design layouts for smaller screens"
metadata:
  node_type: memory
  type: project
  originSessionId: 80ff4358-fe71-4a05-a6ee-db79fe1e71f5
  modified: 2026-11-08T06:30:09.403Z
---

JAStudio may require a computer with a screen of at least 1920×1080 (Magnus, 2026-11-08: "I'm not building this super
complex software with the assumption that it will run on stone-age computers").

**Why:** it came up when the window specifications' renders showed the options dialog at about 1050×830; Magnus ruled
that fine. Earlier the same day the import profiles window was split in two because it barely fit his 4K monitor, which
was too much even for 1920×1080.

**How to apply:** size windows to fit 1920×1080 (allowing for Windows' scaling and the taskbar), not laptop screens of
1366×768 or 720 logical pixels high. Don't flag a window as too big unless it exceeds that.
