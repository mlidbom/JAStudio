using System;
using System.Collections.Generic;
using System.Threading;
using Compze.DependencyInjection.Abstractions;
using Compze.Internals.SystemBX.ThreadingBX.TasksBX;
using Compze.Tessaging.Engine;
using Compze.Tessaging.TessageTypes;
using Compze.Teventive.MemoryImageStateStore;
using Compze.Teventive.MemoryImageStateStore.Testing;
using Compze.Teventive.TaggregateStores;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Core.Specifications.Fixtures;
using JAStudio.Core.Storage;
using JAStudio.Core.TaskRunners;
using JAStudio.Core.TestUtils;

namespace JAStudio.Core.Specifications;

#pragma warning disable CA1711 // "Collection" is the domain's word here: JAStudio's collection of notes, as Anki has its own, not a .NET collection (Magnus, 2026-12-09).
/// <summary>
/// A specification of a JAStudio of its own, whose collection holds the notes <paramref name="data"/> says, kept as <paramref name="notesKept"/> says,<br/>
/// and which posts to <paramref name="uiThread"/> as its UI thread: by default the specification's own thread, which runs what was posted when it<br/>
/// waits (<see cref="NoUIThreadDispatcher"/>). <paramref name="registerTheSpecificationsOwnServices"/> registers services of the specification's own,<br/>
/// such as the file of an Anki collection to read.
/// </summary>
public abstract class SpecificationUsingACollection(DataNeeded data = DataNeeded.All, NotesKept notesKept = NotesKept.InMemory, IUIThreadDispatcher? uiThread = null,
                                                    Action<IComponentRegistrar>? registerTheSpecificationsOwnServices = null) : IDisposable
