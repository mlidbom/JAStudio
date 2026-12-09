using System.Collections.Immutable;
using MemoryPack;

namespace JAStudio.Core.Storage.Dto;

/// <summary>A <see cref="Note.KanjiNote"/> as the corpus stores it.</summary>
[MemoryPackable]
public partial class KanjiDto : CorpusNoteDto
{
   public string Kanji { get; init; } = string.Empty;
   public string CorpusAnswer { get; init; } = string.Empty;
   public KanjiReadingsDto Readings { get; init; } = new();
   public ImmutableArray<string> Radicals { get; init; } = [];
   public ImmutableArray<WordReferenceDto> PrimaryVocab { get; init; } = [];
   public string References { get; init; } = string.Empty;
   public string Mnemonic { get; init; } = string.Empty;
   public ImmutableArray<string> SimilarMeaning { get; init; } = [];
   public ImmutableArray<string> ConfusedWith { get; init; } = [];

   /// <summary>The kanji's images, the corpus's own: see <see cref="Note.KanjiNote.Images"/>.</summary>
   public ImmutableArray<ImageReferenceDto> Images { get; init; } = [];

   public KanjiSourceDataDto SourceData { get; init; } = new();
}
