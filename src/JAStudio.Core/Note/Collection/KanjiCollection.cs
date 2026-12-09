using System.Collections.Generic;
using System.Linq;
using Compze.Abstractions;
using Compze.DependencyInjection.Abstractions;
using JAStudio.Core.LanguageServices;
using JAStudio.Core.Note.Vocabulary;

namespace JAStudio.Core.Note.Collection;

#pragma warning disable CA1711 // "Collection" is the domain's word here: JAStudio's collection of notes, as Anki has its own, not a .NET collection (Magnus, 2026-12-09).
public class KanjiCollection
#pragma warning restore CA1711
{
   readonly StoredNotes<KanjiNote> _notes;
   readonly NoteIndex<KanjiNote, KanjiIndexes.Question> _byQuestion;
   readonly NoteIndex<KanjiNote, KanjiIndexes.Radical> _byRadical;
   readonly NoteIndex<KanjiNote, KanjiIndexes.Reading> _byReading;

   internal KanjiCollection(IRootResolver resolver)
   {
      _notes = new StoredNotes<KanjiNote>(resolver);
      _byQuestion = _notes.IndexBy<KanjiIndexes.Question>();
      _byRadical = _notes.IndexBy<KanjiIndexes.Radical>();
      _byReading = _notes.IndexBy<KanjiIndexes.Reading>();
   }

   public IReadOnlyList<KanjiNote> All() => _notes.All();

   public KanjiNote? WithIdOrNone(EntityId noteId) => _notes.WithIdOrNone(noteId);

   public IReadOnlyList<KanjiNote> WithAnyKanjiIn(IEnumerable<string> kanjiList) => [.. kanjiList.SelectMany(kanji => _byQuestion.NotesWith(new(kanji)))];

   public KanjiNote? WithKanji(string kanji)
   {
      var results = _byQuestion.NotesWith(new(kanji));
      return results.Count == 1 ? results[0] : null;
   }

   public IReadOnlyList<KanjiNote> WithRadical(string radical) => _byRadical.NotesWith(new(radical));

   /// <summary>Renames the word-reference <paramref name="oldName"/> to <paramref name="newName"/> in every kanji's primary vocab, after the vocab that had the one name got the other.</summary>
   /// <remarks>Gets for update only the kanji that have <paramref name="oldName"/> as a primary vocab, rather than copying and locking every kanji.</remarks>
   internal void RenameThePrimaryVocab(WordReference oldName, WordReference newName)
   {
      foreach(var kanji in All().Where(it => it.PrimaryVocab.Contains(oldName)))
         kanji.Edit(it => it.PrimaryVocab.Rename(oldName, newName));
   }

   public HashSet<KanjiNote> WithReading(string reading)
   {
      var hiraganaReading = KanaUtils.AnythingToHiragana(reading);
      return _byReading.NotesWith(new(hiraganaReading)).ToHashSet();
   }
}
