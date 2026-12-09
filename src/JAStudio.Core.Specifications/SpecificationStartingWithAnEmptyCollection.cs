using JAStudio.Core.Specifications.Fixtures;
using JAStudio.Core.TestUtils;

namespace JAStudio.Core.Specifications;

#pragma warning disable CA1711 // "Collection" is the domain's word here: JAStudio's collection of notes, as Anki has its own, not a .NET collection (Magnus, 2026-12-09).
public abstract class SpecificationStartingWithAnEmptyCollection(NotesKept notesKept = NotesKept.InMemory) : SpecificationUsingACollection(DataNeeded.None, notesKept);
#pragma warning restore CA1711
