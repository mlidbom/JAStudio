using Compze.Abstractions;

namespace JAStudio.Core.Studying.StudyNotes;

public sealed class StudyNoteChanged(EntityId noteId) : IStudyNoteChanged
{
   public EntityId NoteId { get; } = noteId;
}
