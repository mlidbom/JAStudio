---
name: fix-every-instance-of-a-cause
description: "when a failure's cause is general, search the code for every place it applies before reporting the fix; one fixed place cost Magnus a second restart of Anki"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 64205878-4f21-40e4-8201-434ec2a97446
  modified: 2026-11-15T10:33:19.611Z
---

When a failure turns out to have a general cause, such as "a .NET host built under pythonnet has no content root", search
the whole source for every place the cause applies, and fix them all, before telling Magnus it's fixed.

Claude's own lesson, 2026-11-15, not Magnus's words: JAStudio failed when Anki was started from the Start menu. Claude
fixed the one host named in the stack trace (`d8480ac05`). Magnus restarted Anki and got the same error from a second
host, JAStudio's MCP server, which one grep for the builders would have found (`2bfa17b40`).

**Why:** each round through Magnus costs a build, a restart of Anki and his report of what he sees.

**How to apply:** after finding the cause, grep for the API or pattern that carries it, list every hit, and say in the
report which were fixed and which don't need it. Related: [[commit-by-path-with-a-pathspec]].
