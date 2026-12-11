using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Compze.Threading.Tasks;
using JAStudio.Mcp.Discovery;
using JAStudio.SourceCheckouts;
using ModelContextProtocol;

namespace JAStudio.Mcp.Gateway.Headless;

/// <summary>A run of the headless JAStudio while it runs: what it was started with, its process, and how it announced itself among the running JAStudios.</summary>
sealed class RunOfTheHeadlessJAStudio : IAsyncDisposable
{
   RunOfTheHeadlessJAStudio(HeadlessJAStudioSetup setup, HeadlessJAStudioProcess process, RunningJAStudio jastudio)
   {
      Setup = setup;
      Process = process;
      JAStudio = jastudio;
   }

   public HeadlessJAStudioSetup Setup { get; }
   public HeadlessJAStudioProcess Process { get; }

   /// <summary>The headless JAStudio as it announced itself among the <see cref="RunningJAStudios"/>, once its MCP server listened.</summary>
   public RunningJAStudio JAStudio { get; }

   /// <summary>
   /// Starts the headless JAStudio from <paramref name="runtimeFolder"/>, the copy of its build output, and waits until its MCP server listens, which it<br/>
   /// announces among <paramref name="runningJAStudios"/> first.
   /// </summary>
   /// <remarks>
   /// The headless JAStudio is built from the checkout as it is now, and the gateway as it was when its MCP server was connected: one that announces<br/>
   /// itself where this gateway doesn't read, as across a Compze upgrade that changed the format of the announcements' file, is stopped.
   /// </remarks>
   public static async Task<RunOfTheHeadlessJAStudio> StartAsync(DirectoryInfo runtimeFolder, HeadlessJAStudioSetup setup, RunningJAStudios runningJAStudios, CancellationToken cancellationToken)
   {
#pragma warning disable CA2000 //review: The run made with it owns it, and stops it as the run is disposed. Should the run fail to start, the catch stops it.
      var process = await HeadlessJAStudioProcess.StartAsync(runtimeFolder, setup, cancellationToken).caf();
#pragma warning restore CA2000
      try
      {
         var announced = runningJAStudios.All.SingleOrDefault(it => it.ProcessId == process.Id) ?? throw new McpException("""
            The headless JAStudio started, but didn't announce itself among the running JAStudios this gateway reads, so it was stopped.
            This gateway was built from older code of the checkout than the headless JAStudio, before a change to where JAStudios announce
            themselves, such as a Compze upgrade that changed the format of the announcements' file. Reconnect the jastudio MCP server
            (/mcp), which builds the gateway again.
            """);
         return new RunOfTheHeadlessJAStudio(setup, process, announced);
      }
      catch
      {
         await process.DisposeAsync().caf();
         throw;
      }
   }

   /// <summary>What <see cref="HeadlessJAStudioTools.StartHeadlessJAStudio"/> answers once the run has started: what it runs, and on what.</summary>
   public string ReportOfItsStart(SourceCheckout builtFrom, TimeSpan startedIn) =>
      $"""
       The headless JAStudio runs, built from {builtFrom.Folder.FullName}, started in {startedIn.TotalSeconds:F1} seconds.
       Corpus checkout: {Setup.CorpusFolder.FullName}
       Anki collection: {Setup.AnkiCollectionFile?.FullName ?? "none: Anki has no profile on this computer, so no note has a study-note"}
       Log: {Process.Log.File.FullName}
       """;

   /// <summary>Ends the run: stops the headless JAStudio if it's still running.</summary>
   public async ValueTask DisposeAsync() => await Process.DisposeAsync().caf();
}
