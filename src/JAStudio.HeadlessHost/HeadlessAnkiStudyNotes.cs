using System;
using System.Collections.Generic;
using Compze.Abstractions;
using JAStudio.Anki;
using JAStudio.Anki.CollectionDatabase;
using JAStudio.Core.Note;
using JAStudio.Core.Studying.StudyNotes;

namespace JAStudio.HeadlessHost;

/// <summary>
/// The study-notes in the collection the headless JAStudio was started with, read from its file (<see cref="AnkiCollectionFile"/>), as the standalone<br/>
/// JAStudio reads them (<see cref="StudyNotesInAnkisDatabase"/>), or none when it was started with no Anki collection, as on a computer with no Anki<br/>
/// profile. Changing one is refused, since there is no Anki to change a study-note or its cards in.
/// </summary>
class HeadlessAnkiStudyNotes : ISRSStudyNotes
{
   readonly StudyNotesInAnkisDatabase? _inTheFile;

   /// <param name="inTheFile">The study-notes in the file of the collection the headless JAStudio was started with, or null when it has none.</param>
   public HeadlessAnkiStudyNotes(StudyNotesInAnkisDatabase? inTheFile) => _inTheFile = inTheFile;

   public IReadOnlyList<StudyNoteInTheSRS> ReadAll() => _inTheFile?.ReadAll() ?? [];

   public void Write(JPNote note) => throw new NotSupportedException("The headless JAStudio has no Anki to write a study-note in.");
   public void SuspendAllCardsForNote(EntityId noteId) => throw NoAnkiToChangeCardsIn();
   public void UnsuspendAllCardsForNote(EntityId noteId) => throw NoAnkiToChangeCardsIn();
   public void Delete(IReadOnlyCollection<long> studyNoteIds) => throw new NotSupportedException("The headless JAStudio has no Anki to delete a study-note in.");

   static NotSupportedException NoAnkiToChangeCardsIn() => new("The headless JAStudio has no Anki to change a note's cards in.");
}
