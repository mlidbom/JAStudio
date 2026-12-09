using System.Collections.Generic;
using System.Linq;
using Compze.Internals.SystemCE;
using Compze.Teventive;
using Compze.Teventive.Taggregates.BaseClasses;
using JAStudio.Core.LanguageServices.JanomeEx;
using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Tevents;
using JAStudio.Core.Note.Vocabulary.Tevents;
using JAStudio.Core.Storage.Dto;
using JAStudio.Core.Note.Sentences;

namespace JAStudio.Core.Note.Vocabulary;

/// <summary>
/// The compound parts of a <see cref="VocabNote"/>: the words the vocab is built from.<br/>
/// The <see cref="Primary"/> parts are the vocab split into words, in order, and are what's shown when showing what the vocab is built from.<br/>
/// The <see cref="Alternative"/> parts are words from other ways of understanding the vocab, such as <c>くれる</c> for <c>くれよ</c>,<br/>
/// which is also <c>くれ</c> followed by <c>よ</c>.<br/>
/// Each part is a <see cref="WordReference"/>: the word, with a disambiguation when the vocab it's part of has to be told apart, as <c>出す:masu</c> in <c>見出す</c>.
/// </summary>
/// <remarks>A component of its vocab, whose parts publish tevents of their own, <see cref="IVocabTevent.CompoundParts"/>, which its appliers apply.</remarks>
public class VocabNoteCompoundParts : TeventiveComponent<VocabNote, INoteTevent, NoteTevent, VocabNoteCompoundParts, IVocabTevent.CompoundParts, VocabTevent.CompoundParts>
{
   static readonly TeventRouting<VocabNoteCompoundParts, IVocabTevent.CompoundParts> Appliers = DeclareAppliers(it => it
     .For<IVocabTevent.CompoundParts.PropertyUpdated.Primary>(static (compoundParts, tevent) => compoundParts._primary = tevent.Primary)
     .For<IVocabTevent.CompoundParts.PropertyUpdated.EnteredAlternatives>(static (compoundParts, tevent) => compoundParts._enteredAlternatives = tevent.EnteredAlternatives));

   protected override TeventRouting TeventAppliers => Appliers;

   IReadOnlyList<WordReference> _primary;
   IReadOnlySet<WordReference> _enteredAlternatives;

   public VocabNoteCompoundParts(VocabNote vocab, VocabDto? data) : base(vocab)
   {
      Vocab = vocab;
      _primary = data != null ? [.. data.CompoundParts.Primary.Select(WordReference.FromDto)] : [];
      _enteredAlternatives = data != null ? data.CompoundParts.Alternative.Select(WordReference.FromDto).ToHashSet() : [];
   }

   VocabNote Vocab { get; }

   JPCollection Collection => Vocab.Collection;

   /// <summary>The vocab split into the words it's built from, in order. A word can occur more than once, as in <c>どいつもこいつも</c>.</summary>
   public IReadOnlyList<WordReference> Primary() => [.. _primary];

   /// <summary>
   /// The words from other ways of understanding the vocab: a set, in a fixed order.<br/>
   /// A word that's also a <see cref="Primary"/> part is never one of them, since it would add nothing.
   /// </summary>
   /// <remarks>
   /// That rule is applied here rather than when the alternatives are set, so that typing the primary parts in the editor can't drop an alternative<br/>
   /// part on the way: typing <c>よう</c> passes through <c>よ</c>.
   /// </remarks>
   public IReadOnlyList<WordReference> Alternative() => [.. WordReference.InAFixedOrder(_enteredAlternatives.Except(_primary))];

   /// <summary>
   /// The alternative parts as entered, in the fixed order, those that are also <see cref="Primary"/> parts included: what the vocab stores, so that<br/>
   /// a copy of it, as each edit makes, keeps a part that stops being a primary part as an alternative one.
   /// </summary>
   internal List<WordReference> EnteredAlternatives() => [.. WordReference.InAFixedOrder(_enteredAlternatives.Distinct())];

   /// <summary>Every compound part: the <see cref="Primary"/> parts, followed by the <see cref="Alternative"/> ones.</summary>
   public IReadOnlyList<WordReference> All() => [.. _primary, .. Alternative()];

   /// <summary>
   /// Whether the last of the <see cref="Primary"/> parts is one of <paramref name="words"/>, without a disambiguation (<see cref="WordReference.IsAPlainWordAmong"/>),<br/>
   /// as <c>られる</c> ends a passive verb.
   /// </summary>
   public bool LastPrimaryPartIsAPlainWordAmong(IReadOnlySet<string> words) => _primary.Count > 0 && _primary[^1].IsAPlainWordAmong(words);

   /// <summary>Replaces the <see cref="Primary"/> parts with <paramref name="parts"/>, in their order.</summary>
   public void SetPrimary(IEnumerable<WordReference> parts) => Vocab.PublishIfTheListChanged(_primary, [.. parts], static it => new VocabTevent.CompoundParts.PrimaryUpdated(it));

