---
name: no-permanent-profiling-tools
description: Magnus, 2026-12-22 — profiling and measuring is done with profilers or throwaway code, never with tools built into JAStudio or its scripts
metadata:
  type: feedback
---

Never build a permanent tool for profiling or measuring: no MCP tool, script or specification that times parsing, counts
objects in memory, samples allocations or the like. Use a profiler, or write temporary code and throw it away.

**Why:** Magnus, 2026-12-22, on [Monster 3: The parsing speed and memory meters in the MCP server](cloyt:topic?id=0ccbeceb2c314e2c8e5c60712541e99a):
"We do not built permanent tools to do profiling. Profiling is done with profilers or temp code and then thrown away".
Five such tools, about 670 lines, were each used for a day or a few in November and then only cost upkeep and test time.

**How to apply:** when a measurement is needed, use the skill `profiling-dotnet`, or put the code in your temp folder.
Record what was found in the document on the subject, such as `dev_docs/parsing-speed.md`, not the tool that found it.
