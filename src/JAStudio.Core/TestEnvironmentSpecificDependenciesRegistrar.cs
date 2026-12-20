using System;
using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using Compze.Tessaging.TessageBus;
using Compze.Tessaging.TessageTypes;
using Compze.Teventive.MemoryImageStateStore;
using JAStudio.Core.Configuration;
using JAStudio.Core.Importing.RawNotes;
using JAStudio.Core.Storage;
using JAStudio.Core.Studying;
using JAStudio.Core.Studying.StudyNotes;
using JAStudio.Core.TaskRunners;
using JAStudio.Core.TestUtils;

namespace JAStudio.Core;

/// <summary>
/// The specifications' environment, in the folders <see cref="TestEnvironmentPaths"/> made, with its notes kept as <see cref="NotesKept"/> says,<br/>
/// a UI thread of its own (<see cref="IUIThreadDispatcher"/>), and the services of the sprojs Core doesn't reference, as the specifications register them.
/// </summary>
class TestEnvironmentSpecificDependenciesRegistrar(TestEnvironmentPaths paths, NotesKept notesKept, IUIThreadDispatcher uiThread, Action<IComponentRegistrar> registerTheServicesCoreDoesntKnow)
   : IEnvironmentSpecificDependenciesRegistrar
{
   readonly TeventsObserved _teventsObserved = new();
   readonly TestEnvironmentPaths _paths = paths;
   readonly NotesKept _notesKept = notesKept;
   readonly IUIThreadDispatcher _uiThread = uiThread;
   readonly Action<IComponentRegistrar> _registerTheServicesCoreDoesntKnow = registerTheServicesCoreDoesntKnow;

   public void WireEnvironmentSpecificServices(IComponentRegistrar registrar)
   {
      var ankiRawNotes = new InMemoryAnkiRawNotes();
      var pretendAnki = new PretendAnki();
      var unhandledExceptionHandler = new RethrowingUnhandledExceptionHandler();

      registrar.Register(
         Singleton.For<InMemoryAnkiRawNotes>().Instance(ankiRawNotes),
         Singleton.For<IAnkiRawNotes>().Instance(ankiRawNotes),
         Singleton.For<IEnvironmentPaths>().Instance(_paths),
         Singleton.For<TestEnvironmentPaths>().Instance(_paths),
         Singleton.For<PretendAnki>().Instance(pretendAnki),
         Singleton.For<ISRSStudyNotes>().Instance(pretendAnki),
         Singleton.For<ISRSTagOperations>().Instance(pretendAnki),
         Singleton.For<ISRSMedia>().Instance(pretendAnki),
         Singleton.For<RethrowingUnhandledExceptionHandler>().Instance(unhandledExceptionHandler),
         Singleton.For<IUnhandledExceptionHandler>().Instance(unhandledExceptionHandler),
         Singleton.For<SRSAvailability>().Instance(pretendAnki.Availability),
         Singleton.For<ISRSWindows>().Instance(new NoSRSWindows()),
         Singleton.For<IUIThreadDispatcher>().Instance(_uiThread),
         Singleton.For<IConfigDictSource>().CreatedBy((IEnvironmentPaths environmentPaths) => new ConfigurationFile(environmentPaths)),
         Singleton.For<IReadingsMappingsSource>().Instance(new TestReadingsMappingsSource()),
         Singleton.For<TeventsObserved>().Instance(_teventsObserved)
      );
      _registerTheServicesCoreDoesntKnow(registrar);
   }

   public void DeclareWhereTheNotesAreKept(MemoryImageStateStoreBuilder store)
   {
      if(_notesKept == NotesKept.InMemory) CorpusNoteFiles.DeclareOnAnInMemoryFileSystemIn(store);
      else CorpusNoteFiles.DeclareIn(store);
   }

   public void ObserveTevents(ITeventObservationRegistrar observe) => observe.ForTevent<ITevent>((tevent, _) => _teventsObserved.Add(tevent));
}
