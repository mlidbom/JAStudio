using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Compze.Contracts;
using Compze.Internals.SystemCE;
using Compze.Threading;
using Compze.Tessaging.TessageBus;
using Compze.Teventive;
using Compze.Teventive.Taggregates.BaseClasses;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Tevents;
using JAStudio.Core.Note.Vocabulary.Tevents;
using JAStudio.Core.Storage.Dto;

namespace JAStudio.Core.Note.Vocabulary;

/// <summary>
/// The forms of a <see cref="VocabNote"/>: the texts that, when found in a sentence, are this vocab.<br/>
/// The vocab's question is always one of them, and always owned. The others are its <see cref="EnteredForm"/>s, each owned or not.<br/>
/// The matched forms are the question and the entered forms plus everything they expand to.
/// </summary>
/// <remarks>
/// The question is not stored among the entered forms. It's a form by definition, so a stored copy would only be a second place<br/>
/// that must be kept in step with it. Files written before this was so have the question among their forms; it's dropped when they're loaded.
/// </remarks>
/// <remarks>
/// The matched forms differ from the question and the entered forms only for a vocab that requires the dictionary form start,<br/>
/// where a form starting with the <see cref="DictionaryFormEndingPlaceholder"/> expands to one matched form per dictionary form ending.<br/>
/// Showing, editing, storing and copying forms uses the entered forms; looking forms up in text uses the matched forms.
/// </remarks>
/// <remarks>
/// A component of its vocab: every change to the entered forms publishes the whole new list, <see cref="IVocabTevent.Forms.PropertyUpdated.EnteredForms"/>,<br/>
/// which its applier applies. Adding a form and removing one also say which form (<see cref="IVocabTevent.Forms.PropertyUpdated.EnteredForms.Added"/>,<br/>
/// <see cref="IVocabTevent.Forms.PropertyUpdated.EnteredForms.Removed"/>), which mirrors the change in other vocab (<see cref="MirrorTheFormsThrough"/>).
/// </remarks>
public class VocabNoteForms : TeventiveComponent<VocabNote, INoteTevent, NoteTevent, VocabNoteForms, IVocabTevent.Forms, VocabTevent.Forms>
{
   static readonly TeventRouting<VocabNoteForms, IVocabTevent.Forms> Appliers = DeclareAppliers(it => it
     .For<IVocabTevent.Forms.PropertyUpdated.EnteredForms>(static (forms, tevent) => forms.Apply(tevent.EnteredForms)));

   protected override TeventRouting TeventAppliers => Appliers;

   readonly VocabNote _vocab;
   IReadOnlyList<EnteredForm> _enteredForms;
   LazyCE<List<string>> _enteredFormsList;
   LazyCE<HashSet<string>> _enteredFormsSet;
   LazyCE<List<string>> _questionAndEnteredFormsList;
   LazyCE<List<string>> _matchedFormsList;
   LazyCE<HashSet<string>> _matchedFormsSet;
   LazyCE<HashSet<string>> _ownedForms;

   /// <param name="vocab">The vocab they're the forms of, whose question is always one of them.</param>
   /// <param name="data">The vocab as the corpus stores it, or null for a new vocab.</param>
   internal VocabNoteForms(VocabNote vocab, VocabDto? data) : base(vocab)
   {
      _vocab = vocab;
      _enteredForms = WithoutTheQuestion(data?.Forms.Select(it => new EnteredForm(it.Text, it.IsOwned)) ?? []);
      InvalidateCaches();
   }

   /// <summary>Replaces every cached value derived from the forms with one computed afresh on first use.</summary>
   [MemberNotNull(nameof(_enteredFormsList), nameof(_enteredFormsSet), nameof(_questionAndEnteredFormsList), nameof(_matchedFormsList), nameof(_matchedFormsSet), nameof(_ownedForms))]
   void InvalidateCaches()
   {
      _enteredFormsList = new LazyCE<List<string>>(() => [.. _enteredForms.Select(it => it.Text)]);
      _enteredFormsSet = new LazyCE<HashSet<string>>(() => [.. _enteredFormsList.Value]);
      _questionAndEnteredFormsList = new LazyCE<List<string>>(() => [_vocab.GetQuestion(), .. _enteredFormsList.Value]);
      _matchedFormsList = new LazyCE<List<string>>(ComputeMatchedForms);
      _matchedFormsSet = new LazyCE<HashSet<string>>(() => [.. _matchedFormsList.Value]);
      _ownedForms = new LazyCE<HashSet<string>>(ComputeOwnedForms);
   }

