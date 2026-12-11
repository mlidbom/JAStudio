---
name: write-scripts-holding-prose-with-the-write-tool
description: A Bash heredoc holding a Python script with apostrophes in prose can fail in this harness; write the script with the Write tool and run the file
metadata:
  node_type: memory
  type: reference
  originSessionId: 0add3470-0227-415f-9c40-e25c287e6d13
  modified: 2026-11-15T11:16:07.858Z
---

On Magnus's Windows machine, a Bash tool call that feeds Python through a quoted heredoc (`python - <<'EOF'`) has failed
with "unexpected EOF while looking for matching `''" before the script ran, when the script held prose with apostrophes:
on 2026-11-15, twice, the second time with backslash-escaped apostrophes (`\'`) inside single-quoted Python strings.
Heredocs whose apostrophes were inside double-quoted Python strings ran fine the same day.

**How to apply:** an edit script that holds prose, such as doc comments or document text, goes to the scratchpad with
the Write tool, and the Bash call runs the file. Short scripts without apostrophes are fine as heredocs.

The cause isn't verified. My guess is how the harness wraps the command, since bash itself doesn't read inside a quoted
heredoc.
