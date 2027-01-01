using System;
using Compze.SystemBX;
using Compze.Teventive;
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
/// so the files' format has one definition. A note read here is a new one, which the collection doesn't hold, at the version the text holds.
/// </remarks>
public class NoteSerializer(ITaggregateJsonFiles noteFiles)
{
   /// <summary>The text of <paramref name="note"/>'s file, as the store would write it for the note as it is now, its <see cref="ITaggregate.Version"/> included.</summary>
   public string Serialize(JPNote note) => noteFiles.GetFileText(note);

   //todo:compze: ITaggregateJsonFiles has no way to get a taggregate's text without its version, which whoever compares two states of a taggregate
   //   needs, since the version differs also after a change that was undone. Once it has one, use it here instead of removing the version's line.
   /// <summary>
   /// The text that <see cref="Serialize"/> returns, without the line of the note's <see cref="ITaggregate.Version"/>: the same for a note that was<br/>
   /// changed and changed back as for the note before, whose version is lower. It is also the text of a file from before the store wrote versions.
   /// </summary>
   public string SerializeWithoutVersion(JPNote note) =>
      Serialize(note).Split('\n', count: 3) is [var openingBrace, var version, var snapshot] && version.TrimStart().StartsWithOrdinal("\"$version\":")
         ? $"{openingBrace}\n{snapshot}"
         : throw new InvalidOperationException($"The second line of the text of the note {note.Id}'s file isn't its version.");

   public KanjiNote DeserializeKanji(string json) => Deserialize<KanjiNote>(json);
   public VocabNote DeserializeVocab(string json) => Deserialize<VocabNote>(json);
   public SentenceNote DeserializeSentence(string json) => Deserialize<SentenceNote>(json);

   /// <summary>
   /// The <typeparamref name="TNote"/> <paramref name="json"/> holds, the text of a note's file, read as the store reads the file: a property the note's<br/>
   /// snapshot doesn't have fails it.
   /// </summary>
   TNote Deserialize<TNote>(string json) where TNote : JPNote => (TNote)noteFiles.DeserializeTaggregate(typeof(TNote), json);
}