   List<string> ComputeMatchedForms()
   {
      if(!ExpandsDictionaryFormEndingPlaceholders) return _questionAndEnteredFormsList.Value;

      return
      [
         .. _questionAndEnteredFormsList.Value
                                        .SelectMany(DictionaryFormEndingPlaceholder.FormAndItsExpansions)
                                        .Distinct()
      ];
   }

   /// <summary><paramref name="forms"/> without the question, owned or not: the question is a form by definition, so it's never stored as one.</summary>
   List<EnteredForm> WithoutTheQuestion(IEnumerable<EnteredForm> forms) => [.. forms.Where(form => !IsTheQuestion(form.Text))];

   bool IsTheQuestion(string form) => form == _vocab.GetQuestion();

   bool ExpandsDictionaryFormEndingPlaceholders => _vocab.MatchingConfiguration.RequiresForbids.DictionaryFormStart.IsRequired;

   HashSet<string> ComputeOwnedForms()
   {
      var questionAndOwnedEnteredForms = _enteredForms
                                        .Where(it => it.IsOwned)
                                        .Select(it => it.Text)
                                        .Prepend(_vocab.GetQuestion());

      return ExpandsDictionaryFormEndingPlaceholders
                ? [..questionAndOwnedEnteredForms.SelectMany(DictionaryFormEndingPlaceholder.FormAndItsExpansions)]
                : [..questionAndOwnedEnteredForms];
   }

   /// <summary>Whether <paramref name="form"/> is one of the <see cref="OwnedForms"/>.</summary>
   public bool IsOwnedForm(string form) => _ownedForms.Value.Contains(form);

   /// <summary>
   /// The forms this vocab claims as its own: its question and its owned <see cref="EnteredForm"/>s, plus, for a vocab that requires<br/>
   /// the dictionary form start, what those of them starting with the <see cref="DictionaryFormEndingPlaceholder"/> expand to.
   /// </summary>
   /// <remarks>
   /// Owning a form makes this vocab win over the vocab that match the same text without owning it.<br/>
   /// And when an owning vocab is among the matches for a text, only the vocab matches decide whether the text is a word there:<br/>
   /// the dictionary is not used as a fallback even if none of them is valid.
   /// </remarks>
   public IReadOnlySet<string> OwnedForms() => _ownedForms.Value;

   /// <summary>The texts of the <see cref="EnteredForms"/>: the forms besides the question, owned or not.</summary>
   public IReadOnlyList<string> EnteredFormsList() => _enteredFormsList.Value;

   /// <inheritdoc cref="EnteredFormsList"/>
   public IReadOnlySet<string> EnteredFormsSet() => _enteredFormsSet.Value;

   /// <summary>The forms besides the question, each with whether the vocab owns it.</summary>
   public IReadOnlyList<EnteredForm> EnteredForms() => [.. _enteredForms];

   /// <summary>All the vocab's forms as entered: its question first, then the <see cref="EnteredFormsList"/>.</summary>
   public IReadOnlyList<string> QuestionAndEnteredFormsList() => _questionAndEnteredFormsList.Value;

   /// <summary>
   /// The forms this vocab matches in text: the <see cref="QuestionAndEnteredFormsList"/>, plus, for a vocab that requires the dictionary form start,<br/>
   /// what each of them starting with the <see cref="DictionaryFormEndingPlaceholder"/> expands to.
   /// </summary>
   public IReadOnlyList<string> MatchedFormsList() => _matchedFormsList.Value;

   /// <inheritdoc cref="MatchedFormsList"/>
   public IReadOnlySet<string> MatchedFormsSet() => _matchedFormsSet.Value;

   /// <summary>The <see cref="MatchedFormsList"/> with the vocab prefix/suffix marker removed.</summary>
   public IReadOnlyList<string> MatchedFormsWithoutNoiseCharacters() => [.. MatchedFormsList().Select(StripNoiseCharacters)];

