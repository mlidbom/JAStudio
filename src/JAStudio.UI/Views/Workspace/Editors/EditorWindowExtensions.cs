using Avalonia.Controls;
using Avalonia.Threading;
using JAStudio.Core;
using JAStudio.UI.ViewModels.Workspace.Editors;
using JAStudio.UI.ViewModels;
using JAStudio.Core.Note.Collection;

namespace JAStudio.UI.Views.Workspace.Editors;

/// <summary>What every editor window does to stay true to what it edits (<see cref="IEditorWindowViewModel"/>), which may change elsewhere while it's open.</summary>
static class EditorWindowExtensions
{
   extension(Window window)
   {
      /// <summary>
      /// Shows what <paramref name="viewModel"/>, the window's, edits as it is now whenever the window is activated, since something else may have changed<br/>
      /// it meanwhile, and closes the window then if it's gone.
      /// </summary>
      /// <remarks>
      /// The window also closes when the collection is loaded anew, as after a sync: what it edits is then loaded anew too, such as the shared-conditions,<br/>
      /// and the window would hold what was loaded before.
      /// </remarks>
      internal void KeepShowingWhatItEditsAsItIsNow(IEditorWindowViewModel viewModel, TemporaryServiceCollection services)
      {
         window.Activated += (_, _) => ShowItAsItIsNowOrCloseIfItIsGone();

#pragma warning disable CA2000 //review: The window's Closed handler disposes it.
         var closingOnTheNextReload = new TeventsObservedOnTheUIThread(services, observe => observe.ForTevent<ICollectionReloaded>(_ => window.Close()));
#pragma warning restore CA2000
         window.Closed += (_, _) => closingOnTheNextReload.Dispose();
         return;

         void ShowItAsItIsNowOrCloseIfItIsGone()
         {
            if(viewModel.IsGone)
               Dispatcher.UIThread.Post(window.Close);
            else
               viewModel.ShowItAsItIsNow();
         }
      }
   }
}
