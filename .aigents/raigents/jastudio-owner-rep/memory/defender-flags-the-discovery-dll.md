---
name: defender-flags-the-discovery-dll
description: "2026-12-09 Defender flagged the Compze upgrade's build of JAStudio.Mcp.Discovery.dll as Backdoor:Win32/Kirts: a chance byte match; fix = merge, build on main, scan with MpCmdRun before copies; rule proposal on 0fa6459b"
metadata:
  node_type: memory
  type: project
  originSessionId: e4e090ec-a428-4cb4-9fe7-112abcfa7ee1
  modified: 2026-12-09T22:42:27.388Z
---

**What happened:** at 23:35 and 23:38, Windows Defender quarantined copies of `JAStudio.Mcp.Discovery.dll` from
haigent `jastudio-compze-systemce-0-24`'s build ([[compze-systemce-0-24-upgrade]]), in the gateway's copies under
`%LOCALAPPDATA%\JAStudio` (`headless\runtime-of-gateway-*` and `mcp-gateway\build-for-process-*`). Main's build isn't
flagged. Copies under `C:\Dev` aren't scanned on write.

**The cause, found 23:41:** a chance match on the bytes, not the code. `MpCmdRun.exe -Scan -ScanType 3 -File <dll>
-DisableRemediation` reports without removing (exit 2 = threat). Of the 26 runs of differing bytes, putting main's bytes
back in any one of 5 clears it: the PE TimeDateStamp at offset 136 (a hash of content in deterministic builds),
AddressOfEntryPoint, a data directory, the .text section header, and the start of .text. The script is
`C:/Dev/AgentTMP/a43b85ab/defender-bisect/bisect.py`.

**Plan told Magnus on 0fa6459bb47e45969729c8445ff8ed46:** at the upgrade's merge, build on main, scan the new dll with
MpCmdRun before any gateway copies it; if flagged, a trivial change to the sproj, then scan again. The report to Microsoft
and the move to TEMP are withdrawn.

**Magnus, 23:41:** "Please stop it with the suggestions that I spend tons of time trying to convince mega corporations
that they have bugs." He thought it was a universal rule already. It wasn't; at 23:49 he gave the text, and I wrote it as the
catalog's `rules/universal/008-no-problem-reports-to-big-corporations.md` (86f0bea). tooling-with-magnus wrote it at the
same time; I left the duplicate and the telling of running aigents to it.

**Settled 2026-12-10 00:17:** main's build after the merge scanned clean, and the headless JAStudio started on it three
times without a detection.
