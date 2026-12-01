using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Core.Storage.Converters;
using JAStudio.Core.Storage.Dto;
using JAStudio.Core.SysUtils.Json;

namespace JAStudio.Core.Storage;

/// <summary>
/// Writes a note as the corpus stores it, its file's text, and reads a note from such a text: for what reads or writes a note's file outside the<br/>
/// memory image state store that keeps the notes, such as the MCP tools that show a note as stored or read a note file of another version of the<br/>
/// corpus, and the specifications.
/// </summary>
public class NoteSerializer
{
   /// <summary>
   /// How Compze's serializer, with which the store writes the note files (<see cref="CorpusNoteFiles"/>), writes and reads them: indented, the names of<br/>
   /// properties as the DTOs have them, PascalCase, and a file with a property the DTO doesn't have refused.
   /// </summary>
   /// <remarks>
   /// todo:compze: a second definition of the note files' format, beside the store's. Compze has no public way to write or read a snapshot as the<br/>
   /// store does: its snapshot serializer is internal. compze-owner-rep put the API to Magnus (2026-12-01): the store's JSON-files API offering a<br/>
   /// snapshot's text, and a snapshot from its text. Once it's released, write and read through it, and delete these options.
   /// </remarks>
   static readonly JsonSerializerOptions JsonOptions = new()
                                                       {
                                                          WriteIndented = true,
                                                          UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
                                                          Encoder = FullUnicodeJsonEncoder.Instance,
                                                       };

   readonly NoteServices _noteServices;

   public NoteSerializer(NoteServices noteServices) => _noteServices = noteServices;

   internal NoteServices NoteServices => _noteServices;

   public string Serialize(KanjiNote note) => JsonSerializer.Serialize(KanjiNoteConverter.ToDto(note), JsonOptions);
   public string Serialize(VocabNote note) => JsonSerializer.Serialize(VocabNoteConverter.ToDto(note), JsonOptions);
   public string Serialize(SentenceNote note) => JsonSerializer.Serialize(SentenceNoteConverter.ToDto(note), JsonOptions);

   /// <summary>Serializes <paramref name="note"/> as the corpus stores a note of its type, whichever of the three it is.</summary>
   public string Serialize(JPNote note) => note switch
   {
      KanjiNote kanji => Serialize(kanji),
      VocabNote vocab => Serialize(vocab),
      SentenceNote sentence => Serialize(sentence),
      _ => throw new ArgumentOutOfRangeException(nameof(note), note.GetType(), "A kind of note the corpus doesn't store.")
   };

   public KanjiNote DeserializeKanji(string json)
   {
      var data = JsonSerializer.Deserialize<KanjiDto>(json, JsonOptions)
              ?? throw new JsonException("Failed to deserialize KanjiDto");
      return new KanjiNote(_noteServices, data);
   }

   public VocabNote DeserializeVocab(string json)
   {
      var data = JsonSerializer.Deserialize<VocabDto>(json, JsonOptions)
              ?? throw new JsonException("Failed to deserialize VocabDto");
      return new VocabNote(_noteServices, data);
   }

   public SentenceNote DeserializeSentence(string json)
   {
      var data = JsonSerializer.Deserialize<SentenceDto>(json, JsonOptions)
              ?? throw new JsonException("Failed to deserialize SentenceDto");
      return new SentenceNote(_noteServices, data);
   }
}
