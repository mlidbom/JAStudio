using System;
using System.IO;
using JAStudio.SourceCheckouts;

namespace JAStudio.HeadlessHost;

/// <summary>
/// What the headless JAStudio loads: the source checkout's user files, the corpus checkout and the Anki collection, if there is one. The MCP<br/>
/// gateway has a <c>HeadlessJAStudioSetup</c> of its own, which it starts the headless JAStudio with, and which this one is read back from.
/// </summary>
/// <remarks>Every folder and file is checked to exist when it's read, so a wrong one fails the headless JAStudio before it loads anything.</remarks>
sealed class HeadlessJAStudioSetup
{
   HeadlessJAStudioSetup(CommandLineValues values)
   {
      SourceCheckout = SourceCheckout.In(values.ExistingFolder("source-checkout"));
      CorpusFolder = values.ExistingFolder("corpus-folder");
      AnkiCollectionFile = values.ExistingFileOrNone("anki-collection-file");
      AnkiProfileFolder = AnkiCollectionFile is null ? null : AnkiCollectionFile.Directory ?? throw new ArgumentException($"--anki-collection-file: {AnkiCollectionFile.FullName} is in no folder");
   }

   /// <summary>
   /// The setup given as <c>--source-checkout</c>, <c>--corpus-folder</c> and <c>--anki-collection-file</c> in <paramref name="values"/>. Without<br/>
   /// <c>--anki-collection-file</c>, as on a computer with no Anki profile, it has no Anki collection.
   /// </summary>
   public static HeadlessJAStudioSetup From(CommandLineValues values) => new(values);

   /// <summary>The checkout of JAStudio's source repository the headless JAStudio was built from, with the user files it copies (<see cref="HeadlessUserFiles"/>).</summary>
   public SourceCheckout SourceCheckout { get; }

   /// <summary>The checkout of the corpus repository to load the notes from, and save them to.</summary>
   public DirectoryInfo CorpusFolder { get; }

   /// <summary>
   /// The Anki profile's collection database, <c>collection.anki2</c>, which the notes' studying statuses are read from, or null when there is<br/>
   /// none, as on a computer with no Anki profile: no note then has a study-note. JAStudio needs no Anki to run.
   /// </summary>
   public FileInfo? AnkiCollectionFile { get; }

   /// <summary>
   /// The folder of the Anki profile whose collection the headless JAStudio reads: it holds <see cref="AnkiCollectionFile"/> and the profile's media.<br/>
   /// Null when there's no <see cref="AnkiCollectionFile"/>.
   /// </summary>
   public DirectoryInfo? AnkiProfileFolder { get; }
}
