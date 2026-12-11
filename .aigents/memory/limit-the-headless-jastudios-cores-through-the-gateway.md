---
name: limit-the-headless-jastudios-cores-through-the-gateway
description: "To hold the headless JAStudio to N cores, as machine-manager asks for full rebuilds, set the affinity of your own JAStudio MCP gateway process: its build and headless JAStudio inherit it"
metadata:
  node_type: memory
  type: reference
  originSessionId: da8c67c1-a0f1-4950-ab5e-fbf80edc3295
  modified: 2026-12-11T16:19:14.224Z
---

The headless JAStudio is started by the JAStudio MCP gateway (`start_headless_jastudio`), not by your shell, so
`DOTNET_PROCESSOR_COUNT` can't be given to it. Windows children inherit their parent's processor affinity, so set it on
your own gateway before starting: the `dotnet ...JAStudio.Mcp.Gateway.dll` process whose parent `pwsh` is a child of your
`claude.exe` (find it with `Get-CimInstance Win32_Process` and the command line `Mcp.Gateway`). Then
`(Get-Process -Id <gateway>).ProcessorAffinity = [IntPtr]0xFF` holds the build and the headless JAStudio to 8 logical
processors. Verified 2026-12-11: a full rebuild used about 7.3 cores of processor time per second of wall time.

A parameter on `start_headless_jastudio` for the processor count would be the better tool; not built yet.
