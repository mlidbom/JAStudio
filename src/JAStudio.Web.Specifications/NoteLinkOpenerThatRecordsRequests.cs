using System.Collections.Generic;
using Compze.Abstractions;
using JAStudio.Core.UI.Web;

namespace JAStudio.Web.Specifications;

/// <summary>
/// An <see cref="INoteLinkOpener"/> for specifications.<br/>
/// The real one opens windows in the Anki add-on; this one opens nothing and records what it was asked to open.
/// </summary>
class NoteLinkOpenerThatRecordsRequests : INoteLinkOpener
{
   public List<EntityId> NotesOpenedInWorkspace { get; } = [];
   public List<EntityId> NotesOpenedInAnkiPreviewer { get; } = [];

   public void OpenInWorkspace(EntityId noteId) => NotesOpenedInWorkspace.Add(noteId);
   public void OpenInAnkiPreviewer(EntityId noteId) => NotesOpenedInAnkiPreviewer.Add(noteId);
}
