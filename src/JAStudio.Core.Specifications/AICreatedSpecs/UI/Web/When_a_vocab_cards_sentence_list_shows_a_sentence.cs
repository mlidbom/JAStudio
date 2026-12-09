using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Core.UI.Web.Vocab;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs.UI.Web;

/// <summary>
/// A vocab card lists sentences the vocab is matched in, each with the word highlighted as the sentence has it (<see cref="VocabSentenceViewModel.FormatSentence"/>):<br/>
/// the characters the word covers in the sentence, however the form it matched by differs from them, such as the dictionary form of an inflected<br/>
/// word, or the vocab's question shown in place of the form the sentence has.
/// </summary>
public class When_a_vocab_cards_sentence_list_shows_a_sentence : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   protected string TheSentenceAsTheListShowsIt(VocabNote vocab, string sentence) =>
      new VocabSentenceViewModel(vocab.Reference().Current, CreateTestSentence(sentence, "").Reference().Current).FormatSentence();

   static string Highlighted(string word) => $"<span class=\"vocabInContext primaryFormMatch\">{word}</span>";

   public class that_ends_in_the_vocab_cut_short_by_its_inflection : When_a_vocab_cards_sentence_list_shows_a_sentence
   {
      readonly string _shown;
      public that_ends_in_the_vocab_cut_short_by_its_inflection() => _shown = TheSentenceAsTheListShowsIt(CreateVocab("食べる", "to eat", "たべる"), "ええよ　好きなだけ食べ");

      [XF] public void it_highlights_the_word_as_the_sentence_has_it() => _shown.Must().Be($"ええよ　好きなだけ{Highlighted("食べ")}");
   }

   public class that_has_the_vocab_inflected_before_the_sentence_goes_on : When_a_vocab_cards_sentence_list_shows_a_sentence
   {
      readonly string _shown;
      public that_has_the_vocab_inflected_before_the_sentence_goes_on() => _shown = TheSentenceAsTheListShowsIt(CreateVocab("食べる", "to eat", "たべる"), "パンを食べてから寝る");

      [XF] public void it_highlights_the_word_as_the_sentence_has_it_and_nothing_after_it() => _shown.Must().Be($"パンを{Highlighted("食べ")}てから寝る");
   }

   public class whose_vocab_shows_its_question_in_place_of_a_form : When_a_vocab_cards_sentence_list_shows_a_sentence
   {
      protected VocabNote TheVocab { get; }

      public whose_vocab_shows_its_question_in_place_of_a_form()
      {
         TheVocab = CreateVocab("んでください", "please do", ["んでください"], ["でください", "で下さい"]);
         TheVocab.Edit(it => it.MatchingConfiguration.Flags.QuestionOverridesForm.SetTo(true));
      }

      public class that_the_question_ends_with : whose_vocab_shows_its_question_in_place_of_a_form
      {
         readonly string _shown;
         public that_the_question_ends_with() => _shown = TheSentenceAsTheListShowsIt(TheVocab, "本を読んでください");

         [XF] public void it_highlights_the_question_where_the_sentence_has_it() => _shown.Must().Be($"本を読{Highlighted("んでください")}");
      }

      public class that_the_question_does_not_contain : whose_vocab_shows_its_question_in_place_of_a_form
      {
         readonly string _shown;
         public that_the_question_does_not_contain() => _shown = TheSentenceAsTheListShowsIt(TheVocab, "本を読んで下さい");

         [XF] public void it_highlights_the_form_as_the_sentence_has_it() => _shown.Must().Be($"本を読ん{Highlighted("で下さい")}");
      }
   }
}
