---
name: machine-load-test-kit
description: "JAStudio's part of the coordinated machine load test is in C:\\Dev\\machine-load-test\\jastudio; its README says how to arm, run, report and remove it"
metadata:
  node_type: memory
  type: reference
  originSessionId: be266f05-3cba-4c66-87db-1458bc6dfa3b
  modified: 2026-11-18T08:52:19.914Z
---

Magnus keeps a coordinated machine load test ready to rerun (2026-11-18: "Keep it easy to run more tests"). It recreates
the heaviest development load this machine has seen: several projects' builds and tests at once. The whole test is
described in `C:\Dev\machine-load-test\README.md`, and a coordinating session runs it. In the first round that was
`unresponsive-machine`.

JAStudio's part is in `C:\Dev\machine-load-test\jastudio`. It runs main's full build and tests, and a worktree's UI
specifications in a loop, with a sampler of processes, memory and ports. Its `README.md` says how to arm, run, report and
remove it, and the logs of every run are kept in `run-HHMM/` beside it.

**How to apply:** when a session is asked to take part in a load test as JAStudio's rep, follow that README rather than
building a new setup. Arm only when the coordinator asks.
