using System.Collections.Generic;
using System.Linq;
using JAStudio.Anki.CollectionDatabase;
using JAStudio.Core.Studying.StudyNotes;

namespace JAStudio.Anki;

/// <summary>
/// Reads the study-notes, the Anki notes of JAStudio's note types, from an Anki collection's database (<see cref="AnkiCollectionDatabase"/>), each<br/>
/// with the corpus note it is, its fields, its tags and the studying statuses of its cards: the standalone JAStudio reads the collection Anki has<br/>
/// open, through Anki's own connection, and the headless JAStudio the collection file of an Anki profile. Each host gets it from the container, over<br/>
/// the database it registers (<see cref="ReadingAnkisCollectionDatabase"/>).
/// </summary>
public sealed partial class StudyNotesInAnkisDatabase
{
   readonly AnkiCollectionDatabase _database;

   /// <param name="database">The database of the collection to read the study-notes from.</param>
   public StudyNotesInAnkisDatabase(AnkiCollectionDatabase database) => _database = database;

   /// <summary>
   /// Every study-note in the database, read with a SELECT each of the note types, the study-notes and the cards, one after another: through<br/>
   /// Anki's own connection, Anki's backend runs one at a time anyway.
   /// </summary>
   public IReadOnlyList<StudyNoteInTheSRS> ReadAll()
   {
      var studyNoteTypes = NoteTypesInAnki.ReadFrom(_database).OfStudyNotesById();
      var studyNotes = _database.Read<StudyNoteRow>(StudyNoteRow.SelectEveryOf(studyNoteTypes.Keys));
      var cardsOfEachAnkiNote = _database.Read<CardRow>(CardRow.SelectEvery).ToLookup(it => it.AnkiNoteId);

      return [.. studyNotes.Select(it => it.AsAStudyNoteOf(studyNoteTypes[it.NoteTypeId], cardsOfEachAnkiNote[it.AnkiNoteId]))];
   }
}
