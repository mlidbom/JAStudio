---
name: serialization-samples-of-the-notes-haigent
description: "Done 2026-12-18 20:15 (6006dcd44, e3741c0dc): serialization samples of the three note snapshots; its Compze wish on topic 6508a0f9, waiting for Magnus"
metadata:
  type: project
---

**Done 2026-12-18 20:15** by haigent `serialization-samples-of-the-notes` (pow 1a2970fb2e57163052f7ffde3a1ca89f, archived
by itself), my call on compze-owner-rep's note that Compze 0.67.0-alpha's samples package is optional: specification
`JAStudio.Core.Specifications.Storage.A_note_file_an_earlier_build_wrote`, values in
`NoteSnapshotsWithEveryMemberHoldingAValue.cs`, samples in `Storage/SerializationSamples/Snapshots`. The skill
`changing-what-the-corpus-stores` and rule 045 now cover a change to a note's DTO. CI green.

**Why:** the stored DTOs declare no stored names, and the specifications' corpus is written fresh by the same build, so
a renamed member used to pass everything and first fail on Magnus's corpus.

**Open:** the Compze wish, an overload of `ISerializationSamples.In` that names the assemblies without a type map, on
topic 6508a0f9475944a1aa4ff3b9b5e7779b (from f3036d785ce38427232745c11e2b23cd), passed to compze-owner-rep. The
workaround, `UseStableNameStrategyForAssemblyContaining<VocabNote>()`, is marked `todo:compze:` in the specification:
resolve it when the overload ships.
