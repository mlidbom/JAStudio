using Compze.Serialization.SystemTextJson.Testing;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Core.Storage;
using JAStudio.Core.Storage.Dto;
// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.Storage;

/// <summary>
/// The serialization samples of the notes: a file in <c>SerializationSamples</c> of each shape of snapshot the corpus stores, as an earlier<br/>
/// build wrote it, which every later build must read back with nothing lost. A change to a DTO in <see cref="JAStudio.Core.Storage.Dto"/> that<br/>
/// would keep JAStudio from reading the corpus's note files, such as a stored member renamed, fails here rather than on Magnus's corpus.
/// </summary>
/// <remarks>
/// A change to the corpus's format made on purpose migrates the corpus, and deletes the samples that no longer read back: this specification<br/>
/// then writes them again, and fails once, listing them, so that they are committed with the change. See the skill<br/>
/// <c>changing-what-the-corpus-stores</c>.
/// </remarks>
public class A_note_file_an_earlier_build_wrote
{
   //todo:compze: JAStudio.Core is declared stable-named only so that the check finds the classes of note it keeps, and fails for one with no
   //   value listed: JAStudio declares no type map, as it stores no tevent or tessage, and Compze.TypeIdentifiers.TypeMapBuilder can name an
   //   assembly only with a strategy for its type ids, the other needing a mapper JAStudio.Core doesn't have. Once
   //   Compze.Serialization.SystemTextJson.Testing.ISerializationSamples.In can name the assemblies whose classes the stores keep apart from
   //   their type ids, name JAStudio.Core that way.
   [XF] public void reads_back_with_nothing_lost() =>
      ISerializationSamples.In("SerializationSamples", types => types.UseStableNameStrategyForAssemblyContaining<VocabNote>())
                           .Snapshot<VocabNote, VocabDto>(CorpusNoteFiles.VocabFolder, NoteSnapshotsWithEveryMemberHoldingAValue.Vocab)
                           .Snapshot<KanjiNote, KanjiDto>(CorpusNoteFiles.KanjiFolder, NoteSnapshotsWithEveryMemberHoldingAValue.Kanji)
                           .Snapshot<SentenceNote, SentenceDto>(CorpusNoteFiles.SentencesFolder, NoteSnapshotsWithEveryMemberHoldingAValue.Sentence)
                           .AssertEachReadsBack();
}
