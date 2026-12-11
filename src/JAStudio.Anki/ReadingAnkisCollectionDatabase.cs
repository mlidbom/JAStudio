using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using JAStudio.Anki.CollectionDatabase;

namespace JAStudio.Anki;

/// <summary>
/// Wires what every JAStudio reads from Anki's collection database the same way, the study-notes (<see cref="StudyNotesInAnkisDatabase"/>), over<br/>
/// the <see cref="AnkiCollectionDatabase"/> the registrar has: the standalone JAStudio's, through Anki's own connection, and the headless JAStudio's<br/>
/// and the specifications', from a collection file. Each registers its database, then this.
/// </summary>
public static class ReadingAnkisCollectionDatabase
{
   public static void RegisterIn(IComponentRegistrar registrar) =>
      registrar.Register(Singleton.For<StudyNotesInAnkisDatabase>().CreatedBy((AnkiCollectionDatabase database) => new StudyNotesInAnkisDatabase(database)));
}
