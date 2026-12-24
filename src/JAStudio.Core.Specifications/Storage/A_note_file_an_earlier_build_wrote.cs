using Compze.Serialization.Testing;
using Compze.Teventive.MemoryImageStateStore.Testing;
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
   [XF] public void reads_back_with_nothing_lost() =>
      ISerializationSamples.FromFolder("SerializationSamples", [typeof(VocabNote).Assembly], stores => stores.MemoryImageStateStore())
                           .Snapshot<VocabNote, VocabDto>(CorpusNoteFiles.VocabFolder, NoteSnapshotsWithEveryMemberHoldingAValue.Vocab)
                           .Snapshot<KanjiNote, KanjiDto>(CorpusNoteFiles.KanjiFolder, NoteSnapshotsWithEveryMemberHoldingAValue.Kanji)
                           .Snapshot<SentenceNote, SentenceDto>(CorpusNoteFiles.SentencesFolder, NoteSnapshotsWithEveryMemberHoldingAValue.Sentence)
                           .AssertEachReadsBack();
}
