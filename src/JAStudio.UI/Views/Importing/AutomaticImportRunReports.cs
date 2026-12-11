using System;
using Avalonia.Threading;
using Compze.SystemCE.ReactiveCE;
using JAStudio.Core;
using JAStudio.Core.Importing;
using JAStudio.UI.Views.Workspace;

namespace JAStudio.UI.Views.Importing;

/// <summary>
/// Shows what the <see cref="AutomaticImportRuns"/> did. A run its problems stopped opens its profile's import run window, which checks again and shows<br/>
/// the report, as Check does. A run that imported says so in a passing message over the workspace (<see cref="WorkspaceWindow.ShowAPassingMessage"/>).
/// </summary>
/// <remarks>
/// wip: nothing calls <see cref="StartShowing"/> since JAStudio stopped running inside Anki (2026-12-02), and nothing is to: the reservoir is to replace<br/>
/// the importing, this with it (Magnus, 2026-12-11, on the topic "The standalone JAStudio shows the import runs' reports").
/// </remarks>
public static class AutomaticImportRunReports
{
   /// <summary>Starts showing what the automatic import runs do, for as long as JAStudio runs. Called once, as JAStudio starts.</summary>
   public static void StartShowing(TemporaryServiceLocator services)
   {
      var automaticImportRuns = services.Resolve<AutomaticImportRuns>();
      automaticImportRuns.StoppedByProblems.Subscribe(profile => Dispatcher.UIThread.Post(() => ImportRunWindow.CheckInItsWindow(profile, services)));
      automaticImportRuns.Executed.Subscribe(run => WorkspaceWindow.ShowAPassingMessage(
                                                $"The import profile {run.Profile.Name} imported {run.ImportedSentences.Count} sentences into JA Studio.", shownFor: TimeSpan.FromSeconds(5)));
   }
}
