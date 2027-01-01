using System.Collections.Generic;
using System.IO;
using Compze.DependencyInjection;
using Compze.Teventive;
using Compze.Teventive.MemoryImageStateStore;
using Compze.Teventive.MemoryImageStateStore.MemoryPack;
using Compze.Teventive.MemoryImageStateStore.Testing;
using Compze.Teventive.Taggregates.BaseClasses;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Note.Vocabulary;

namespace JAStudio.Core.Storage;

/// <summary>
/// The notes' files in a corpus checkout, a JSON file for each note, where the memory image state store that keeps the notes stores them:<br/>
/// Compze's storage of taggregates in files (<see cref="MemoryImageStateStoreBuilder.StoreInJsonFiles{TService}"/>), each file holding what<br/>
/// Compze's serializer on System.Text.Json, which <see cref="AppBootstrapper"/> composes, makes of the note's snapshot, its DTO, after the note's<br/>
/// <see cref="ITaggregate.Version"/>, <c>"$version"</c>. A file holding a property the DTO doesn't have fails to load, such as a file of an older<br/>
/// format, which would otherwise load as a note without what it held.
/// </summary>
/// <remarks>
/// Each change to a note raises its version by at least one, so a note that was changed and changed back has another file than before. A file<br/>
/// without a version, as every file was until Compze 0.126.0-alpha, loads at version 1, and gets its note's version when the note next changes, or<br/>
/// when every file is written (<see cref="JPCollection.WriteEveryNoteAnew"/>).<br/>
/// Each class of note has a folder of its own in the corpus checkout, <c>vocab</c>, <c>kanji</c> and <c>sentences</c>, and each note's file in it is<br/>
/// <c>&lt;first two hex digits of its id&gt;/&lt;id&gt;.json</c>, as JAStudio has always stored them. Compze keeps files of its own in<br/>
/// <c>.state-store</c> in the corpus checkout, which the corpus repository ignores: the journals of its commits, and the cache it starts from,<br/>
/// a MemoryPack file of each class's snapshots.<br/>
/// review-naming: CorpusNoteFiles is a name taggregates-opus chose (2026-11-16).
/// </remarks>
public sealed class CorpusNoteFiles(DirectoryInfo corpusCheckout)
{
   /// <summary>The folder of the vocab's files, and the name the store knows <see cref="VocabNote"/>'s snapshots by.</summary>
   public const string VocabFolder = "vocab";
   /// <summary>The folder of the kanji's files, and the name the store knows <see cref="KanjiNote"/>'s snapshots by.</summary>
   public const string KanjiFolder = "kanji";
   /// <summary>The folder of the sentences' files, and the name the store knows <see cref="SentenceNote"/>'s snapshots by.</summary>
   public const string SentencesFolder = "sentences";

   /// <summary>The corpus checkout whose notes' files these are, such as <see cref="IEnvironmentPaths.CorpusCheckoutDir"/>.</summary>
   public DirectoryInfo CorpusCheckout { get; } = corpusCheckout;

   /// <summary>
   /// The folders of the corpus checkout that hold the notes' files, one for each class of note, as <see cref="DeclareIn(MemoryImageStateStoreBuilder)"/><br/>
   /// declares them to the store: where git looks for the notes' files that changed.
   /// </summary>
   public static IReadOnlyList<string> NoteFolders { get; } = [VocabFolder, KanjiFolder, SentencesFolder];

   /// <summary>
   /// Declares the notes in <paramref name="store"/>: the classes of note, with their indexes, kept in their files in the corpus checkout of the<br/>
   /// <see cref="CorpusNoteFiles"/> the container holds. The store starts from a cache of them, and reads only the files changed since it was<br/>
   /// written. Compze keeps each note's file as JAStudio always has:<br/>
   /// <c>&lt;its class's folder&gt;/&lt;first two hex digits of its id&gt;/&lt;id&gt;.json</c>.
   /// </summary>
   internal static void DeclareIn(MemoryImageStateStoreBuilder store) => DeclareIn(store, onAnInMemoryFileSystem: false);

   /// <summary>
   /// As <see cref="DeclareIn(MemoryImageStateStoreBuilder)"/>, with the files kept in memory rather than on the disk, for the specifications: the corpus<br/>
   /// checkout is then only where the files' paths begin. They're read and changed through Compze's <see cref="IInMemoryFileSystem"/>.
   /// </summary>
   internal static void DeclareOnAnInMemoryFileSystemIn(MemoryImageStateStoreBuilder store) => DeclareIn(store, onAnInMemoryFileSystem: true);

   static void DeclareIn(MemoryImageStateStoreBuilder store, bool onAnInMemoryFileSystem) =>
      store.StoreInJsonFiles((CorpusNoteFiles files) => files.CorpusCheckout,
                              files =>
                              {
                                 files.UseMemoryPackCache();
                                 if(onAnInMemoryFileSystem) files.UseInMemoryFileSystem();
                                 DeclareNoteClassesIn(files);
                                 VocabIndexes.DeclareIn(files);
                                 KanjiIndexes.DeclareIn(files);
                                 SentenceIndexes.DeclareIn(files);
                              });

   /// <summary>
   /// Declares the three classes of note in <paramref name="files"/>, each with its folder. The store builds a note empty with Compze's<br/>
   /// <see cref="TaggregateDependencies"/> and the <see cref="NoteServices"/>, both to restore it from its snapshot, its DTO, and to create a new one<br/>
   /// (<see cref="NoteUnitOfWork.Create{TNote}"/>).
   /// </summary>
   static void DeclareNoteClassesIn(TaggregateFilesBuilder files) => files
     .Taggregate(TrackedTransient.For<VocabNote>().CreatedBy((TaggregateDependencies dependencies, NoteServices services) => new VocabNote(dependencies, services)), VocabFolder)
     .Taggregate(TrackedTransient.For<KanjiNote>().CreatedBy((TaggregateDependencies dependencies, NoteServices services) => new KanjiNote(dependencies, services)), KanjiFolder)
     .Taggregate(TrackedTransient.For<SentenceNote>().CreatedBy((TaggregateDependencies dependencies, NoteServices services) => new SentenceNote(dependencies, services)), SentencesFolder);
}
