using JAStudio.Core.Specifications.Fixtures;
using JAStudio.Core.TaskRunners;
using JAStudio.Core.TestUtils;

namespace JAStudio.Core.Specifications;

#pragma warning disable CA1711 // "Collection" is the domain's word here: JAStudio's collection of notes, as Anki has its own, not a .NET collection (Magnus, 2026-12-09).
/// <summary>A specification of a JAStudio of its own, with no notes (<see cref="SpecificationUsingACollection"/>).</summary>
public abstract class SpecificationStartingWithAnEmptyCollection(NotesKept notesKept = NotesKept.InMemory, IUIThreadDispatcher? uiThread = null)
   : SpecificationUsingACollection(DataNeeded.None, notesKept, uiThread);
#pragma warning restore CA1711
