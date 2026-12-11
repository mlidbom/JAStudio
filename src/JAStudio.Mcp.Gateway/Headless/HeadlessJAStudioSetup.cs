using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Compze.Threading.Tasks;
using JAStudio.SourceCheckouts;

namespace JAStudio.Mcp.Gateway.Headless;

/// <summary>What a run of the headless JAStudio works with: the source checkout, a corpus checkout, and an Anki profile's collection, if there is one.</summary>
/// <param name="SourceCheckoutFolder">The folder of the source checkout the headless JAStudio is built from, with the user files it copies.</param>
/// <param name="CorpusFolder">The corpus checkout the notes are loaded from and saved to.</param>
/// <param name="AnkiCollectionFile">
/// The Anki profile's <c>collection.anki2</c>, which the notes' studying statuses are read from, or null when there's none, as on a computer with no<br/>
/// Anki profile: no note then has a study-note.
/// </param>
record HeadlessJAStudioSetup(DirectoryInfo SourceCheckoutFolder, DirectoryInfo CorpusFolder, FileInfo? AnkiCollectionFile)
{
   /// <summary>
   /// The setup Claude chose when starting the headless JAStudio from <paramref name="sourceCheckout"/>: on the corpus checkout <paramref name="corpusFolder"/>,<br/>
   /// or with none named on the <see cref="DefaultHeadlessCorpusFolder"/>, and with the collection of the Anki profile<br/>
   /// <paramref name="ankiProfile"/>, or with none named of the profile used last, if Anki has one.
   /// </summary>
   public static async Task<HeadlessJAStudioSetup> ChosenAsync(SourceCheckout sourceCheckout, string? corpusFolder, string? ankiProfile, CancellationToken cancellationToken) =>
      new(sourceCheckout.Folder,
          corpusFolder == null ? await DefaultHeadlessCorpusFolder.OfAsync(sourceCheckout, cancellationToken).caf() : new DirectoryInfo(corpusFolder),
          AnkiProfiles.CollectionFileOrNoneOf(ankiProfile));

   /// <summary>
   /// The command line arguments the headless JAStudio takes this setup as: see <c>JAStudio.HeadlessHost.HeadlessHostArguments</c>. Its MCP server<br/>
   /// listens on a port the system picks, and it exits with the gateway.
   /// </summary>
   public IReadOnlyList<string> HeadlessHostArguments() =>
   [
      "--source-checkout", SourceCheckoutFolder.FullName,
      "--corpus-folder", CorpusFolder.FullName,
      ..AnkiCollectionFile is null ? (string[])[] : ["--anki-collection-file", AnkiCollectionFile.FullName],
      "--mcp-server-port", "0",
      "--exit-with-process", Environment.ProcessId.ToString(CultureInfo.InvariantCulture)
   ];
}
