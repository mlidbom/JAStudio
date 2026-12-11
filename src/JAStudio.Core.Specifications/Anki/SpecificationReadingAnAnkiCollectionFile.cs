using System.Collections.Generic;
using System.IO;
using Compze.DependencyInjection;
using JAStudio.Anki;
using JAStudio.Anki.CollectionDatabase;
using JAStudio.Core.Specifications.Anki.BulkLoaderTests;
using JAStudio.Core.Studying.StudyNotes;

namespace JAStudio.Core.Specifications.Anki;

/// <summary>
/// A specification that reads an Anki collection from its file, <paramref name="collectionFile"/>, as the headless JAStudio does: the JAStudio of the<br/>
/// specification has the file as its Anki collection's database (<see cref="AnkiCollectionFile"/>), and reads it with what the hosts read theirs<br/>
/// with (<see cref="ReadingAnkisCollectionDatabase"/>). The test collection's file unless the specification gives another.
/// </summary>
/// <remarks>
/// The specifications' environment still has its study-notes from a pretend Anki (<see cref="TestUtils.PretendAnki"/>): the collection's file is read<br/>
/// only when the specification reads it.
/// </remarks>
public abstract class SpecificationReadingAnAnkiCollectionFile(FileInfo collectionFile) : SpecificationStartingWithAnEmptyCollection(
   registerTheSpecificationsOwnServices: registrar =>
   {
      registrar.Register(Singleton.For<AnkiCollectionDatabase>().Instance(new AnkiCollectionFile(collectionFile)));
      ReadingAnkisCollectionDatabase.RegisterIn(registrar);
   })
{
   /// <summary>A specification reading the test collection's file (<see cref="AnkiTestDb"/>).</summary>
   protected SpecificationReadingAnAnkiCollectionFile() : this(new FileInfo(AnkiTestDb.Path)) {}

   /// <summary>The study-notes in the collection's file, as JAStudio reads them (<see cref="StudyNotesInAnkisDatabase"/>).</summary>
   protected IReadOnlyList<StudyNoteInTheSRS> TheStudyNotes() => GetService<StudyNotesInAnkisDatabase>().ReadAll();

   /// <summary>The collection's file, as JAStudio reads it.</summary>
   protected AnkiCollectionDatabase TheCollectionsDatabase => GetService<AnkiCollectionDatabase>();
}
