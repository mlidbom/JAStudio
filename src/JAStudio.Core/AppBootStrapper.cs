using System;
using System.IO;
using Compze.Contracts;
using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using Compze.DependencyInjection.Microsoft;
using Compze.DependencyInjection.Microsoft.Extensions.Hosting;
using Compze.Serialization.SystemTextJson.Wiring;
using Compze.Tessaging.Engine.Wiring;
using Compze.Tessaging.TessageBus;
using Compze.Teventive.MemoryImageStateStore;
using Compze.Teventive.Taggregates.BaseClasses;
using JAStudio.Core.Batches;
using JAStudio.Core.Configuration;
using JAStudio.Core.Importing;
using JAStudio.Core.Importing.RawNotes;
using JAStudio.Core.LanguageServices.JamdictEx;
using JAStudio.Core.LanguageServices.JanomeEx;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.KanjiRelationships;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Note.Tagging;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Sharing;
using JAStudio.Core.Note.Vocabulary.RelatedVocab;
using JAStudio.Core.Storage;
using JAStudio.Core.Storage.Media;
using JAStudio.Core.Studying;
using JAStudio.Core.Studying.StudyNotes;
using JAStudio.Core.TaskRunners;
using JAStudio.Core.TestUtils;
using JAStudio.Core.UI.Shortcuts;
using JAStudio.Core.UI.Web;
using JAStudio.Core.ViewModels.KanjiList;

namespace JAStudio.Core;

public static class AppBootstrapper
{
   /// <summary>Starts JAStudio's services, as a host program runs them, with what <paramref name="environment"/> registers.</summary>
   public static CoreAppHost StartProduction(IEnvironmentSpecificDependenciesRegistrar environment) => CoreAppHost.StartedWith(Prepare(environment));

   /// <summary>
   /// Starts JAStudio's services as the specifications run them, in the folders <paramref name="paths"/> made, with their notes kept as<br/>
   /// <paramref name="notesKept"/> says. The caller owns the folders, and deletes them once the services have stopped.
   /// </summary>
   /// <param name="paths">The folders the services work in.</param>
   /// <param name="registerTheServicesCoreDoesntKnow">
   /// Registers the services of the sprojs Core doesn't reference, as the specifications have them, such as a fake tts-provider: each host registers<br/>
   /// its own (<see cref="IEnvironmentSpecificDependenciesRegistrar"/>).
   /// </param>
   /// <param name="notesKept">Where the services keep the notes.</param>
   /// <param name="uiThread">
   /// The UI thread the services post to, such as Avalonia's for the specifications that open windows. None by default: a<br/>
   /// <see cref="NoUIThreadDispatcher"/>, whose posted calls the specification's own thread runs.
   /// </param>
   public static CoreAppHost StartForTests(TestEnvironmentPaths paths, Action<IComponentRegistrar> registerTheServicesCoreDoesntKnow, NotesKept notesKept = NotesKept.InMemory,
                                           IUIThreadDispatcher? uiThread = null)
   {
      Contract.State.Assert(CoreApp.IsTesting);
      return CoreAppHost.StartedWith(Prepare(new TestEnvironmentSpecificDependenciesRegistrar(paths, notesKept, uiThread ?? new NoUIThreadDispatcher(), registerTheServicesCoreDoesntKnow)));
   }

