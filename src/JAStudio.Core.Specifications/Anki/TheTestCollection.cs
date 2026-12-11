using System;
using System.IO;
using JAStudio.SourceCheckouts;

namespace JAStudio.Core.Specifications.Anki;

/// <summary>The test collection: an Anki collection's file that the add-on's tests and the specifications read.</summary>
static class TheTestCollection
{
   internal static readonly FileInfo File = new(Environment.GetEnvironmentVariable("ANKI_TEST_DB_PATH")
                                             ?? Path.Combine(SourceCheckout.OfThisBuild.TheAnkiAddOnsTests.FullName, "collection.anki2"));
}
