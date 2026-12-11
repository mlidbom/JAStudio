using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using JAStudio.Anki.CollectionDatabase;

namespace JAStudio.Anki;

/// <summary>
/// Wires what reads Anki's collection database, over the <see cref="AnkiCollectionDatabase"/> the registrar has: the standalone JAStudio's, through<br/>
/// Anki's own connection, and the headless JAStudio's and the specifications', from a collection file. Each registers its database, then this.
/// </summary>
public static class ReadingAnkisCollectionDatabase
{
   public static void RegisterIn(IComponentRegistrar registrar) =>
      registrar.Register(Singleton.For<StudyNotesInAnkisDatabase>().CreatedBy((AnkiCollectionDatabase database) => new StudyNotesInAnkisDatabase(database)));
}
