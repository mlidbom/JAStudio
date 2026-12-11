using System;
using JAStudio.SourceCheckouts;

namespace JAStudio.Core.Specifications.Anki.BulkLoaderTests;

/// <summary>The test collection: an Anki collection's file that the add-on's tests and the specifications read.</summary>
static class AnkiTestDb
{
   internal static readonly string Path =
      Environment.GetEnvironmentVariable("ANKI_TEST_DB_PATH")
   ?? System.IO.Path.Combine(SourceCheckout.OfThisBuild.TheAnkiAddOnsTests.FullName, "collection.anki2");
}
