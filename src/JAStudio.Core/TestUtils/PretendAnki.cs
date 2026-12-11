using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Compze.Abstractions;
using Compze.SystemCE;
using Compze.Threading;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Note.Tagging;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Core.Storage.Media;
using JAStudio.Core.Studying;
using JAStudio.Core.Studying.StudyNotes;

namespace JAStudio.Core.TestUtils;

/// <summary>
/// The student's Anki in specifications, where there's no Anki: it gives the notes specifications choose a pretend study-note<br/>
/// (<see cref="GiveAStudyNoteTo"/>), and JAStudio reads the study-notes from it, and writes and deletes them in it, as in Anki<br/>
/// (<see cref="ISRSStudyNotes"/>): each study-note's corpus note, its fields as they were last written or changed here, the tags specifications or<br/>
/// JAStudio gave it, and the cards specifications suspended. It has no other cards, and no Anki notes but the study-notes. JAStudio changes its<br/>
/// tags as it changes Anki's (<see cref="ISRSTagOperations"/>), and gives it copies of the media files it makes, as it gives Anki's media folder<br/>
/// (<see cref="ISRSMedia"/>).
/// </summary>
/// <remarks>
/// While it can't be used, as while it isn't running (<see cref="Close"/>), each of those fails, changing nothing, with<br/>
/// <see cref="SRSCannotBeUsedNowException"/>, as each call JAStudio makes to Anki does.
/// </remarks>
/// <remarks>
/// Unlike the standalone JAStudio with Anki, the test environment doesn't write a note's study-note when it updates the note: a study-note here has the fields<br/>
/// its note had when it got the study-note, until it's written (<see cref="Write"/>) or a specification changes them.
/// </remarks>
public partial class PretendAnki : ISRSStudyNotes, ISRSTagOperations, ISRSMedia
{
   readonly IMonitor _monitor = IMonitor.New();
   readonly Dictionary<long, StudyNote> _studyNotesByAnkiNoteId = [];
   readonly Dictionary<string, byte[]> _mediaFilesByName = [];
   readonly ItsAvailability _availability = new();
   long _lastAnkiNoteId;

   /// <summary>
   /// The pretend Anki as a spaced repetition system for JAStudio to work with: there is one, which can be used unless it isn't running, or its<br/>
   /// own sync is under way, or it has another profile open.
   /// </summary>
   public SRSAvailability Availability => _availability;

   /// <summary>
   /// Anki closes, as the student closing it does: until it starts again (<see cref="Start"/>), JAStudio can't use what it holds, and each call<br/>
   /// JAStudio makes to it fails, changing nothing. What it holds stays as it is.
   /// </summary>
   public void Close() => _availability.ItIsRunning(false);

   /// <summary>Anki starts again, with the profile it had open: JAStudio can use what it holds again.</summary>
   public void Start() => _availability.ItIsRunning(true);

   /// <summary>Anki's own sync, with AnkiWeb, starts: until it has finished, JAStudio can't use what Anki holds.</summary>
   public void StartItsOwnSync() => _availability.ItsOwnSyncIsUnderWay(true);

   /// <summary>Anki's own sync, with AnkiWeb, has finished: JAStudio can use what Anki holds again.</summary>
   public void FinishItsOwnSync() => _availability.ItsOwnSyncIsUnderWay(false);

   /// <summary>
   /// Another Anki profile opens, whose collection holds no study-notes: Anki no longer has the collection JAStudio works with open, so JAStudio<br/>
   /// can't use what Anki holds until it works with the one Anki has open (<see cref="SRSAvailability.WorkWithTheCollectionItHasOpen"/>).
   /// </summary>
   public void OpenAnotherProfileWhoseCollectionHoldsNoStudyNotes()
   {
      _monitor.Locked(() => _studyNotesByAnkiNoteId.Clear());
      _availability.ItOpenedAnotherCollection();
   }

   public IReadOnlyList<StudyNoteInTheSRS> ReadAll() => WhileItCanBeUsed(() => _studyNotesByAnkiNoteId.Values.Select(it => it.AsReadFromAnki()).ToList());

   public void Write(JPNote note) => WhileItCanBeUsed(() => TheStudyNoteOf(note.Id).Fields = note.StudyNoteFields());

   /// <summary>Changes nothing: a study-note here has no cards but those specifications suspended (<see cref="SuspendTheCard"/>).</summary>
   public void SuspendAllCardsForNote(EntityId noteId) => WhileItCanBeUsed(() => {});

