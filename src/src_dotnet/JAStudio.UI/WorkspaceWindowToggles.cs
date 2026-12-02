using Avalonia.Threading;
using JAStudio.Core.UI.Web;
using JAStudio.UI.Views.Workspace;

namespace JAStudio.UI;

/// <summary>
/// The workspace window's two toggles, as Anki's keys and the JA Studio menu in Anki's menu bar work them (<see cref="IWorkspaceToggles"/>): the<br/>
/// workspace, which everything else in JAStudio is reached from, and its search.
/// </summary>
/// <remarks>review-naming:anki-http: WorkspaceWindowToggles is Claude's (2026-12-02): it was AnkiDialogs while Python called it through pythonnet.</remarks>
public class WorkspaceWindowToggles : IWorkspaceToggles
{
   /// <summary>Ctrl+S in Anki, as in the workspace: opens the workspace on its search, or closes the search.</summary>
   public void ToggleNoteSearch() => WorkspaceWindow.ToggleNoteSearch();

   /// <summary>Ctrl+Shift+O in Anki: brings the workspace to the front, or puts it away (<see cref="WorkspaceWindow.ToggleVisibility"/>).</summary>
   public void ToggleWorkspaceWindow() => Dispatcher.UIThread.Invoke(WorkspaceWindow.ToggleVisibility);
}
