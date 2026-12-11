using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Mcp.Tools.Editing.Commands;
using JAStudio.Mcp.Tools.Notes;
using ModelContextProtocol.Protocol;

// ReSharper disable InconsistentNaming

namespace JAStudio.Mcp.Specifications.Tools.Editing;

/// <summary>The vocab 勉強, with the reading べんきょう and the answer "study".</summary>
public class When_running_a_command_on_a_note : McpServerSpecification
{
   protected INoteReference<VocabNote> VocabReference { get; }
   protected VocabNote Vocab => VocabReference.Current;

   public When_running_a_command_on_a_note() => VocabReference = CreateVocab("勉強", "study", "べんきょう").Reference();

   protected CallToolResult Run(JPNote note, string command, string? text = null) =>
      CallTool("run_a_command_on_a_note", new Dictionary<string, object?> { ["noteId"] = note.Id.ToString(), ["command"] = command, ["text"] = text });

   /// <summary>Each change <paramref name="run"/> reports, as <c>field: before -> after</c>, the values in JSON.</summary>
   protected static string[] ChangesReportedBy(NoteCommandRun run) =>
      [.. run.Changes.Select(it => $"{it.Field}: {it.Before?.ToJsonString() ?? "null"} -> {it.After?.ToJsonString() ?? "null"}")];

   protected VocabNote TheVocabWithTheQuestion(string question) => GetService<JPCollection>().Vocab.WithQuestion(question).Single();

   /// <summary>Its answer is the source's, "To study, Learning", the corpus having none of its own.</summary>
   public class accepting_the_meaning_of_a_vocab : When_running_a_command_on_a_note
   {
      readonly NoteCommandRun _run;

      public accepting_the_meaning_of_a_vocab()
      {
         Vocab.Edit(it =>
         {
            it.SetCorpusAnswer("");
            it.SourceData.SetAnswer("To study, Learning");
         });
         _run = ResultOf<NoteCommandRun>(Run(Vocab, "acceptMeaning"));
      }

      [XF] public void the_vocab_has_the_sources_answer_as_its_own_written_as_the_corpus_writes_answers() => Vocab.CorpusAnswer.Must().Be("to-study/learning");
      [XF] public void the_run_reports_the_answer_changed() => _run.Changes.Single().Field.Must().Be("CorpusAnswer");
      [XF] public void the_run_reports_no_vocab_created() => _run.VocabCreated.Must().BeEmpty();
   }

   public class accepting_the_meaning_of_a_vocab_with_an_answer_of_its_own : When_running_a_command_on_a_note
   {
      readonly CallToolResult _result;

      public accepting_the_meaning_of_a_vocab_with_an_answer_of_its_own() => _result = Run(Vocab, "acceptMeaning");

      [XF] public void the_tool_call_fails() => _result.IsError.Must().Be(true);
      [XF] public void the_error_says_the_vocab_has_an_answer_of_its_own() => TextOf(_result).Must().Contain("has an answer of its own already");
      [XF] public void the_answer_is_unchanged() => Vocab.CorpusAnswer.Must().Be("study");
   }

   public class creating_the_suru_verb_of_a_vocab : When_running_a_command_on_a_note
   {
      readonly NoteCommandRun _run;

      public creating_the_suru_verb_of_a_vocab() => _run = ResultOf<NoteCommandRun>(Run(Vocab, "createSuruVerb"));

      [XF] public void the_run_reports_the_vocab_created() => _run.VocabCreated.Must().SequenceEqual([NoteSummary.Of(TheVocabWithTheQuestion("勉強する"))]);
      [XF] public void the_vocab_created_is_in_the_collection_with_the_reading_suffixed_too() => TheVocabWithTheQuestion("勉強する").Readings.Must().SequenceEqual(["べんきょうする"]);
      [XF] public void the_run_reports_no_change_to_the_vocab_it_was_created_from() => _run.Changes.Must().BeEmpty();
   }

   public class suffixing_a_text_onto_a_vocab : When_running_a_command_on_a_note
   {
      public suffixing_a_text_onto_a_vocab() => ResultOf<NoteCommandRun>(Run(Vocab, "suffixOntoDictionaryForm", "中"));

      [XF] public void a_vocab_with_the_text_suffixed_onto_the_question_and_the_reading_is_created() => TheVocabWithTheQuestion("勉強中").Readings.Must().SequenceEqual(["べんきょう中"]);
   }

   public class suffixing_onto_a_vocab_without_giving_a_text : When_running_a_command_on_a_note
   {
      readonly CallToolResult _result;

      public suffixing_onto_a_vocab_without_giving_a_text() => _result = Run(Vocab, "suffixOntoDictionaryForm");

      [XF] public void the_tool_call_fails() => _result.IsError.Must().Be(true);
      [XF] public void the_error_says_what_text_the_command_takes() => TextOf(_result).Must().Contain("takes a text: the text to suffix onto the vocab");
   }

   public class naming_a_command_a_vocab_does_not_have : When_running_a_command_on_a_note
   {
      readonly CallToolResult _result;

