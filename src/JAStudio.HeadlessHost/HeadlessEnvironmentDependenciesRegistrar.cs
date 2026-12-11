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
/// Anki profile's collection file, read while Anki may be running. Whatever needs Anki itself, such as creating a note's Anki note, refuses. It plays no<br/>
/// audio, and its text-to-speech settings have no keys (<see cref="HeadlessEnvironmentPaths.TextToSpeechSettingsFile"/>), so it calls no tts-provider.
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
         Singleton.For<AnkiCollectionDatabase>().Instance(new AnkiCollectionFile(_setup.AnkiCollectionFile)),
         Singleton.For<IAnkiRawNotes>().CreatedBy(IAnkiRawNotes (AnkiCollectionDatabase database) => new HeadlessAnkiRawNotes(database)),
         Singleton.For<IFatalErrorHandler>().Instance(new HeadlessFatalErrorHandler()),
         Singleton.For<SRSAvailability>().Instance(SRSAvailability.Unavailable),
         Singleton.For<ISRSWindows>().Instance(new NoSRSWindows()),
         Singleton.For<ISRSMedia>().Instance(new NoSRSMedia()),
         Singleton.For<IUIThreadDispatcher>().Instance(_uiThreadDispatcher),
         Singleton.For<IConfigDictSource>().Instance(new HeadlessConfigDictSource()),
         Singleton.For<IReadingsMappingsSource>().CreatedBy((IEnvironmentPaths paths) => new FileReadingsMappingsSource(paths)),
         Singleton.For<ISRSTagOperations>().Instance(new HeadlessAnkiTagOperations()),
         Singleton.For<ISRSStudyNotes>().CreatedBy(ISRSStudyNotes (StudyNotesInAnkisDatabase inTheFile) => new HeadlessAnkiStudyNotes(inTheFile)),
         Singleton.For<IAudioOutput>().Instance(new NoAudioOutput()),
         Singleton.For<ITextToSpeechProviderFactory>().Instance(new TextToSpeechProviderFactory())
      );
      ReadingAnkisCollectionDatabase.RegisterIn(registrar);
   }
}
