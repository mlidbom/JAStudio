using System.IO;
using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using JAStudio.Anki;
using JAStudio.Anki.CollectionDatabase;
using JAStudio.Audio;
using JAStudio.Core;
using JAStudio.Core.Configuration;
using JAStudio.Core.Importing.RawNotes;
using JAStudio.Core.Studying;
using JAStudio.Core.Studying.StudyNotes;
using JAStudio.Core.TaskRunners;
using JAStudio.TextToSpeech;

namespace JAStudio.HeadlessHost;

/// <summary>
/// Wires JAStudio for running without Anki or a UI: the notes come from a corpus checkout, as in the standalone JAStudio, and the studying statuses from an<br/>
/// Anki profile's collection file, read while Anki may be running, or from none, on a computer with no Anki profile. Whatever needs Anki itself, such<br/>
/// as suspending a note's cards, refuses. It plays no audio, and its text-to-speech settings have no keys<br/>
/// (<see cref="HeadlessEnvironmentPaths.TextToSpeechSettingsFile"/>), so it calls no tts-provider.
/// </summary>
class HeadlessEnvironmentDependenciesRegistrar : IEnvironmentSpecificDependenciesRegistrar
{
   readonly HeadlessJAStudioSetup _setup;
   readonly HeadlessJAStudioUIThreadDispatcher _uiThreadDispatcher;

   public HeadlessEnvironmentDependenciesRegistrar(HeadlessJAStudioSetup setup, HeadlessJAStudioUIThreadDispatcher uiThreadDispatcher)
   {
      _setup = setup;
      _uiThreadDispatcher = uiThreadDispatcher;
   }

   public void WireEnvironmentSpecificServices(IComponentRegistrar registrar)
   {
      registrar.Register(
         Singleton.For<IEnvironmentPaths>().Instance(new HeadlessEnvironmentPaths(_setup)),
         Singleton.For<IUnhandledExceptionHandler>().Instance(new HeadlessUnhandledExceptionHandler()),
         Singleton.For<SRSAvailability>().Instance(SRSAvailability.Unavailable),
         Singleton.For<ISRSWindows>().Instance(new NoSRSWindows()),
         Singleton.For<ISRSMedia>().Instance(new NoSRSMedia()),
         Singleton.For<IUIThreadDispatcher>().Instance(_uiThreadDispatcher),
         Singleton.For<IConfigDictSource>().Instance(new HeadlessConfigDictSource()),
         Singleton.For<IReadingsMappingsSource>().CreatedBy((IEnvironmentPaths paths) => new FileReadingsMappingsSource(paths)),
         Singleton.For<ISRSTagOperations>().Instance(new HeadlessAnkiTagOperations()),
         Singleton.For<IAudioOutput>().Instance(new NoAudioOutput()),
         Singleton.For<ITextToSpeechProviderFactory>().Instance(new TextToSpeechProviderFactory())
      );
      if(_setup.AnkiCollectionFile is {} ankiCollectionFile)
         RegisterTheAnkiCollection(registrar, ankiCollectionFile);
      else
         RegisterNoAnkiCollection(registrar);
   }

   /// <summary>Has the study-notes and the note types for raw notes read from <paramref name="ankiCollectionFile"/>, as the standalone JAStudio reads Anki's.</summary>
   static void RegisterTheAnkiCollection(IComponentRegistrar registrar, FileInfo ankiCollectionFile)
   {
      registrar.Register(
         Singleton.For<AnkiCollectionDatabase>().Instance(new AnkiCollectionFile(ankiCollectionFile)),
         Singleton.For<IAnkiRawNotes>().CreatedBy(IAnkiRawNotes (AnkiCollectionDatabase database) => new HeadlessAnkiRawNotes(database)),
         Singleton.For<ISRSStudyNotes>().CreatedBy(ISRSStudyNotes (StudyNotesInAnkisDatabase inTheFile) => new HeadlessAnkiStudyNotes(inTheFile))
      );
      ReadingAnkisCollectionDatabase.RegisterIn(registrar);
   }

   /// <summary>With no Anki collection, as on a computer with no Anki profile: no note has a study-note, and there's no note type for raw notes.</summary>
   static void RegisterNoAnkiCollection(IComponentRegistrar registrar) =>
      registrar.Register(
         Singleton.For<IAnkiRawNotes>().Instance(new HeadlessAnkiRawNotes(database: null)),
         Singleton.For<ISRSStudyNotes>().Instance(new HeadlessAnkiStudyNotes(inTheFile: null))
      );
}
