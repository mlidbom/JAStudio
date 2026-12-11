using System;
using Avalonia;
using Avalonia.Controls.Platform;
using Avalonia.Markup.Xaml;
using JAStudio.Core;
using JAStudio.Core.TaskRunners;
using JAStudio.Core.UI.Web;
using JAStudio.UI.ViewModels.Workspace;
using JAStudio.UI.Views.Workspace;

namespace JAStudio.UI;

public class UIApp : Application
{
   public override void Initialize() => AvaloniaXamlLoader.Load(this);

   public override void OnFrameworkInitializationCompleted()
   {
      base.OnFrameworkInitializationCompleted();
      OpenSubmenusAtOnce();
   }

   /// <summary>Opens a submenu as soon as the pointer is over its item, instead of after Avalonia's default delay.</summary>
   static void OpenSubmenusAtOnce()
   {
#pragma warning disable CS0618 // Type or member is obsolete
      DefaultMenuInteractionHandler.MenuShowDelay = TimeSpan.Zero;
#pragma warning restore CS0618 // Type or member is obsolete
   }

   /// <summary>Creates JAStudio's workspace window, whose tabs show their pages in native web views (<see cref="NoteTabView"/>).</summary>
   public static void InitializeWorkspaceWindow(TemporaryServiceLocator services) =>
      WorkspaceWindow.CreateAndRegister(services, tab => new NoteTabView(tab, services.Resolve<IUnhandledExceptionHandler>()));

   /// <summary>
   /// Creates JAStudio's workspace window for a JAStudio with no screen, the headless JAStudio: its tabs show the cards' pages as images<br/>
   /// (<see cref="NoteTabImageView"/>), which <paramref name="webPageImages"/> renders. Its workspace plays no audio, since an agent drives it<br/>
   /// (<see cref="WorkspaceAudioPlayer.PlayNothingFromNowOn"/>).
   /// </summary>
   public static void InitializeWorkspaceWindowShowingPagesAsImages(TemporaryServiceLocator services, IWebPageImages webPageImages)
   {
      WorkspaceAudioPlayer.PlayNothingFromNowOn();
      WorkspaceWindow.CreateAndRegister(services, tab => new NoteTabImageView(tab, webPageImages));
   }
}
