using System.Collections.Generic;
using System.Linq;
using Compze.Abstractions;
using JAStudio.Anki.AnkisFunctions;
using JAStudio.Core.Studying;

namespace JAStudio.Anki;

/// <summary>The changes JAStudio makes to Anki's tags (<see cref="ISRSTagOperations"/>), made in the collection Anki has open, each as an Anki operation.</summary>
public class AnkiTagOperations : ISRSTagOperations
{
   readonly StudyNoteIds _ankiNoteIds;
   readonly IAnkisTags _ankisTags;

   /// <param name="ankiNoteIds">Finds each note's study-note, its Anki note.</param>
   /// <param name="ankisTags">Anki's tags, which the changes are made in.</param>
   public AnkiTagOperations(StudyNoteIds ankiNoteIds, IAnkisTags ankisTags)
   {
      _ankiNoteIds = ankiNoteIds;
      _ankisTags = ankisTags;
   }

   public void AddTheTagToTheStudyNotesOf(IReadOnlyCollection<EntityId> notes, string tagInTheSRS) => _ankisTags.AddToNotes(StudyNotesOf(notes), tagInTheSRS);

   public void RemoveTheTagFromTheStudyNotesOf(IReadOnlyCollection<EntityId> notes, string tagInTheSRS) => _ankisTags.RemoveFromNotes(StudyNotesOf(notes), tagInTheSRS);

   public void RenameTheBranchOnEveryNoteInTheSRS(string pathInTheSRS, string renamedPathInTheSRS) => _ankisTags.Rename(pathInTheSRS, renamedPathInTheSRS);

   public void DeleteTheBranchFromEveryNoteInTheSRS(string pathInTheSRS) => _ankisTags.Delete(pathInTheSRS);

   public int NumberOfNotesInTheSRSWithATagIn(string pathInTheSRS) => _ankisTags.NumberOfNotesWithATagIn(pathInTheSRS);

   List<long> StudyNotesOf(IEnumerable<EntityId> notes) => [..notes.Select(_ankiNoteIds.RequiredStudyNoteIdOf)];
}