   /// <summary>The vocab notes whose question is one of the <see cref="QuestionAndEnteredFormsList"/>, so this vocab among them.</summary>
   public IReadOnlyList<VocabNote> VocabForQuestionAndEnteredForms()
   {
      return
      [
         .. _questionAndEnteredFormsList.Value
                                        .SelectMany(form => _vocab.Services.Collection.Vocab.WithQuestion(form))
      ];
   }

   /// <summary>The <see cref="VocabForQuestionAndEnteredForms"/>, the ones found in the most sentences first.</summary>
   public IReadOnlyList<VocabNote> VocabForQuestionAndEnteredFormsBySentenceCount()
   {
      return
      [
         .. VocabForQuestionAndEnteredForms()
           .OrderByDescending(vocab => vocab.Sentences.Counts().Total)
      ];
   }

   /// <summary>
   /// The <see cref="MatchedFormsSet"/> except those that are the question of another vocab<br/>
   /// which in turn has this vocab's question among its own matched forms.
   /// </summary>
   /// <remarks>
   /// Computed at each call, from the other vocab as they are then. Kept, it would go stale when another vocab's forms change, and a vocab<br/>
   /// can't keep what it computes from other notes once the notes are kept in Compze's memory image state store, where a committed vocab is never changed.
   /// </remarks>
   internal HashSet<string> NotOwnedByOtherVocab()
   {
      return
      [
         .. MatchedFormsSet()
           .Where(IsNotOwnedByOtherFormNote)
      ];

      bool IsNotOwnedByOtherFormNote(string form)
      {
         return !_vocab.Services.Collection.Vocab.WithQuestion(form)
                       .Any(formOwningVocab =>
                               !Equals(formOwningVocab, _vocab) &&
                               formOwningVocab.Forms.MatchedFormsSet().Contains(_vocab.GetQuestion()));
      }
   }

   static string StripNoiseCharacters(string input) => input.ReplaceOrdinal(Mine.VocabPrefixSuffixMarker, "");

   /// <summary>
   /// Replaces the entered forms with <paramref name="forms"/>, dropping the question, which is a form anyway,<br/>
   /// and every form whose text an earlier one already has.
   /// </summary>
   public void SetEnteredForms(IEnumerable<EnteredForm> forms) => SetTheEnteredForms(WithoutTheQuestion(forms.DistinctBy(it => it.Text)));

   /// <summary>Makes the vocab own its entered form <paramref name="form"/>: see <see cref="OwnedForms"/>.</summary>
   public void Own(string form) => SetOwnership(EnteredForm.Owned(form));

   /// <summary>Makes the vocab stop owning its entered form <paramref name="form"/>, which it then only matches: see <see cref="OwnedForms"/>.</summary>
   public void StopOwning(string form) => SetOwnership(EnteredForm.NotOwned(form));

   void SetOwnership(EnteredForm form)
   {
      List<EnteredForm> enteredForms = [.. _enteredForms];
      var index = enteredForms.FindIndex(it => it.Text == form.Text);
      Contract.Argument.Assert(index >= 0, () => $"{form.Text} isn't one of the entered forms of {_vocab.GetQuestion()}.");
      enteredForms[index] = form;
      SetTheEnteredForms(enteredForms);
   }

   /// <summary>
   /// Called by <see cref="VocabNoteQuestion.SetText"/>, once the vocab is renamed: drops the new question from the entered forms, where it would now be<br/>
   /// a copy.
   /// </summary>
   internal void DropTheQuestionFromTheEnteredForms() => SetTheEnteredForms(WithoutTheQuestion(_enteredForms));

   /// <summary>Discards everything derived from the vocab's question, which is always one of the forms: what a change to it, applied, does.</summary>
   internal void OnQuestionChanged() => InvalidateCaches();