   /// <summary>Changes nothing: a study-note here has no cards but those specifications suspended (<see cref="SuspendTheCard"/>).</summary>
   public void UnsuspendAllCardsForNote(EntityId noteId) => WhileItCanBeUsed(() => {});

   public void DeleteTheStudyNoteOf(EntityId noteId) => WhileItCanBeUsed(() =>
   {
      if(TheStudyNoteOrNoneOf(noteId) is {} studyNote) _studyNotesByAnkiNoteId.Remove(studyNote.AnkiNoteId);
   });

   /// <summary>
   /// Gives <paramref name="note"/>, a note in the collection, a study-note in Anki, as a person choosing to study it will, with the fields JAStudio<br/>
   /// writes for the note now: registers a new Anki note id for it, as a read of the study-notes would, so that the note has its study-note at once.<br/>
   /// Creating a note gives it none (Magnus, 2026-11-13).
   /// </summary>
   public void GiveAStudyNoteTo(JPNote note)
   {
      var ankiNoteId = AddAStudyNote(note.Id, note.StudyNoteFields());
      note.Services.StudyNoteIds.Register(ankiNoteId, note.Id);
   }

   /// <summary>
   /// Adds an Anki note of one of JAStudio's note types, with <paramref name="fields"/>, that holds no corpus note's id, which no study-note JAStudio<br/>
   /// wrote does: as a note added in Anki itself, or one whose fields were damaged.
   /// </summary>
   /// <returns>The id of the Anki note.</returns>
   public long AddAStudyNoteThatHoldsNoCorpusNoteId(IReadOnlyDictionary<string, string> fields) => AddAStudyNote(corpusNoteId: null, fields);

   /// <summary>
   /// Gives <paramref name="note"/>'s study-note the tags <paramref name="tagsInAnki"/>, in place of those it had, as the student tagging it in Anki does.<br/>
   /// The note shows them as its Anki tags once the collection loads again.
   /// </summary>
   public void Tag(JPNote note, params string[] tagsInAnki) => _monitor.Locked(() => TheStudyNoteOf(note.Id).Tags = tagsInAnki);

   /// <summary>
   /// Suspends the card of <paramref name="cardType"/>, such as <see cref="CardTypes.Reading"/>, of <paramref name="note"/>'s study-note, as the student<br/>
   /// suspending it in Anki does. The note shows it once the collection loads, or reads the study-notes from Anki, again.
   /// </summary>
   public void SuspendTheCard(JPNote note, string cardType) => _monitor.Locked(() => TheStudyNoteOf(note.Id).SuspendTheCard(cardType, NoteTypeNameOf(note)));

   /// <summary>
   /// Gives the field <paramref name="field"/> of <paramref name="note"/>'s study-note the value <paramref name="valueInAnki"/>, as a change made in<br/>
   /// Anki does, and as a study-note JAStudio hasn't written since it changed the note has it.
   /// </summary>
   public void ChangeTheFieldOfTheStudyNoteOf(JPNote note, string field, string valueInAnki) => _monitor.Locked(() =>
   {
      var studyNote = TheStudyNoteOf(note.Id);
      studyNote.Fields = new Dictionary<string, string>(studyNote.Fields) { [field] = valueInAnki };
   });

   /// <summary>
   /// Deletes <paramref name="note"/>'s study-note, as the student deleting it in Anki on another device, and then syncing, does: nothing tells JAStudio.<br/>
   /// The note shows it once the collection loads, or reads the study-notes from Anki, again.
   /// </summary>
   public void DeleteTheStudyNoteOf(JPNote note) => _monitor.Locked(() => _studyNotesByAnkiNoteId.Remove(TheStudyNoteOf(note.Id).AnkiNoteId));

   /// <summary>The tags <paramref name="note"/>'s study-note has, as Anki names them, such as <c>marked</c>, in alphabetical order.</summary>
   public IReadOnlyList<string> TagsOf(JPNote note) => _monitor.Locked(() => TheStudyNoteOf(note.Id).Tags.Order(StringComparer.OrdinalIgnoreCase).ToList());

   /// <summary>The fields <paramref name="note"/>'s study-note has, by their names in Anki.</summary>
   public IReadOnlyDictionary<string, string> FieldsOfTheStudyNoteOf(JPNote note) => _monitor.Locked(() => TheStudyNoteOf(note.Id).Fields);

