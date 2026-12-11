using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using JAStudio.Anki;
using JAStudio.Anki.AnkisFunctions.OverHttp;
using JAStudio.Anki.CollectionDatabase;
using JAStudio.Audio;
using JAStudio.Core;
using JAStudio.Core.Configuration;
using JAStudio.Core.Importing.RawNotes;
using JAStudio.Core.Studying;
using JAStudio.Core.Studying.StudyNotes;
using JAStudio.Core.TaskRunners;
using JAStudio.SourceCheckouts;
using JAStudio.TextToSpeech;
using JAStudio.UI.Utils;

namespace JAStudio.StandaloneHost;

/// <summary>
/// Wires the standalone JAStudio: JAStudio as a program of its own, working on the source checkout it was started on, with Anki as a program beside<br/>
/// it. What is Anki's, such as the study-notes, it reaches by calling the Anki that runs over HTTP (<see cref="AnkiOverHttp"/>). While no Anki<br/>
/// runs, or Anki can't let JAStudio use its collection, a call to Anki fails, changing nothing, and says why what is Anki's can't be used<br/>
/// (<see cref="AnkisAvailabilityOverHttp"/>): JAStudio runs without Anki.
/// </summary>
sealed class EnvironmentDependenciesRegistrar : IEnvironmentSpecificDependenciesRegistrar
{
   readonly SourceCheckout _sourceCheckout;
   readonly AvaloniaUnhandledExceptionHandler _unhandledExceptionHandler;

   /// <param name="sourceCheckout">The source checkout the standalone JAStudio works on.</param>
   /// <param name="unhandledExceptionHandler">Shows the person what failed, which the standalone JAStudio also has show what fails on the UI thread.</param>
   public EnvironmentDependenciesRegistrar(SourceCheckout sourceCheckout, AvaloniaUnhandledExceptionHandler unhandledExceptionHandler)
   {
      _sourceCheckout = sourceCheckout;
      _unhandledExceptionHandler = unhandledExceptionHandler;
   }

   public void WireEnvironmentSpecificServices(IComponentRegistrar registrar)
   {
      registrar.Register(
         Singleton.For<AnkiOverHttp>().CreatedBy(() => new AnkiOverHttp(AnkisHttpServerAccessFile.OfThisUser)),
         Singleton.For<IEnvironmentPaths>().CreatedBy(IEnvironmentPaths (AnkiOverHttp anki) => new EnvironmentPaths(_sourceCheckout, anki.Media)),
         Singleton.For<IUnhandledExceptionHandler>().Instance(_unhandledExceptionHandler),
         Singleton.For<IUIThreadDispatcher>().Instance(new AvaloniaUIThreadDispatcher()),
         Singleton.For<IConfigDictSource>().CreatedBy((IEnvironmentPaths paths) => new ConfigurationFile(paths)),
         Singleton.For<IReadingsMappingsSource>().CreatedBy((IEnvironmentPaths paths) => new FileReadingsMappingsSource(paths)),
         Singleton.For<SRSAvailability>().CreatedBy(SRSAvailability (AnkiOverHttp anki) => new AnkisAvailabilityOverHttp(anki)),
         Singleton.For<AnkiCollectionDatabase>().CreatedBy(AnkiCollectionDatabase (AnkiOverHttp anki) => new AnkisOwnConnection(anki.Database)),
         Singleton.For<ISRSWindows>().CreatedBy(ISRSWindows (AnkiOverHttp anki) => new AnkisOwnWindows(anki.Windows)),
         Singleton.For<ISRSMedia>().CreatedBy(ISRSMedia (AnkiOverHttp anki) => new AnkisMediaFolder(anki.Media)),
         Singleton.For<ISRSTagOperations>().CreatedBy(ISRSTagOperations (StudyNoteIds studyNoteIds, AnkiOverHttp anki) => new AnkiTagOperations(studyNoteIds, anki.Tags)),
         Singleton.For<ISRSStudyNotes>().CreatedBy(ISRSStudyNotes (StudyNotesInAnkisDatabase inTheDatabase, StudyNoteIds studyNoteIds, AnkiOverHttp anki) =>
                                                      new AnkiStudyNotes(inTheDatabase, studyNoteIds, anki.Notes)),
         Singleton.For<IAnkiRawNotes>().CreatedBy(IAnkiRawNotes (AnkiCollectionDatabase database, AnkiOverHttp anki) => new AnkiRawNotes(database, anki.Notes)),
         Singleton.For<IAudioOutput>().Instance(new SoundFlowAudioOutput()),
         Singleton.For<ITextToSpeechProviderFactory>().Instance(new TextToSpeechProviderFactory())
      );
      ReadingAnkisCollectionDatabase.RegisterIn(registrar);
   }
}