   /// <summary>The builder of the container of JAStudio's services, with each of them registered, and what <paramref name="environmentSpecificDependenciesRegistrar"/> registers.</summary>
   static MicrosoftContainerBuilder Prepare(IEnvironmentSpecificDependenciesRegistrar environmentSpecificDependenciesRegistrar)
   {
      var builder = new MicrosoftContainerBuilder();
      var registrar = builder.Registrar;

      environmentSpecificDependenciesRegistrar.WireEnvironmentSpecificServices(registrar);

      registrar.Register(
         Singleton.For<CoreApp>().CreatedBy((TemporaryServiceLocator services, IEnvironmentPaths paths, BackgroundTaskManager backgroundTasks) => new CoreApp(services, paths, backgroundTasks)),
         Singleton.For<ConfigurationStore>().CreatedBy((IReadingsMappingsSource readingsMappingsSource, IConfigDictSource configDictSource, IIndependentTeventPublisher tevents) =>
                                                          new ConfigurationStore(readingsMappingsSource, configDictSource, tevents)),
         Singleton.For<TemporaryServiceLocator>().CreatedBy((IRootResolver resolver) => new TemporaryServiceLocator(resolver)),
         Singleton.For<JapaneseConfig>().CreatedBy((ConfigurationStore store) => store.Config()),
         Singleton.For<JPCollection>().CreatedBy((NoteServices noteServices, IRootResolver resolver, MediaFileIndex mediaFileIndex, MediaStorageService mediaStorage, ISRSStudyNotes studyNotesInTheSRS) =>
                                                    new JPCollection(noteServices, resolver, mediaFileIndex, mediaStorage, studyNotesInTheSRS)),
         Singleton.For<AnkiTagChanges>().CreatedBy((JPCollection collection, ISRSTagOperations anki) => new AnkiTagChanges(collection, anki)),
         Singleton.For<SRSSync>().CreatedBy((JPCollection collection, ISRSStudyNotes studyNotes, ISRSMedia srsMedia, SRSAvailability srsAvailability, AutomaticImportRuns automaticImportRuns,
                                             TaskRunner taskRunner) =>
                                               new SRSSync(collection, studyNotes, srsMedia, srsAvailability, automaticImportRuns, taskRunner)),
         Singleton.For<VocabCollection>().CreatedBy((JPCollection col) => col.Vocab),
         Singleton.For<KanjiCollection>().CreatedBy((JPCollection col) => col.Kanji),
         Singleton.For<SentenceCollection>().CreatedBy((JPCollection col) => col.Sentences),

         // Media storage
         Singleton.For<MediaFileIndex>().CreatedBy((IEnvironmentPaths paths, TaskRunner taskRunner) => new MediaFileIndex(paths, taskRunner)),
         Singleton.For<MediaStorageService>().CreatedBy((IEnvironmentPaths paths, MediaFileIndex index) => new MediaStorageService(paths, index)),

         // Importing
         Singleton.For<SavedImportProfiles>().CreatedBy((IEnvironmentPaths paths) => new SavedImportProfiles(paths)),
         Singleton.For<Importer>().CreatedBy((IAnkiRawNotes ankiRawNotes, NoteServices noteServices, MediaFileIndex mediaFileIndex, MediaStorageService mediaStorage, IEnvironmentPaths paths, TaskRunner taskRunner) =>
                                                new Importer(ankiRawNotes, noteServices, mediaFileIndex, mediaStorage, paths, taskRunner)),
         Singleton.For<AutomaticImportRuns>().CreatedBy((SavedImportProfiles savedProfiles, Importer importer, BackgroundTaskManager backgroundTaskManager) =>
                                                           new AutomaticImportRuns(savedProfiles, importer, backgroundTaskManager)),

         // Matching
         Singleton.For<SharedConditions>().CreatedBy((IEnvironmentPaths paths, IRootResolver resolver) => new SharedConditions(paths, new Lazy<VocabCollection>(resolver.Resolve<VocabCollection>))),

         // Core services
         Singleton.For<Settings>().CreatedBy((JapaneseConfig config) => new Settings(config)),
         Singleton.For<AnalysisServices>().CreatedBy((VocabCollection vocab, DictLookup dictLookup, Settings settings) => new AnalysisServices(vocab, dictLookup, settings)),
         Singleton.For<StudyNoteIds>().CreatedBy(() => new StudyNoteIds()),
         Singleton.For<WhatTheSRSHoldsOfTheStudyNotes>().CreatedBy(() => new WhatTheSRSHoldsOfTheStudyNotes()),
         Singleton.For<LocalNoteUpdater>().CreatedBy((TaskRunner taskRunner, JPCollection collection, JapaneseConfig config, DictLookup dictLookup, VocabNoteFactory vocabNoteFactory) =>
                                                        new LocalNoteUpdater(taskRunner, collection, config, dictLookup, vocabNoteFactory)),
         Singleton.For<TaskRunner>().CreatedBy((DialogProgressPresenter dialogPresenter) => new TaskRunner(dialogPresenter)),
         Singleton.For<DialogProgressPresenter>().CreatedBy((IUIThreadDispatcher dispatcher) => new DialogProgressPresenter(dispatcher)),
         Singleton.For<BackgroundTaskManager>().CreatedBy((IUnhandledExceptionHandler unhandledExceptionHandler) => new BackgroundTaskManager(unhandledExceptionHandler)),

         // Services owned by JPCollection — registered as property accessors
         Singleton.For<NoteServices>().CreatedBy((IRootResolver resolver) => new NoteServices(resolver)),
         Singleton.For<DictLookup>().CreatedBy((JPCollection col) => col.DictLookup),
         Singleton.For<VocabNoteFactory>().CreatedBy((JPCollection col) => col.VocabNoteFactory),
         Singleton.For<VocabNoteGeneratedData>().CreatedBy((JPCollection col) => col.VocabNoteGeneratedData),
         Singleton.For<NoteSerializer>().CreatedBy((ITaggregateJsonFiles noteFiles) => new NoteSerializer(noteFiles)),
         Singleton.For<KanjiNoteMnemonicMaker>().CreatedBy((JapaneseConfig config) => new KanjiNoteMnemonicMaker(config)),

         // What the spaced repetition system asks of JAStudio
         Singleton.For<NoteViewShortcuts>().CreatedBy((JapaneseConfig config) => new NoteViewShortcuts(config)),
         Singleton.For<HowLongToShowTheQuestion>().CreatedBy((JapaneseConfig config) => new HowLongToShowTheQuestion(config)),
         Singleton.For<TimeboxLengths>().CreatedBy((JapaneseConfig config) => new TimeboxLengths(config)),

         // ViewModels
         Singleton.For<SentenceKanjiListViewModel>().CreatedBy((KanjiCollection kanji) => new SentenceKanjiListViewModel(kanji)),

         // The note pages the card server serves
         Singleton.For<ChangesThatOutdateNotePages>().CreatedBy((IDynamicTeventObservers dynamicObservers) => new ChangesThatOutdateNotePages(dynamicObservers))
      );

      ComposeTheMemoryImageStateStoreOfTheNotes(registrar, environmentSpecificDependenciesRegistrar);
      ComposeTheTessagingEngine(registrar, environmentSpecificDependenciesRegistrar);

      // Allow ASP.NET Core / Blazor hosts inside this process (CardServer) to spin up a
      // child container whose singletons delegate back to the parent.
      MicrosoftChildContainerHostIntegration.RegisterWith(registrar);

      return builder;
   }

