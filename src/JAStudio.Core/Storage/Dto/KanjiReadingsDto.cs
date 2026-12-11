using System.Collections.Immutable;
using JAStudio.Core.Note.KanjiReadings;
using MemoryPack;

namespace JAStudio.Core.Storage.Dto;

/// <summary>A kanji's <see cref="KanjiNoteReadings"/> as the corpus stores them, in its <see cref="KanjiDto.Readings"/>.</summary>
[MemoryPackable]
public partial class KanjiReadingsDto
{
   public ImmutableArray<KanjiReadingDto> On { get; init; } = [];
   public ImmutableArray<KanjiReadingDto> Kun { get; init; } = [];
   public ImmutableArray<KanjiReadingDto> Nanori { get; init; } = [];
}