   /// <summary>
   /// Removes <paramref name="remove"/> from the entered forms, and so this vocab's question from the entered forms of every vocab whose question is<br/>
   /// <paramref name="remove"/> (<see cref="MirrorTheFormsThrough"/>). Removing a form the vocab doesn't have changes nothing.
   /// </summary>
   public void Remove(string remove) =>
      _vocab.PublishIfTheListChanged(_enteredForms, [.. _enteredForms.Where(it => it.Text != remove)], enteredForms => new VocabTevent.Forms.EnteredFormRemoved(remove, enteredForms));

   /// <summary>
   /// Adds <paramref name="add"/> to the entered forms, not owned, and so this vocab's question to the entered forms of every vocab whose question is<br/>
   /// <paramref name="add"/> (<see cref="MirrorTheFormsThrough"/>). Adding the question, which is always a form, or a form the vocab has, changes nothing.
   /// </summary>
   public void Add(string add)
   {
      if(IsTheQuestion(add) || EnteredFormsSet().Contains(add)) return;

      _vocab.PublishIfTheListChanged(_enteredForms, [.. _enteredForms, EnteredForm.NotOwned(add)], enteredForms => new VocabTevent.Forms.EnteredFormAdded(add, enteredForms));
   }

   /// <summary>
   /// Declares, through <paramref name="handle"/>, the participation handlers by which a vocab's forms are mirrored, in the unit of work that changed them:<br/>
   /// a form added to a vocab adds the vocab's question to the entered forms of every vocab whose question that form is, and a form removed removes it.
   /// </summary>
   /// <remarks>
   /// The other vocab's change is an <see cref="Add"/> or a <see cref="Remove"/> too, so it is mirrored in turn, which ends at the vocab that has the<br/>
   /// question already, or lacks it. A form is a text, so the vocab whose question it is are every vocab with that text, whatever its disambiguation.
   /// </remarks>
   internal static void MirrorTheFormsThrough(IBestEffortTeventHandlerRegistrar handle) => handle
     .ForTevent(static (IVocabTevent.Forms.PropertyUpdated.EnteredForms.Added it, JPCollection collection) =>
         collection.TheRunningUnitOfWork.NoteThatPublished<VocabNote>(it).Forms.AddTheQuestionToTheFormsOfEachVocabWhoseQuestionIs(it.Form))
     .ForTevent(static (IVocabTevent.Forms.PropertyUpdated.EnteredForms.Removed it, JPCollection collection) =>
         collection.TheRunningUnitOfWork.NoteThatPublished<VocabNote>(it).Forms.RemoveTheQuestionFromTheFormsOfEachVocabWhoseQuestionIs(it.Form));

   void AddTheQuestionToTheFormsOfEachVocabWhoseQuestionIs(string form)
   {
      foreach(var vocab in _vocab.Services.Collection.Vocab.WithQuestion(form).Where(it => !it.Forms.EnteredFormsSet().Contains(_vocab.GetQuestion())))
         vocab.Edit(it => it.Forms.Add(_vocab.GetQuestion()));
   }

   void RemoveTheQuestionFromTheFormsOfEachVocabWhoseQuestionIs(string form)
   {
      foreach(var vocab in _vocab.Services.Collection.Vocab.WithQuestion(form).Where(it => it.Forms.EnteredFormsSet().Contains(_vocab.GetQuestion())))
         vocab.Edit(it => it.Forms.Remove(_vocab.GetQuestion()));
   }

   /// <summary>
   /// Discards everything derived from the vocab's <see cref="VocabNote.MatchingConfiguration"/>.<br/>
   /// The <see cref="MatchedFormsList"/> and the <see cref="OwnedForms"/> depend on whether the vocab requires the dictionary form start.
   /// </summary>
   internal void OnMatchingConfigurationChanged() => InvalidateCaches();

   /// <summary>Makes <paramref name="enteredForms"/> the entered forms: what their tevent's applier does.</summary>
   void Apply(IReadOnlyList<EnteredForm> enteredForms)
   {
      _enteredForms = enteredForms;
      InvalidateCaches();
   }

   void SetTheEnteredForms(IReadOnlyList<EnteredForm> enteredForms) =>
      _vocab.PublishIfTheListChanged(_enteredForms, enteredForms, static it => new VocabTevent.Forms.EnteredFormsUpdated(it));

   public override string ToString() => string.Join(", ", EnteredFormsList());
}
