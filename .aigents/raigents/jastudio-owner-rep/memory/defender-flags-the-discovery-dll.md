---
name: defender-flags-the-discovery-dll
description: "2026-12-09 23:35 Defender quarantined a gateway runtime copy of JAStudio.Mcp.Discovery.dll as Backdoor:Win32/Kirts, a false positive; asked Magnus on 0fa6459b to move the gateway's copies under $env:TEMP"
metadata:
  node_type: memory
  type: project
  originSessionId: e4e090ec-a428-4cb4-9fe7-112abcfa7ee1
  modified: 2026-12-09T22:38:21.041Z
---

**What happened:** at 23:35, Windows Defender quarantined
`%LOCALAPPDATA%\JAStudio\headless\runtime-of-gateway-90036\JAStudio.Mcp.Discovery.dll`. That was the runtime copy of
the headless JAStudio that the gateway of haigent `jastudio-compze-systemce-0-24` had made of its 23:31 build
([[compze-systemce-0-24-upgrade]]). Only 259 of its 14,848 bytes differ from main's build: stamps, paths and version
numbers. The identical builds under `C:\Dev` weren't flagged; Defender apparently doesn't scan there.

**Open on Magnus's topic 0fa6459bb47e45969729c8445ff8ed46 (moved to me from tooling-with-magnus):** I recommended that
the gateway put its copies (`headless\runtime-of-gateway-*`, set in `HeadlessJAStudioFolders`, and
`mcp-gateway\build-for-process-*`, made by whatever launches the gateway) under the aigent's `$env:TEMP`
(`C:\Dev\AgentTMP\…`), which Defender doesn't scan. It's my tooling, but I asked first, as it amounts to choosing a
folder Defender skips. Optionally, he reports the false positive to Microsoft himself. On his yes, make the change and
tell tooling-with-magnus. It asked to hear if a fresh build is flagged again.

**It recurred at 23:38** on the haigent's restart. I put three choices to Magnus on 0fa6459b: the move to TEMP
(recommended), his report to Microsoft, or both. tooling-with-magnus recommended the report and no exclusion.