   public void AddTheTagToTheStudyNotesOf(IReadOnlyCollection<EntityId> notes, string tagInTheSRS) => WhileItCanBeUsed(() =>
      ChangeTheTagsOf(notes.Select(TheStudyNoteOf), tags => tags.Contains(tagInTheSRS, StringComparer.OrdinalIgnoreCase) ? tags : [..tags, tagInTheSRS]));

   public void RemoveTheTagFromTheStudyNotesOf(IReadOnlyCollection<EntityId> notes, string tagInTheSRS) => WhileItCanBeUsed(() =>
      ChangeTheTagsOf(notes.Select(TheStudyNoteOf), tags => [..tags.Where(it => !it.EqualsOrdinalIgnoreCase(tagInTheSRS))]));

   public void RenameTheBranchOnEveryNoteInTheSRS(string pathInTheSRS, string renamedPathInTheSRS) => WhileItCanBeUsed(() =>
   {
      var branch = new TagBranch(pathInTheSRS);
      var renamed = new TagBranch(renamedPathInTheSRS);
      ChangeTheTagsOf(_studyNotesByAnkiNoteId.Values, tags => [..tags.Select(it => branch.Contains(it) ? branch.TheNameRenamedTo(renamed, it) : it).Distinct(StringComparer.OrdinalIgnoreCase)]);
   });

   public void DeleteTheBranchFromEveryNoteInTheSRS(string pathInTheSRS) => WhileItCanBeUsed(() =>
      ChangeTheTagsOf(_studyNotesByAnkiNoteId.Values, tags => [..tags.Where(it => !new TagBranch(pathInTheSRS).Contains(it))]));

   public int NumberOfNotesInTheSRSWithATagIn(string pathInTheSRS) => WhileItCanBeUsed(() => _studyNotesByAnkiNoteId.Values.Count(it => it.Tags.Any(new TagBranch(pathInTheSRS).Contains)));

   public void AddTheFilesItLacks(IReadOnlyCollection<AudioAttachment> files) => WhileItCanBeUsed(() =>
   {
      foreach(var file in files)
         _mediaFilesByName.TryAdd(Path.GetFileName(file.FilePath), File.ReadAllBytes(file.FilePath));
   });

   /// <summary>The media file named <paramref name="fileName"/> that JAStudio gave Anki a copy of (<see cref="AddTheFilesItLacks"/>), or null when it gave it none by that name.</summary>
   public byte[]? MediaFileOrNoneNamed(string fileName) => _monitor.Locked(() => _mediaFilesByName.GetValueOrDefault(fileName));

   /// <summary>Does <paramref name="work"/> while it can be used, as Anki's functions are; otherwise it fails with why, changing nothing.</summary>
   void WhileItCanBeUsed(Action work) => WhileItCanBeUsed(() =>
   {
      work();
      return true;
   });

   /// <inheritdoc cref="WhileItCanBeUsed(Action)"/>
   TResult WhileItCanBeUsed<TResult>(Func<TResult> work) => _monitor.Locked(() =>
   {
      _availability.AssertThatItCanBeUsedNow();
      return work();
   });

   static void ChangeTheTagsOf(IEnumerable<StudyNote> studyNotes, Func<IReadOnlyList<string>, IReadOnlyList<string>> change)
   {
      foreach(var studyNote in studyNotes.ToList())
         studyNote.Tags = change(studyNote.Tags);
   }

   /// <summary>Adds a study-note with <paramref name="fields"/>, of the corpus note with the id <paramref name="corpusNoteId"/> or of none, under a new Anki note id, which it returns.</summary>
   long AddAStudyNote(EntityId? corpusNoteId, IReadOnlyDictionary<string, string> fields) => _monitor.Locked(() =>
   {
      var studyNote = new StudyNote(++_lastAnkiNoteId, corpusNoteId, fields);
      _studyNotesByAnkiNoteId[studyNote.AnkiNoteId] = studyNote;
      return studyNote.AnkiNoteId;
   });

   StudyNote TheStudyNoteOf(EntityId note) => _studyNotesByAnkiNoteId.Values.Single(it => note.Equals(it.CorpusNoteId));

   StudyNote? TheStudyNoteOrNoneOf(EntityId note) => _studyNotesByAnkiNoteId.Values.SingleOrDefault(it => note.Equals(it.CorpusNoteId));

   static string NoteTypeNameOf(JPNote note) => note switch
   {
      VocabNote => NoteTypes.Vocab,
      KanjiNote => NoteTypes.Kanji,
      SentenceNote => NoteTypes.Sentence,
      _ => throw new ArgumentOutOfRangeException(nameof(note), note, "Not a note type with a study-note.")
   };
}
