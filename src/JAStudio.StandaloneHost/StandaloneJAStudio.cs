using System;
using System.Threading.Tasks;
using Avalonia.Threading;
using JAStudio.Anki.ThePrimaryJAStudio;
using JAStudio.Core;
using JAStudio.Mcp.Discovery;
using JAStudio.Mcp.Live;
using JAStudio.SourceCheckouts;
using JAStudio.UI;
using JAStudio.UI.Utils;
using JAStudio.UI.Views.Workspace;
using JAStudio.Web;

namespace JAStudio.StandaloneHost;

/// <summary>
/// The standalone JAStudio, started on a source checkout: its services, the card server that serves its workspace's pages, and its MCP server, which<br/>
/// starts once the collection has loaded. Its workspace window it shows once Avalonia is set up (<see cref="ShowTheWorkspace"/>), and once that has<br/>
/// closed, it's stopped (<see cref="Stop"/>).
/// </summary>
sealed class StandaloneJAStudio
{
   readonly CoreAppHost _coreAppHost;
   readonly CardServer _cardServer;
   readonly LiveJAStudioMcpServer _mcpServer;
   readonly BeingThePrimaryJAStudio? _beingThePrimaryJAStudio;
   readonly AvaloniaUnhandledExceptionHandler _unhandledExceptionHandler;
   IDisposable? _showingWhatFailsOnTheUIThread;

   StandaloneJAStudio(CoreAppHost coreAppHost, AvaloniaUnhandledExceptionHandler unhandledExceptionHandler, CardServer cardServer, BeingThePrimaryJAStudio? beingThePrimaryJAStudio, LiveJAStudioMcpServer mcpServer)
   {
      _coreAppHost = coreAppHost;
      _unhandledExceptionHandler = unhandledExceptionHandler;
      _cardServer = cardServer;
      _beingThePrimaryJAStudio = beingThePrimaryJAStudio;
      _mcpServer = mcpServer;
   }

   /// <summary>
   /// Starts JAStudio's services on <paramref name="sourceCheckout"/>, and its card server, on a port the system picks. It becomes Anki's primary<br/>
   /// JAStudio, which the Anki add-on sends what goes from Anki to JAStudio, unless another JAStudio that runs is<br/>
   /// (<see cref="PrimaryJAStudioAccessFile"/>). Its MCP server starts with it, before the collection has loaded<br/>
   /// (<see cref="LiveJAStudioMcpServer"/>), and is announced among the
   /// <see cref="RunningJAStudios"/>.
   /// </summary>
   public static StandaloneJAStudio StartOn(SourceCheckout sourceCheckout)
   {
      var unhandledExceptionHandler = new AvaloniaUnhandledExceptionHandler();
      var coreAppHost = AppBootstrapper.StartProduction(new EnvironmentDependenciesRegistrar(sourceCheckout, unhandledExceptionHandler));
      var cardServer = new CardServer(coreAppHost.Root, new NoteLinkOpener(coreAppHost.CoreApp.Services), new WorkspaceWindowToggles());
      cardServer.StartOnAPortTheSystemPicks();
      var beingThePrimaryJAStudio = PrimaryJAStudioAccessFile.OfThisUser.TakeUnlessAnotherJAStudioIsIt(cardServer.Port);
      Console.WriteLine(beingThePrimaryJAStudio != null ? "[StandaloneJAStudio] Anki's primary JAStudio: the Anki add-on sends what goes from Anki to JAStudio here."
                                                        : "[StandaloneJAStudio] Not Anki's primary JAStudio: another JAStudio that runs is.");
      var mcpServer = LiveJAStudioMcpServer.Start(coreAppHost.Root, JAStudioHost.Standalone);
      return new StandaloneJAStudio(coreAppHost, unhandledExceptionHandler, cardServer, beingThePrimaryJAStudio, mcpServer);
   }

   /// <summary>
   /// Creates the workspace window, JAStudio's main window, shows it, and loads the collection in the background. Called on the UI thread, once<br/>
   /// Avalonia is set up. From then on, what fails in the UI thread's work, such as a click's handler, is shown to the person, and JAStudio keeps<br/>
   /// running (<see cref="AvaloniaUnhandledExceptionHandler.ShowWhatFailsOnTheUIThread"/>).
   /// </summary>
   public void ShowTheWorkspace()
   {
      var coreApp = _coreAppHost.CoreApp;
      _showingWhatFailsOnTheUIThread = _unhandledExceptionHandler.ShowWhatFailsOnTheUIThread(Dispatcher.UIThread);
      UIApp.InitializeWorkspaceWindow(coreApp.Services);
      WorkspaceWindow.Shown();
      coreApp.Services.BackgroundTaskManager.Run(() => coreApp.Collection.ReloadFromBackend());
   }

   /// <summary>
   /// Stops JAStudio, once its workspace has closed: its MCP server, its being Anki's primary JAStudio, its card server, its services<br/>
   /// (<see cref="CoreAppHost.Dispose"/>), and its showing of what fails on the UI thread.<br/>
   /// On a thread of its own: this is called on the UI thread, which no longer runs its dispatcher, so the stops' continuations, posted to it, would<br/>
   /// never run.
   /// </summary>
   public void Stop() => Task.Run(StopOnThisThread).GetAwaiter().GetResult();

   void StopOnThisThread()
   {
      _mcpServer.Stop();
      _beingThePrimaryJAStudio?.Dispose();
      _cardServer.StopAsync().GetAwaiter().GetResult();
      _coreAppHost.Dispose();
      _showingWhatFailsOnTheUIThread?.Dispose();
   }
}
