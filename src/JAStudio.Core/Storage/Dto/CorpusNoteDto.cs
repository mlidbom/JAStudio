using System;
using System.Collections.Immutable;
using MemoryPack;

namespace JAStudio.Core.Storage.Dto;

/// <summary>
/// A corpus note as the corpus stores it, as a JSON file of its own (<see cref="CorpusNoteFiles"/>): the note's snapshot. The note types' DTOs<br/>
/// derive from it.
/// </summary>
/// <remarks>
/// The members of the DTOs in this folder are the corpus's format: renaming one, removing one or changing its type changes what every note<br/>
/// file must hold, so it's made only on purpose, with a migration of the corpus. The serialization samples of the notes,<br/>
/// <c>JAStudio.Core.Specifications.Storage.A_note_file_an_earlier_build_wrote</c>, fail for such a change made by accident: see the skill<br/>
/// <c>changing-what-the-corpus-stores</c>.<br/>
/// <br/>
/// MemoryPack serializes it for the memory image state store's load cache, a MemoryPack file of each class's snapshots that a load starts from<br/>
/// (<see cref="CorpusNoteFiles"/>).
/// </remarks>
[MemoryPackable(GenerateType.NoGenerate)]
[MemoryPackUnion(0, typeof(VocabDto))]
[MemoryPackUnion(1, typeof(KanjiDto))]
[MemoryPackUnion(2, typeof(SentenceDto))]
public abstract partial class CorpusNoteDto
{
   public Guid Id { get; init; }
   public ImmutableArray<string> Tags { get; init; } = [];
}