   /// <summary>Replaces the <see cref="Alternative"/> parts with <paramref name="parts"/>.</summary>
   public void SetAlternative(IEnumerable<WordReference> parts) =>
      Vocab.PublishIfTheSetChanged(_enteredAlternatives, parts.ToHashSet(), static it => new VocabTevent.CompoundParts.EnteredAlternativesUpdated(it));

   /// <summary>Replaces <paramref name="oldName"/>, the old name of a vocab that was renamed, with its new name, <paramref name="newName"/>, wherever it's a part.</summary>
   internal void Rename(WordReference oldName, WordReference newName)
   {
      if(!HasEnteredThePart(oldName)) return;

      SetPrimary(_primary.Select(Renamed));
      SetAlternative(_enteredAlternatives.Select(Renamed));
      return;

      WordReference Renamed(WordReference part) => part == oldName ? newName : part;
   }

   /// <summary>
   /// Whether <paramref name="part"/> is one of the parts entered, primary or alternative, counting an alternative part that's also a primary one,<br/>
   /// which <see cref="Alternative"/> leaves out.
   /// </summary>
   internal bool HasEnteredThePart(WordReference part) => _primary.Contains(part) || _enteredAlternatives.Contains(part);

   /// <summary>The vocab notes the primary compound parts refer to, in the order of the parts.</summary>
   public IReadOnlyList<VocabNote> PrimaryPartsNotes() =>
   [
      .. Primary()
        .SelectMany(NotesThePartRefersTo)
   ];

   /// <summary>
   /// Whether any compound part, alternative ones included, refers to <paramref name="vocab"/>.<br/>
   /// Uses the same lookup as <see cref="PrimaryPartsNotes"/> to decide which vocab notes a part refers to,<br/>
   /// so going from a compound to its parts and back again always agrees.
   /// </summary>
   public bool AnyPartRefersTo(VocabNote vocab) => All().Any(part => NotesThePartRefersTo(part).Contains(vocab));

   /// <summary>
   /// Whether any compound part, alternative ones included, names <paramref name="vocab"/> exactly (<see cref="VocabNoteQuestion.Reference"/>),<br/>
   /// rather than referring to it through one of its other forms.
   /// </summary>
   public bool AnyPartNamesExactly(VocabNote vocab) => All().Any(vocab.Question.IsNamedBy);

   IReadOnlyList<VocabNote> NotesThePartRefersTo(WordReference part) => Collection.Vocab.ReferredToBy(part);

   /// <summary>
   /// Replaces the <see cref="Primary"/> parts with the words the vocab's question splits into, creating a vocab from the dictionary for each word<br/>
   /// that has none. The <see cref="Alternative"/> parts are kept.
   /// </summary>
   public void AutoGenerate()
   {
      var words = TheWordsParsingTheQuestionFinds();
      if(words.Count <= 1)
         words = TheLongestWordsWithinTheQuestion();

      foreach(var wordWithoutAVocab in words.Where(it => !Collection.Vocab.IsWord(it)).ToList())
         Vocab.Services.VocabNoteFactory.CreateWithDictionary(wordWithoutAVocab);

      SetPrimary(words.Select(it => new WordReference(it)));
   }

   /// <summary>The words parsing the vocab's question as a sentence finds, in order: the vocab itself, by any of its forms, is excluded from the matches.</summary>
   List<string> TheWordsParsingTheQuestionFinds()
   {
      var theVocabsForms = Vocab.Forms.MatchedFormsSet();
      var excludingTheVocabItself = SentenceConfiguration.FromIncorrectMatches([.. theVocabsForms.Select(WordExclusion.Global)]);
      var analysisServices = new AnalysisServices(Vocab.Services.Collection.Vocab, Vocab.Services.DictLookup, Vocab.Services.Settings);
      var analysis = new TextAnalysis(analysisServices, Vocab.GetQuestion(), excludingTheVocabItself);
      return [.. analysis.DisplayWordVariants.Select(it => it.Form).Where(it => !theVocabsForms.Contains(it))];
   }

   /// <summary>
   /// The words of the dictionary or the corpus within the vocab's question, other than the whole question, leaving out each one that's part of another:<br/>
   /// what's left when parsing the question finds no more than one word.
   /// </summary>
   List<string> TheLongestWordsWithinTheQuestion()
   {
      var question = Vocab.GetQuestion();
      var wordsWithin = EveryPartOf(question).Where(it => Vocab.Services.DictLookup.IsDictionaryOrCollectionWord(it)).ToList();
      return [.. wordsWithin.Where(word => !wordsWithin.Any(longer => longer != word && longer.ContainsOrdinal(word)))];

      static IEnumerable<string> EveryPartOf(string text) =>
         Enumerable.Range(0, text.Length)
                   .SelectMany(start => Enumerable.Range(start + 1, text.Length - start).Select(end => text[start..end]))
                   .Where(it => it != text);
   }

   public override string ToString() => string.Join(", ", All().Select(it => it.DisambiguationName));
}
