using System;
using Compze.DependencyInjection.Abstractions;
using JAStudio.Core;

namespace JAStudio.HeadlessHost;

/// <summary>
/// The headless JAStudio, built for a <see cref="HeadlessJAStudioSetup"/>, started, and with its collection loaded, whether it goes on to serve<br/>
/// JAStudio's MCP server or to run a batch command. <see cref="Dispose"/> stops it.
/// </summary>
sealed class LoadedHeadlessJAStudio : IDisposable
{
   readonly CoreAppHost _coreAppHost;

   LoadedHeadlessJAStudio(CoreAppHost coreAppHost, HeadlessJAStudioUIThreadDispatcher uiThreadDispatcher)
   {
      _coreAppHost = coreAppHost;
      UIThreadDispatcher = uiThreadDispatcher;
   }

   public static LoadedHeadlessJAStudio From(HeadlessJAStudioSetup setup)
   {
      HeadlessUserFiles.ReplaceWithACopyOfTheUserFilesOf(setup.SourceCheckout);
      var uiThreadDispatcher = new HeadlessJAStudioUIThreadDispatcher();
      var coreAppHost = AppBootstrapper.StartProduction(new HeadlessEnvironmentDependenciesRegistrar(setup, uiThreadDispatcher));
      coreAppHost.CoreApp.Collection.ReloadFromBackend();
      return new LoadedHeadlessJAStudio(coreAppHost, uiThreadDispatcher);
   }

   /// <summary>JAStudio's services, to resolve what's needed from.</summary>
   public IRootResolver Root => _coreAppHost.Root;

   /// <summary>The loaded JAStudio's UI thread dispatcher, which is told the headless UI's thread once that runs.</summary>
   public HeadlessJAStudioUIThreadDispatcher UIThreadDispatcher { get; }

   /// <summary>Stops JAStudio (<see cref="CoreAppHost.Dispose"/>).</summary>
   public void Dispose() => _coreAppHost.Dispose();
}