   /// <summary>
   /// Composes the memory image state store that keeps the notes: the three classes of note, which it builds empty with Compze's
   /// <see cref="TaggregateDependencies"/> and the <see cref="NoteServices"/>, both to restore them from their snapshots, their DTOs, and to create
   /// new ones (<see cref="NoteUnitOfWork.Create{TNote}"/>); the indexes the collections look notes up by; and its storage, which <paramref name="environment"/> declares:
   /// the notes' files in the corpus checkout (<see cref="CorpusNoteFiles"/>), in <see cref="IEnvironmentPaths.CorpusCheckoutDir"/>, unless it says otherwise.
   /// </summary>
   static void ComposeTheMemoryImageStateStoreOfTheNotes(IComponentRegistrar registrar, IEnvironmentSpecificDependenciesRegistrar environment)
   {
      registrar.Register(Singleton.For<CorpusNoteFiles>().CreatedBy((IEnvironmentPaths paths) => new CorpusNoteFiles(new DirectoryInfo(paths.CorpusCheckoutDir))));
      registrar.SystemTextJsonTaggregateSnapshotSerializer();
      registrar.MemoryImageStateStore(store =>
      {
         environment.DeclareWhereTheNotesAreKept(store);
         store.Taggregate(TrackedTransient.For<VocabNote>().CreatedBy((TaggregateDependencies dependencies, NoteServices services) => new VocabNote(dependencies, services)))
              .Taggregate(TrackedTransient.For<KanjiNote>().CreatedBy((TaggregateDependencies dependencies, NoteServices services) => new KanjiNote(dependencies, services)))
              .Taggregate(TrackedTransient.For<SentenceNote>().CreatedBy((TaggregateDependencies dependencies, NoteServices services) => new SentenceNote(dependencies, services)));
         VocabIndexes.DeclareIn(store);
         KanjiIndexes.DeclareIn(store);
         SentenceIndexes.DeclareIn(store);
      });
   }

   /// <summary>
   /// Composes the engine that dispatches the tevents: to the participation handlers through which a change to one note reaches others<br/>
   /// (<see cref="DeclareWhatReachesOtherNotes"/>); to its composed observers, declared here: the log of the notes saved (<see cref="SavedNotesLog"/>)<br/>
   /// and those <paramref name="environment"/> declares; and to its dynamic observers, which code creates through <see cref="IDynamicTeventObservers"/> as it<br/>
   /// runs, such as the workspace's view models and the card pages, and which need no declaring.
   /// </summary>
   static void ComposeTheTessagingEngine(IComponentRegistrar registrar, IEnvironmentSpecificDependenciesRegistrar environment) =>
      registrar.LocalTessagingEngine(engine => engine.RegisterTessageBusHandlers(DeclareWhatReachesOtherNotes)
                                                     .ObserveTevents(SavedNotesLog.LogTheNotesEachUnitOfWorkSaved)
                                                     .ObserveTevents(environment.ObserveTevents));

   /// <summary>
   /// Declares the participation handlers through which a change to one note reaches other notes. Compze runs each inside the unit of work that<br/>
   /// made the change, synchronously, as the note that changed ends publishing the tevent the handler handles: what a handler changes is committed,<br/>
   /// or rolled back, with the change. A handler gets the notes it changes through the unit of work running (<see cref="NoteUnitOfWork"/>).
   /// </summary>
   static void DeclareWhatReachesOtherNotes(ITessageBusHandlerRegistrar handle)
   {
      var noteTevents = handle.BestEffortTevents;
      PerfectSynonyms.ShareTheAnswerThrough(noteTevents);
      PerfectSynonyms.KeepTheWebWholeThrough(noteTevents);
      VocabNoteQuestion.RenameTheWordReferencesThrough(noteTevents);
      VocabNoteForms.MirrorTheFormsThrough(noteTevents);
      RelatedVocab.MirrorTheMutualRelationshipsThrough(noteTevents);
      MutualKanjiRelationship.MirrorTheRelationshipsThrough(noteTevents);
   }
}