#pragma warning restore CA1711
{
   /// <summary>
   /// Disposes the app once the work the specification started in the background has finished, and every tevent published has been observed, and<br/>
   /// fails the specification if that work failed.
   /// </summary>
   public virtual void Dispose()
   {
      try
      {
         GetService<RethrowingUnhandledExceptionHandler>().WaitUntilTheStartedWorkHasFinished();
         WaitUntilEveryTeventPublishedHasBeenObserved();
      }
      finally
      {
         _appScope.Dispose();
      }
   }

   readonly CollectionFactory.AppScope _appScope = CollectionFactory.InjectCollectionWithSelectData(data, notesKept, uiThread, registerTheSpecificationsOwnServices);

   protected TService GetService<TService>() where TService : class => _appScope.CoreApp.Services.Resolve<TService>();

   protected NoteServices NoteServices => GetService<NoteServices>();

   /// <summary>The text of <paramref name="note"/>'s file, as the memory image state store last wrote it, or as <see cref="WriteTheFileOf"/><br/>
   /// wrote it.</summary>
   protected string TheStoredFileOf(JPNote note) => GetService<IInMemoryFileSystem>().ReadAllText(PathOfTheFileOf(note));

   /// <summary>
   /// Writes <paramref name="note"/>'s file as it is now, behind the memory image state store's back, as an edit to the corpus checkout on the<br/>
   /// disk would: what the<br/>
   /// next reload of the collection sees.
   /// </summary>
   protected void WriteTheFileOf(JPNote note) => GetService<IInMemoryFileSystem>().WriteAllText(PathOfTheFileOf(note), GetService<NoteSerializer>().Serialize(note));

   string PathOfTheFileOf(JPNote note) => GetService<ITaggregateJsonFiles>().GetPath(note);

   /// <summary>The tevents observed so far (<see cref="TeventsObserved"/>), once every tevent published so far has been.</summary>
   protected IReadOnlyList<ITevent> TeventsObservedSoFar()
   {
      WaitUntilEveryTeventPublishedHasBeenObserved();
      return GetService<TeventsObserved>().SoFar();
   }

   /// <summary>
   /// Waits until every tevent published so far has been observed, and, when this thread is the UI thread (<see cref="NoUIThreadDispatcher"/>, the<br/>
   /// default), the calls posted to it meanwhile have run here: what the application does once a change has committed, such as a view model showing<br/>
   /// it, has then been done. A posted call may publish tevents of its own, so it waits until neither is left.
   /// </summary>
   protected void WaitUntilEveryTeventPublishedHasBeenObserved()
   {
      do GetService<ILocalTessagingEngine>().AwaitNoTessagesInFlightAsync().WaitUnwrappingException();
      while(RunWhatWasPostedToTheUIThread());
   }

   /// <summary>
   /// Waits until <paramref name="condition"/> holds, for at most <paramref name="timeout"/>, running meanwhile the calls posted to the UI thread when<br/>
   /// this thread is it (<see cref="NoUIThreadDispatcher"/>, the default), as a UI thread keeps doing while it waits: a view model shows a change<br/>
   /// through such a call.
   /// </summary>
   /// <returns>Whether <paramref name="condition"/> held before <paramref name="timeout"/> passed.</returns>
   protected bool KeepRunningTheUIThreadUntil(Func<bool> condition, TimeSpan timeout) => SpinWait.SpinUntil(() =>
   {
      RunWhatWasPostedToTheUIThread();
      return condition();
   }, timeout);

   /// <summary>
   /// Runs the calls posted to the UI thread so far, on this thread (<see cref="NoUIThreadDispatcher.RunWhatWasPosted"/>), when this thread is the UI<br/>
   /// thread: not when the specification was given a UI thread of its own, which runs them itself.
   /// </summary>
   /// <returns>Whether it ran any.</returns>
   bool RunWhatWasPostedToTheUIThread() => GetService<IUIThreadDispatcher>() is NoUIThreadDispatcher theUIThread && theUIThread.RunWhatWasPosted();

   protected VocabNote CreateVocab(string question, string answer, params string[] readings) =>
      VocabNote.Create(NoteServices, question, answer, readings);

   protected VocabNote CreateVocab(string question, string answer, IReadOnlyList<string> readings, IEnumerable<string> forms) =>
      VocabNote.Create(NoteServices, question, answer, readings, forms);

   /// <summary>Creates a kanji with the readings <paramref name="onReadings"/> and <paramref name="kunReadings"/>, each written in the <see cref="KanjiReadingsNotation"/>.</summary>
   protected KanjiNote CreateKanji(string question, string answer, string onReadings, string kunReadings)
   {
      var kanji = KanjiNote.Create(NoteServices, question, answer);
      KanjiReadingsNotation.AddTo(kanji, onReadings, kunReadings);
      return kanji.Reference().Current;
   }

   /// <summary>
   /// <paramref name="note"/>, given a study-note in the pretend Anki, as a person choosing to study it will (<see cref="PretendAnki.GiveAStudyNoteTo"/>):<br/>
   /// creating a note gives it none.
   /// </summary>
   protected TNote WithAStudyNote<TNote>(TNote note) where TNote : JPNote
   {
      GetService<PretendAnki>().GiveAStudyNoteTo(note);
      return note;
   }

   /// <summary>
   /// A new, empty <typeparamref name="TNote"/> that goes into no store, so never into the collection, built as the collection's store builds one<br/>
   /// (<see cref="ITaggregateInstantiator"/>): for a specification of a note's own logic, which changes it outside any edit.
   /// </summary>
   protected TNote AnEmptyNoteOutsideTheCollection<TNote>() where TNote : JPNote => GetService<ITaggregateInstantiator>().Create<TNote>();

   /// <summary>A new vocab outside the collection (<see cref="AnEmptyNoteOutsideTheCollection{TNote}"/>), whose question is <paramref name="question"/>.</summary>
   protected VocabNote AVocabOutsideTheCollection(string question)
   {
      var vocab = AnEmptyNoteOutsideTheCollection<VocabNote>();
      vocab.CreateWithTheQuestion(question);
      return vocab;
   }

   /// <summary>A new kanji outside the collection (<see cref="AnEmptyNoteOutsideTheCollection{TNote}"/>), for the character <paramref name="question"/>.</summary>
   protected KanjiNote AKanjiOutsideTheCollection(string question)
   {
      var kanji = AnEmptyNoteOutsideTheCollection<KanjiNote>();
      kanji.CreateWithTheQuestion(question);
      return kanji;
   }

   /// <summary>A new sentence outside the collection (<see cref="AnEmptyNoteOutsideTheCollection{TNote}"/>), whose source's question is <paramref name="question"/>.</summary>
   protected SentenceNote ASentenceOutsideTheCollection(string question)
   {
      var sentence = AnEmptyNoteOutsideTheCollection<SentenceNote>();
      sentence.CreateWithTheQuestion(question);
      return sentence;
   }

   protected SentenceNote CreateSentence(string question) =>
      SentenceNote.Create(NoteServices, question);

   protected SentenceNote CreateTestSentence(string question, string answer) =>
      SentenceNote.CreateTestNote(NoteServices, question, answer);
}
