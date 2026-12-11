using System;
using Compze.Abstractions;
using JAStudio.Core;
using JAStudio.Core.Studying;
using JAStudio.Core.TaskRunners;
using JAStudio.Core.UI.Web;

namespace JAStudio.UI.Views.Workspace;

/// <summary>
/// Opens the note behind a note link clicked on a card page: in JAStudio's <see cref="WorkspaceWindow"/>, or in Anki's previewer through Anki's<br/>
/// windows (<see cref="ISRSWindows"/>). A note with no study-note isn't opened in the previewer.
/// </summary>
/// <remarks>
/// A click on a card page reaches it as a request to the card server, which no one waits on but the page's script, which shows nothing of a failed<br/>
/// request. So what fails in it is shown to the person (<see cref="IUnhandledExceptionHandler"/>), such as that Anki isn't running.
/// </remarks>
public class NoteLinkOpener : INoteLinkOpener
{
   readonly TemporaryServiceLocator _services;
   readonly IUnhandledExceptionHandler _unhandledExceptionHandler;

   public NoteLinkOpener(TemporaryServiceLocator services)
   {
      _services = services;
      _unhandledExceptionHandler = services.Resolve<IUnhandledExceptionHandler>();
   }

   public void OpenInWorkspace(EntityId noteId) =>
      WorkspaceWindow.OpenNote(_services.CoreApp.Collection.NoteFromNoteId(noteId)
                            ?? throw new ArgumentException($"No note has the id {noteId}.", nameof(noteId)));

   public void OpenInAnkiPreviewer(EntityId noteId) => _unhandledExceptionHandler.HandleExceptionsFrom(() =>
   {
      var studyNoteId = _services.StudyNoteIds.StudyNoteIdOf(noteId);
      if(studyNoteId.HasValue)
         _services.SRSWindows.OpenThePreviewerOn(studyNoteId.Value);
   });
}