      public naming_a_command_a_vocab_does_not_have() => _result = Run(Vocab, "createPastTense");

      [XF] public void the_tool_call_fails() => _result.IsError.Must().Be(true);
      [XF] public void the_error_names_the_unknown_command() => TextOf(_result).Must().Contain("A vocab has no command named 'createPastTense'");
      [XF] public void the_error_lists_the_commands_of_a_vocab() => TextOf(_result).Must().Contain("\"createTaForm\"");
   }

   /// <summary>The sentence 会いに行った.</summary>
   public class splitting_a_word_of_a_sentence_with_a_word_break_tag : When_running_a_command_on_a_note
   {
      readonly NoteCommandRun _run;

      public splitting_a_word_of_a_sentence_with_a_word_break_tag() => _run = ResultOf<NoteCommandRun>(Run(CreateSentence("会いに行った"), "splitWithAWordBreakTag", "行った"));

      [XF] public void the_question_has_a_word_break_tag_after_the_words_first_character() =>
         _run.Changes.Single().After.Must().Satisfy(it => JsonNode.DeepEquals(it, JsonValue.Create("会いに行<wbr>った")));
   }

   /// <summary>The sentence 会いに行った, split at 帰った, which its question doesn't hold.</summary>
   public class splitting_a_sentence_at_a_text_its_question_does_not_hold : When_running_a_command_on_a_note
   {
      readonly INoteReference<SentenceNote> _sentenceReference;
      readonly CallToolResult _result;

      public splitting_a_sentence_at_a_text_its_question_does_not_hold()
      {
         _sentenceReference = CreateSentence("会いに行った").Reference();
         _result = Run(_sentenceReference.Current, "splitWithAWordBreakTag", "帰った");
      }

      [XF] public void the_tool_call_fails() => _result.IsError.Must().Be(true);
      [XF] public void the_error_says_the_question_does_not_hold_the_text() => TextOf(_result).Must().Contain("The question doesn't hold '帰った'.");
      [XF] public void the_question_is_unchanged() => _sentenceReference.Current.Question.WithInvisibleSpace().Must().Be("会いに行った");
   }

   /// <summary>The sentence 会いに行った, split at 行, a single character, after which the word-break tag would have nothing to split from.</summary>
   public class splitting_a_sentence_at_a_single_character : When_running_a_command_on_a_note
   {
      readonly CallToolResult _result;

      public splitting_a_sentence_at_a_single_character() => _result = Run(CreateSentence("会いに行った"), "splitWithAWordBreakTag", "行");

      [XF] public void the_tool_call_fails() => _result.IsError.Must().Be(true);
      [XF] public void the_error_says_the_text_needs_two_characters() => TextOf(_result).Must().Contain("'行' has fewer than two characters");
   }

   /// <summary>The sentence 会いに行った, which isn't a parsing case.</summary>
   public class accepting_what_a_sentence_that_is_no_parsing_case_parses_to : When_running_a_command_on_a_note
   {
      readonly CallToolResult _result;

      public accepting_what_a_sentence_that_is_no_parsing_case_parses_to() => _result = Run(CreateSentence("会いに行った"), "acceptWhatItParsesToAsAParsingCase");

      [XF] public void the_tool_call_fails() => _result.IsError.Must().Be(true);
      [XF] public void the_error_says_it_is_no_parsing_case() => TextOf(_result).Must().Contain("It isn't a parsing case.");
   }

   /// <summary>The sentence 会いに行った.</summary>
   public class marking_a_sentence_as_a_parsing_case : When_running_a_command_on_a_note
   {
      readonly INoteReference<SentenceNote> _sentenceReference;
      SentenceNote Sentence => _sentenceReference.Current;
      readonly NoteCommandRun _run;

      public marking_a_sentence_as_a_parsing_case()
      {
         _sentenceReference = CreateSentence("会いに行った").Reference();
         _run = ResultOf<NoteCommandRun>(Run(Sentence, "markAsAParsingCase"));
      }

      [XF] public void the_sentence_is_a_parsing_case() => Sentence.ParsingCase.Must().NotBeNull();
      [XF] public void the_run_reports_that_its_parsing_case_went_from_none_to_one_that_parses_as_expected() =>
         ChangesReportedBy(_run).Must().SequenceEqual(["""ParsingCase: null -> {"outcome":"parsesAsExpected","differences":0}"""]);

      public class and_then_making_it_an_ordinary_sentence_again : marking_a_sentence_as_a_parsing_case
      {
         readonly NoteCommandRun _runMakingItOrdinary;
         public and_then_making_it_an_ordinary_sentence_again() => _runMakingItOrdinary = ResultOf<NoteCommandRun>(Run(Sentence, "stopBeingAParsingCase"));

         [XF] public void the_sentence_is_no_parsing_case() => Sentence.ParsingCase.Must().BeNull();
         [XF] public void the_run_reports_that_its_parsing_case_went_to_none() =>
            ChangesReportedBy(_runMakingItOrdinary).Must().SequenceEqual(["""ParsingCase: {"outcome":"parsesAsExpected","differences":0} -> null"""]);
      }
   }
}
