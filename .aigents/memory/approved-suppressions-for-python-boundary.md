---
name: approved-suppressions-for-python-boundary
description: "Suppressions Magnus approved at Anki's boundary: pyright reportUnknownMemberType on Anki hooks pyright can't resolve, and reportAny on values Anki types as Any"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 80ff4358-fe71-4a05-a6ee-db79fe1e71f5
  modified: 2026-12-11T11:59:47.289Z
---

Magnus approved (2026-11-08) `# pyright: ignore[reportUnknownMemberType]` on registering a callback with an Anki hook
whose generated type pyright can't resolve, with the reason on the same line, beyond the BDD `InconsistentNaming`
suppression in the never-suppress rule. Example: `gui_hooks.operation_did_execute`, whose parameter is named
`"anki.collection.OpChanges"` in a module that never runs `import anki.collection`. The `types-protobuf` stubs don't fix
it (tried 2026-11-08).

He approved (2026-12-11) `# pyright: ignore[reportAny]` on a value Anki's API types as `Any`, such as what its database
returns (`col.db.scalar`), a deck's or note type's dict, or `aqt.dialogs.open`, when the value goes straight into a
checking conversion such as `typed.str_`, `typed.int_` or `checked_cast`, with the reason on the line. Example:
`col_read_json` in `anki-addon/addon/jastudio/anki_http/functions_on_the_collection.py`. Every way around it goes
through Anki's private API.

He approved `// ReSharper disable once UnusedMember.Global used from python` on C# members only Python called the same
day. Nothing in C# is called from Python since pythonnet was deleted (2026-12-02), so it has no use left: a C# member
that nothing calls is dead code.

**Why:** the diagnostic comes from the boundary, not from a defect: Anki's generated hook annotations can't be resolved,
and Anki types its database values and dicts as `Any`.

**How to apply:** use them in exactly these situations without asking. Any other suppression still needs Magnus's OK first.
