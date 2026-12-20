---
name: taggregate-class-names-by-typeid
description: "2026-12-20: Compze's store names taggregate rows by TypeId, ClassNamed goes (Magnus's go); JAStudio stores only in files, untouched; whether FolderOf goes the same way is open with Magnus"
metadata:
  node_type: memory
  type: project
  originSessionId: baa7267d-c2a0-45c0-b4a9-ca5db11ff49f
  modified: 2026-12-20T06:16:07.392Z
---

**2026-12-20 07:15, on Magnus's go** on topic c8762a31b94d4b0b9a6071b304bb9cfd ("We have storage that ignores the
typeid mapping and just uses some hard-coded strings?"): the haigent storage-code-that-bypasses-the-typeid-mapping-goes-away
(`aigent:9f2aab32bda385cfa2217ebf4a42d750`, pow aa00582e41164c5abc0f84878978a8b5) makes Compze's memory image state
store name a table row's taggregate class by its TypeId and removes `TaggregateRowsBuilder.ClassNamed`.

- **JAStudio is untouched by that:** it stores only in files (`CorpusNoteFiles.DeclareIn`: `StoredInJsonFiles`,
  `FolderOf<VocabNote>("vocab")`, kanji, sentences), no `ClassNamed`.
- **Open, to be put to Magnus by that haigent:** whether `TaggregateFilesBuilder.FolderOf` also goes to TypeIds, so the
  corpus would hold `<typeid>/ab/<id>.json`. I told it the cost (07:20): about 80,000 files moved in one corpus
  commit with Magnus's JAStudio closed and his edits committed first; history across the move needs a raised
  diff.renameLimit; the constants, the samples, ParsingCases/CorpusFolder.cs and a few dev_scripts follow; the real
  cost is that corpus paths stop saying which kind of note changed. My view: keep folder names, a domain word Magnus
  chose; if the store must know the class, a map from folder to TypeId in the store's root.
- **Magnus, 07:24:** make the folder string optional, the mapped TypeId when none is given. JAStudio keeps passing
  its three names, so nothing moves; I said so on the topic (07:27).
- **Shipped in Compze 0.79.0-alpha (2026-12-20):** rows by TypeId, `FolderOf<T>()` optional name; JAStudio took it
  with its names unchanged (70023789f). Settled for JAStudio.
- **If Magnus ever wants TypeId folders,** the corpus move is mine, from the main checkout, by the corpus commit rules.

Related: [[compze-systemce-0-24-upgrade]], [[heads-of-the-compze-fprojs]].
