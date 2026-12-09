using System.Linq;
using System;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Vocabulary;
using static Compze.Must.MustActions;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs;

public class When_synchronizing_vocab_forms : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   public class after_adding_a_form_that_matches_another_vocabs_question : When_synchronizing_vocab_forms
   {
      readonly INoteReference<VocabNote> _vocabAReference;
      /// <remarks>review-naming: Vocab was _vocabA (Claude, 2026-12-09): the specifications call it this vocab, and the other one the other vocab.</remarks>
      VocabNote Vocab => _vocabAReference.Current;
      readonly INoteReference<VocabNote> _vocabBReference;
      /// <remarks>review-naming: OtherVocab was _vocabB (Claude, 2026-12-09): the specifications call it the other vocab.</remarks>
      VocabNote OtherVocab => _vocabBReference.Current;

      public after_adding_a_form_that_matches_another_vocabs_question()
      {
         _vocabAReference = CreateVocab("食べる", "to eat", "たべる").Reference();
         _vocabBReference = CreateVocab("食う", "to eat (casual)", "くう").Reference();
         Vocab.Edit(it => it.Forms.Add("食う"));
      }

      [XF] public void the_other_vocab_gains_this_vocabs_question_as_a_form() =>
         OtherVocab.Forms.EnteredFormsSet().Must().Contain("食べる");

      public class after_removing_it : after_adding_a_form_that_matches_another_vocabs_question
      {
         public after_removing_it() => Vocab.Edit(it => it.Forms.Remove("食う"));

         [XF] public void the_other_vocab_no_longer_has_this_vocabs_question_as_a_form() =>
            OtherVocab.Forms.EnteredFormsSet().Must().Satisfy(it => !it.Contains("食べる"));
      }
   }

   /// <summary>食べる has the form 食う, and 食う the form 食べる, each set as the vocab's whole list of forms, which mirrors nothing.</summary>
   public class after_removing_a_form_that_is_another_vocabs_question_whose_forms_have_this_vocabs_question : When_synchronizing_vocab_forms
   {
      readonly INoteReference<VocabNote> _vocabBReference;

      public after_removing_a_form_that_is_another_vocabs_question_whose_forms_have_this_vocabs_question()
      {
         var vocabAReference = CreateVocab("食べる", "to eat", "たべる").Reference();
         _vocabBReference = CreateVocab("食う", "to eat (casual)", "くう").Reference();
         vocabAReference.Current.Edit(it => it.Forms.SetEnteredForms([EnteredForm.NotOwned("食う")]));
         _vocabBReference.Current.Edit(it => it.Forms.SetEnteredForms([EnteredForm.NotOwned("食べる"), EnteredForm.NotOwned("食らう")]));
         vocabAReference.Current.Edit(it => it.Forms.Remove("食う"));
      }

      [XF] public void the_other_vocab_has_only_its_other_form_left() => _vocabBReference.Current.Forms.EnteredFormsList().Must().SequenceEqual(["食らう"]);
   }

   public class after_adding_a_form_that_matches_another_vocabs_question_in_a_unit_of_work_that_then_fails : When_synchronizing_vocab_forms
   {
      readonly INoteReference<VocabNote> _vocabAReference;
      readonly INoteReference<VocabNote> _vocabBReference;

      public after_adding_a_form_that_matches_another_vocabs_question_in_a_unit_of_work_that_then_fails()
      {
         _vocabAReference = CreateVocab("食べる", "to eat", "たべる").Reference();
         _vocabBReference = CreateVocab("食う", "to eat (casual)", "くう").Reference();
         Invoking(() => GetService<JPCollection>().InAUnitOfWork(unitOfWork =>
                 {
                    unitOfWork.ForUpdate(_vocabAReference.Current).Forms.Add("食う");
                    throw new InvalidOperationException("The unit of work fails.");
                 }))
           .Must().Throw<InvalidOperationException>();
      }

      [XF] public void neither_vocab_has_a_new_form() =>
         new { 食べる = _vocabAReference.Current.Forms.EnteredFormsList().ToArray(), 食う = _vocabBReference.Current.Forms.EnteredFormsList().ToArray() }
           .Must().DeepEqual(new { 食べる = Array.Empty<string>(), 食う = Array.Empty<string>() });
   }

   public class given_a_vocab_with_an_owned_and_a_not_owned_entered_form : When_synchronizing_vocab_forms
   {
      readonly INoteReference<VocabNote> _vocabReference;
      VocabNote Vocab => _vocabReference.Current;

      public given_a_vocab_with_an_owned_and_a_not_owned_entered_form()
      {
         _vocabReference = CreateVocab("走る", "to run", "はしる").Reference();
         Vocab.Edit(it => it.Forms.SetEnteredForms([EnteredForm.Owned("駆ける"), EnteredForm.NotOwned("ダッシュする")]));
      }

      [XF] public void the_owned_entered_form_is_an_owned_form() => Vocab.Forms.IsOwnedForm("駆ける").Must().BeTrue();
      [XF] public void the_question_is_always_owned() => Vocab.Forms.IsOwnedForm("走る").Must().BeTrue();
      [XF] public void the_not_owned_entered_form_is_not_an_owned_form() => Vocab.Forms.IsOwnedForm("ダッシュする").Must().BeFalse();
   }

   public class given_a_newly_created_vocab : When_synchronizing_vocab_forms
   {
      readonly INoteReference<VocabNote> _vocabReference;
      VocabNote Vocab => _vocabReference.Current;

      public given_a_newly_created_vocab() => _vocabReference = CreateVocab("本", "book", "ほん").Reference();

      [XF] public void the_question_is_included_in_owned_forms() => Vocab.Forms.OwnedForms().Must().Contain("本");
   }

   public class given_a_vocab_with_forms_pointing_to_other_vocabs : When_synchronizing_vocab_forms
   {
      readonly INoteReference<VocabNote> _vocab1Reference;
      /// <remarks>review-naming: Vocab was _vocab1 (Claude, 2026-12-09): the specifications call it the vocab itself.</remarks>
      VocabNote Vocab => _vocab1Reference.Current;
      readonly INoteReference<VocabNote> _vocab2Reference;
      /// <remarks>review-naming: FirstFormVocab was _vocab2 (Claude, 2026-12-09): the specifications call it the first form vocab.</remarks>
      VocabNote FirstFormVocab => _vocab2Reference.Current;
      readonly INoteReference<VocabNote> _vocab3Reference;
      /// <remarks>review-naming: SecondFormVocab was _vocab3 (Claude, 2026-12-09): the specifications call it the second form vocab.</remarks>
      VocabNote SecondFormVocab => _vocab3Reference.Current;

      public given_a_vocab_with_forms_pointing_to_other_vocabs()
      {
         _vocab1Reference = CreateVocab("食べる", "to eat", "たべる").Reference();
         _vocab2Reference = CreateVocab("食う", "to eat (casual)", "くう").Reference();
         _vocab3Reference = CreateVocab("召し上がる", "to eat (honorific)", "めしあがる").Reference();
         Vocab.Edit(it => it.Forms.SetEnteredForms([EnteredForm.NotOwned("食う"), EnteredForm.NotOwned("召し上がる")]));
      }

      [XF] public void VocabForQuestionAndEnteredForms_includes_the_first_form_vocab() =>
         Vocab.Forms.VocabForQuestionAndEnteredForms().Must().Contain(FirstFormVocab);

      [XF] public void VocabForQuestionAndEnteredForms_includes_the_second_form_vocab() =>
         Vocab.Forms.VocabForQuestionAndEnteredForms().Must().Contain(SecondFormVocab);

      [XF] public void VocabForQuestionAndEnteredForms_includes_the_vocab_itself() =>
         Vocab.Forms.VocabForQuestionAndEnteredForms().Must().Contain(Vocab);
   }
}
