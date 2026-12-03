using System;
using System.IO;
using JAStudio.Anki.CollectionDatabase;
using JAStudio.SourceCheckouts;

namespace JAStudio.Core.Specifications.Anki.BulkLoaderTests;

static class AnkiTestDb
{
   internal static readonly string Path =
      Environment.GetEnvironmentVariable("ANKI_TEST_DB_PATH")
   ?? System.IO.Path.Combine(SourceCheckout.OfThisBuild.TheAnkiAddOnsTests.FullName, "collection.anki2");

   /// <summary>The test collection's database, read from its file.</summary>
   internal static AnkiCollectionFile Database => new(new FileInfo(Path));
}
