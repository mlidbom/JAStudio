---
name: backslashes-halve-in-python-heredocs
description: "A doubled backslash in a Python heredoc sent through the Bash tool arrives single, so escapes and Windows paths corrupt the written file"
metadata:
  node_type: memory
  type: feedback
  originSessionId: f7f3b8ed-c079-45a6-a1b2-b5328a09b167
  modified: 2026-11-16T09:06:10.577Z
---

A Python script sent through the Bash tool in a heredoc loses one level of backslashes on the way: a doubled backslash
followed by `n` arrived as a single one, which Python turned into a line break, and a Windows path written with doubled
backslashes lost its `t` to a tab. Both went into committed documents before I saw them (2026-11-16, the taggregates
exploration, twice).

**Why:** the same family as [[unicode-escapes-in-written-files]]: what I type as an escape reaches the tool already
interpreted once.

**How to apply:** in such scripts write paths with forward slashes and no backslash escapes at all; for text that must
hold backslashes use the Edit or Write tool; after a script wrote a document, grep it for tabs and for broken lines.
See also [[write-scripts-holding-prose-with-the-write-tool]].
