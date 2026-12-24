using System;
using System.Collections.Concurrent;
using System.IO;
using Compze.DependencyInjection.Abstractions;
using Compze.Internals.Contracts;
using JAStudio.Core.Specifications.Anki;
using JAStudio.Core.Specifications.LanguageServices.ParsingCases;
using JAStudio.Core.TaskRunners;
using JAStudio.Core.TestUtils;
using JAStudio.SpecificationSupport;

namespace JAStudio.Core.Specifications.Fixtures;

[Flags]
public enum DataNeeded
{
   None = 0,
   Kanji = 2,
   /// <summary>The vocab of the parsing cases' corpus (<see cref="ParsingCasesFolder.Corpus"/>): real vocab of the corpus,<br/>
   /// committed with the specifications.</summary>
   Vocabulary = 4,
   Sentences = 8,
   All = Kanji | Vocabulary | Sentences
}

/// <summary>
/// Starts the specifications' JAStudios, each with a collection of its own, holding the notes <see cref="DataNeeded"/> says: loaded from the files of<br/>
/// <see cref="TheSpecificationsCorpus"/>, made once for each <see cref="DataNeeded"/>, as JAStudio loads the corpus when it starts.
/// </summary>
public static class CollectionFactory
{
   static readonly ConcurrentDictionary<DataNeeded, Lazy<TheSpecificationsCorpus>> Corpora = new();

   /// <summary>
   /// A JAStudio of the specifications, its notes kept as <paramref name="notesKept"/> says, holding the notes <paramref name="data"/> says, and<br/>
   /// posting to <paramref name="uiThread"/> as its UI thread (<see cref="AppBootstrapper.StartForTests"/>).<br/>
   /// <paramref name="registerTheSpecificationsOwnServices"/> registers services of the specification's own, besides the specifications'<br/>
   /// environment's, such as the file of an Anki collection to read (<see cref="SpecificationReadingAnAnkiCollectionFile"/>). None by default.
   /// </summary>
   public static AppScope InjectCollectionWithSelectData(DataNeeded data, NotesKept notesKept = NotesKept.InMemory, IUIThreadDispatcher? uiThread = null,
                                                         Action<IComponentRegistrar>? registerTheSpecificationsOwnServices = null)
   {
      Contract.Argument.Assert(data == DataNeeded.None || notesKept == NotesKept.InMemory, () => "The specifications' corpus is loaded only into notes kept in memory.");
      var jastudio = new AppScope(notesKept, uiThread, registerTheSpecificationsOwnServices);
      if(data != DataNeeded.None) TheCorpusWith(data).LoadInto(jastudio.CoreApp);
      return jastudio;
   }

   /// <summary>A JAStudio of the specifications, its notes kept as <paramref name="notesKept"/> says, with no notes (<see cref="AppBootstrapper.StartForTests"/>).</summary>
   internal static AppScope StartAnApp(NotesKept notesKept) => new(notesKept, uiThread: null, registerTheSpecificationsOwnServices: null);

   static TheSpecificationsCorpus TheCorpusWith(DataNeeded data) =>
      Corpora.GetOrAdd(data, it => new Lazy<TheSpecificationsCorpus>(() => TheSpecificationsCorpus.With(it))).Value;

   /// <summary>A JAStudio of the specifications, started in folders of its own, which it owns.</summary>
   public sealed class AppScope : IDisposable
   {
      readonly DirectoryInfo _checkout = SpecificationFolders.Create("checkout");
      readonly CoreAppHost _coreAppHost;

      internal AppScope(NotesKept notesKept, IUIThreadDispatcher? uiThread, Action<IComponentRegistrar>? registerTheSpecificationsOwnServices) =>
         _coreAppHost = AppBootstrapper.StartForTests(new TestEnvironmentPaths(_checkout), registrar =>
         {
            TheServicesCoreDoesntKnow.RegisterIn(registrar);
            registerTheSpecificationsOwnServices?.Invoke(registrar);
         }, notesKept, uiThread);

      public CoreApp CoreApp => _coreAppHost.CoreApp;

      /// <summary>
      /// Stops the JAStudio, and then deletes its folders: once the container has disposed the services that use them, such as the memory image<br/>
      /// state store, which holds a lock file in the corpus folder until then.
      /// </summary>
      public void Dispose()
      {
         _coreAppHost.Dispose();
         SpecificationFolders.Delete(_checkout);
      }
   }
}
