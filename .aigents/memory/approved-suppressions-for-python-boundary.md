---
name: approved-suppressions-for-python-boundary
description: "A suppression Magnus approved at Anki's boundary: pyright reportUnknownMemberType on Anki hooks whose types pyright can't resolve"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 80ff4358-fe71-4a05-a6ee-db79fe1e71f5
  modified: 2026-12-02T10:00:00.000Z
---

Magnus approved (2026-11-08) `# pyright: ignore[reportUnknownMemberType]` on registering a callback with an Anki hook
whose generated type pyright can't resolve, with the reason on the same line, beyond the BDD `InconsistentNaming`
suppression in the never-suppress rule. Example: `gui_hooks.operation_did_execute`, whose parameter is named
`"anki.collection.OpChanges"` in a module that never runs `import anki.collection`. The `types-protobuf` stubs don't fix
it (tried 2026-11-08).

He approved `// ReSharper disable once UnusedMember.Global used from python` on C# members only Python called the same
day. Nothing in C# is called from Python since pythonnet was deleted (2026-12-02), so it has no use left: a C# member
that nothing calls is dead code.

**Why:** the diagnostic comes from the boundary, not from a defect: Anki's generated hook annotations can't be resolved.

**How to apply:** use it in exactly this situation without asking. Any other suppression still needs Magnus's OK first.
