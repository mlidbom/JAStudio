using Compze.DependencyInjection.Abstractions;
using Compze.Tessaging.TessageBus;
using Compze.Teventive.MemoryImageStateStore;
using JAStudio.Core.Storage;

namespace JAStudio.Core;

/// <summary>
/// Registers environment-specific services into the DI container.
/// Implemented by the Anki addon runtime and by the test harness.
/// </summary>
public interface IEnvironmentSpecificDependenciesRegistrar
{
   void WireEnvironmentSpecificServices(IComponentRegistrar registrar);

   /// <summary>
   /// Declares, through <paramref name="observe"/>, the observers of tevents that this environment adds to the app's own, such as the test harness's,<br/>
   /// which records every tevent for the specifications to assert on. An observer gets a tevent once the unit of work that published it has committed.
   /// </summary>
   void ObserveTevents(ITeventObservationRegistrar observe) {}

   /// <summary>
   /// Declares the notes in <paramref name="store"/>, the memory image state store that keeps them: the classes of note, the indexes the collections<br/>
   /// look notes up by, and where the notes are kept, which is in their files in the corpus checkout (<see cref="CorpusNoteFiles"/>) unless the<br/>
   /// environment says otherwise.
   /// </summary>
   void DeclareNotesIn(MemoryImageStateStoreBuilder store) => CorpusNoteFiles.DeclareIn(store);
}
