using System.Collections.Immutable;
using MemoryPack;

namespace JAStudio.Core.Storage.Dto;

/// <summary>A <see cref="Note.Vocabulary.VocabNote"/> as the corpus stores it.</summary>
[MemoryPackable]
public partial class VocabDto : CorpusNoteDto
{
   public VocabQuestionDto Question { get; init; } = new();
   public string CorpusAnswer { get; init; } = string.Empty;
   public string Explanation { get; init; } = string.Empty;
   public string ExplanationLong { get; init; } = string.Empty;
   public string Mnemonic { get; init; } = string.Empty;
   public VocabCompoundPartsDto CompoundParts { get; init; } = new();
   public ImmutableArray<string> Readings { get; init; } = [];
   public ImmutableArray<string> PartsOfSpeech { get; init; } = [];
   /// <summary>The names of the vocab's <see cref="Note.Vocabulary.VocabNoteRegister"/> flags that are set.</summary>
   public ImmutableArray<string> Register { get; init; } = [];
   /// <summary>The vocab's <see cref="Note.Vocabulary.VocabNoteUsuallyWrittenInKana.Decision"/>: true for yes, false for no, and null while it's undecided.</summary>
   public bool? UsuallyWrittenInKana { get; init; }
   /// <summary>The corpus's own audio of the vocab, added since its source gave it its own: see <see cref="Note.Vocabulary.VocabNote.Audio"/>.</summary>
   public ImmutableArray<AudioReferenceDto> Audio { get; init; } = [];
   public ImmutableArray<EnteredFormDto> Forms { get; init; } = [];
   public int SentenceCount { get; init; }
   public string TechnicalNotes { get; init; } = string.Empty;
   public string References { get; init; } = string.Empty;
   /// <summary>The corpus's own images of the vocab: see <see cref="Note.Vocabulary.VocabNote.Images"/>.</summary>
   public ImmutableArray<ImageReferenceDto> Images { get; init; } = [];
   public VocabMatchingDto Matching { get; init; } = new();
   public VocabRelatedDto RelatedVocab { get; init; } = new();
   public VocabSourceDataDto SourceData { get; init; } = new();
}
