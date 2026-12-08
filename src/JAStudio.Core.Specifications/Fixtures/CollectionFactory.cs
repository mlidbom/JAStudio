using System;
using System.Collections.Concurrent;
using Compze.Contracts;
using Compze.DependencyInjection;
using JAStudio.Core.Specifications.LanguageServices.ParsingCases;
using JAStudio.Core.TestUtils;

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

   public static AppScope InjectCollectionWithSelectData(DataNeeded data, NotesKept notesKept = NotesKept.InMemory)
   {
      Contract.Argument.Assert(data == DataNeeded.None || notesKept == NotesKept.InMemory, () => "The specifications' corpus is loaded only into notes kept in memory.");
      var jastudio = StartAnApp(notesKept);
      if(data != DataNeeded.None) TheCorpusWith(data).LoadInto(jastudio.CoreApp);
      return jastudio;
   }

   /// <summary>A JAStudio of the specifications, its notes kept as <paramref name="notesKept"/> says, with no notes.</summary>
   internal static AppScope StartAnApp(NotesKept notesKept)
   {
      var coreAppHost = AppBootstrapper.StartForTests(notesKept);
      return new AppScope(coreAppHost, coreAppHost.Root.Resolve<TestEnvironmentPaths>());
   }

   static TheSpecificationsCorpus TheCorpusWith(DataNeeded data) =>
      Corpora.GetOrAdd(data, it => new Lazy<TheSpecificationsCorpus>(() => TheSpecificationsCorpus.With(it))).Value;

   public sealed class AppScope(CoreAppHost coreAppHost, TestEnvironmentPaths paths) : IDisposable
   {
      readonly CoreAppHost _coreAppHost = coreAppHost;
      readonly TestEnvironmentPaths _paths = paths;
      public CoreApp CoreApp => _coreAppHost.CoreApp;

      /// <summary>
      /// Stops the JAStudio, and then deletes its folders: once the container has disposed the services that use them, such as the memory image<br/>
      /// state store, which holds a lock file in the corpus folder until then.
      /// </summary>
      public void Dispose()
      {
         _coreAppHost.Dispose();
         _paths.Dispose();
      }
   }
}
