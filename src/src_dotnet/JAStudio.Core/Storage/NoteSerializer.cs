using Compze.Teventive.MemoryImageStateStore;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Note.Vocabulary;

namespace JAStudio.Core.Storage;

/// <summary>
/// Writes a note as the corpus stores it, its file's text, and reads a note from such a text: for what reads or writes a note's file outside the<br/>
/// memory image state store that keeps the notes, such as the MCP tools that show a note as stored or read a note file of another version of the<br/>
/// corpus, and the specifications.
/// </summary>
/// <remarks>
/// The store does both, through its <see cref="ITaggregateJsonFiles"/>, with the serializer it writes the note files with (<see cref="CorpusNoteFiles"/>),<br/>
/// so the files' format has one definition. A note read here is a new one, which the collection doesn't hold.
/// </remarks>
public class NoteSerializer(ITaggregateJsonFiles noteFiles)
{
   /// <summary>The text of <paramref name="note"/>'s file, as the store would write it for the note as it is now.</summary>
   public string Serialize(JPNote note) => noteFiles.FileTextOf(note);

   public KanjiNote DeserializeKanji(string json) => Deserialize<KanjiNote>(json);
   public VocabNote DeserializeVocab(string json) => Deserialize<VocabNote>(json);
   public SentenceNote DeserializeSentence(string json) => Deserialize<SentenceNote>(json);

   /// <summary>
   /// The <typeparamref name="TNote"/> <paramref name="json"/> holds, the text of a note's file, read as the store reads the file: a property the note's<br/>
   /// snapshot doesn't have fails it.
   /// </summary>
   TNote Deserialize<TNote>(string json) where TNote : JPNote => (TNote)noteFiles.TaggregateFromFileText(typeof(TNote), json);
}
