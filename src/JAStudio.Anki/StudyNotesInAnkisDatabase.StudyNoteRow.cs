using System;
using System.Collections.Generic;
using System.Linq;
using Compze.Abstractions;
using JAStudio.Anki.CollectionDatabase;
using JAStudio.Core.Anki;
using JAStudio.Core.Studying.StudyNotes;

namespace JAStudio.Anki;

public static partial class StudyNotesInAnkisDatabase
{
   /// <summary>A study-note as it's read: the id of its Anki note and of its note type, and its fields and its tags as Anki stores them.</summary>
#pragma warning disable CA1812 // A false positive: AnkiCollectionDatabase.Read creates it, deserializing the rows the SELECT returns as JSON.
   sealed record StudyNoteRow(long AnkiNoteId, long NoteTypeId, string Fields, string Tags)
#pragma warning restore CA1812
   {
      /// <summary>Every study-note of the note types with <paramref name="noteTypeIds"/>: JAStudio's own.</summary>
      public static string SelectEveryOf(IEnumerable<long> noteTypeIds) =>
         $"select json_group_array(json_object('ankiNoteId', id, 'noteTypeId', mid, 'fields', flds, 'tags', tags)) from notes where mid in {AnkiCollectionDatabase.SqlListOf(noteTypeIds)}";

      /// <summary>The study-note, a note of <paramref name="noteType"/>, its note type, with <paramref name="itsCards"/>.</summary>
      public StudyNoteInTheSRS AsAStudyNoteOf(NoteTypeInAnki noteType, IEnumerable<CardRow> itsCards)
      {
         var fields = noteType.FieldsByNameIn(new NoteFieldsAsAnkiStoresThem(Fields));
         return new StudyNoteInTheSRS(AnkiNoteId,
                                      CorpusNoteIdIn(fields),
                                      fields,
                                      new NoteTagsAsAnkiStoresThem(Tags).Names,
                                      [.. itsCards.Select(it => it.StudyingStatusAsACardOf(noteType))]);
      }

      /// <summary>
      /// The id of the corpus note the study-note is, which its <c>jas_note_id</c> field holds, as each of JAStudio's own note types has one:<br/>
      /// null when the field holds no corpus note's id, and the study-note so is no corpus note's.
      /// </summary>
      static EntityId? CorpusNoteIdIn(IReadOnlyDictionary<string, string> fields) =>
         Guid.TryParse(fields[AnkiFieldNames.JasNoteId], out var corpusNoteId) ? new EntityId(corpusNoteId) : null;
   }
}
