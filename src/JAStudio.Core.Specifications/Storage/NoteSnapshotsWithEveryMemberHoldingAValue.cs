using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using JAStudio.Core.LanguageServices.Parsing.WordExtraction;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Storage.Dto;

namespace JAStudio.Core.Specifications.Storage;

/// <summary>
/// A snapshot of each class of note, as the corpus stores it, with every member holding a value that isn't its default, those of the DTOs it<br/>
/// nests and of the items of its collections included: what <see cref="A_note_file_an_earlier_build_wrote"/> keeps serialization samples of. A<br/>
/// member a sample holds as null or empty isn't checked when the sample is read back, so a member added to a DTO gets a value here.
/// </summary>
static class NoteSnapshotsWithEveryMemberHoldingAValue
{
   static readonly Guid VocabId = Guid.Parse("7dfc1ecb-1e3c-4ee1-a8df-6b3baaf8662e");
   static readonly Guid AnotherVocabId = Guid.Parse("e9f9b41a-6a88-489e-8528-a119fe90f003");

   public static VocabDto Vocab { get; } = new()
   {
      Id = VocabId,
      Tags = ["source::yomitan"],
      Question = new VocabQuestionDto { Text = "食べる", Disambiguation = "verb" },
      CorpusAnswer = "to eat",
      Explanation = "The everyday verb for eating.",
      ExplanationLong = "Used of people and animals alike.",
      Mnemonic = "Tabby eats.",
      CompoundParts = new VocabCompoundPartsDto { Primary = [AWordReference("食", "kanji")], Alternative = [AWordReference("べる", "ending")] },
      Readings = ["たべる"],
      PartsOfSpeech = ["ichidan verb", "transitive verb"],
      Register = ["archaic"],
      UsuallyWrittenInKana = true,
      Audio = [AnAudioReference("taberu.mp3")],
      Forms = [new EnteredFormDto { Text = "喰べる", IsOwned = true }],
      SentenceCount = 20,
      TechnicalNotes = "Matched by its surface.",
      References = "JMdict",
      Images = [AnImageReference("taberu.jpg")],
      Matching = new VocabMatchingDto
      {
         RequiredOrForbidden = new Dictionary<string, RequiredOrForbiddenDto> { ["yieldLastTokenToOverlappingCompound"] = RequiredOrForbiddenDto.Forbidden },
         Flags = ["questionOverridesForm"],
         Condition = new JsonObject { ["lastToken"] = new JsonObject { ["fact"] = "endOfStatement" } },
         YieldToSurface = ["食べ"]
      },
      RelatedVocab = new VocabRelatedDto
      {
         ErgativeTwins = [AWordReference("食べさせる", "causative")],
         DerivedFrom = AWordReference("食う", "rough"),
         PerfectSynonyms = [AWordReference("食す", "formal")],
         Synonyms = [AWordReference("食う", "rough")],
         Antonyms = [AWordReference("飲む", "drink")],
         ConfusedWith = [AWordReference("食べれる", "potential")],
         SeeAlso = [AWordReference("召し上がる", "honorific")]
      },
      SourceData = new VocabSourceDataDto
      {
         Answer = "to eat",
         Mnemonic = "Tabby eats.",
         ReadingMnemonic = "Ta-be-ru.",
         Audio = [AnAudioReference("taberu-source.mp3")],
         Images = [AnImageReference("taberu-source.jpg")]
      }
   };

   public static KanjiDto Kanji { get; } = new()
   {
      Id = Guid.Parse("8b1ba13f-7583-4610-b105-26a4ddce69c6"),
      Tags = ["source::wani::level::06"],
      Kanji = "食",
      CorpusAnswer = "eat | food",
      Readings = new KanjiReadingsDto
      {
         On = [new KanjiReadingDto { Kana = "しょく", IsPrimary = true }],
         Kun = [new KanjiReadingDto { Kana = "た", IsPrimary = true }],
         Nanori = [new KanjiReadingDto { Kana = "け", IsPrimary = true }]
      },
      Radicals = ["𠆢", "良"],
      PrimaryVocab = [AWordReference("食べる", "verb")],
      References = "WaniKani",
      Mnemonic = "Eat a good meal under a roof.",
      SimilarMeaning = ["飠"],
      ConfusedWith = ["良"],
      Images = [AnImageReference("shoku.jpg")],
      SourceData = new KanjiSourceDataDto
      {
         Answer = "Eat, Meal",
         MeaningMnemonic = "The radical for eat and the kanji for eat are the same.",
         ReadingMnemonic = "Every bite gives you a shock.",
         MeaningInfo = "A second meaning: meal.",
         ReadingInfo = "Keep eating, keep getting shocked."
      }
   };

   public static SentenceDto Sentence { get; } = new()
   {
      Id = Guid.Parse("0001c5c3-558c-4e06-8fe1-cd5708e051c1"),
      Tags = ["source::anime::natsume::s4::11"],
      CorpusQuestion = "これ食べる",
      CorpusAnswer = "Will you eat this?",
      Comments = "Said holding out a snack.",
      Reading = "これたべる",
      Audio = [AnAudioReference("kore-taberu.mp3")],
      Screenshots = [AnImageReference("kore-taberu.jpg")],
      Configuration = new SentenceConfigDto
      {
         HighlightedWords = ["食べる"],
         IncorrectMatches = [new WordExclusionDto { Word = "食べ", Index = 2 }],
         HiddenMatches = [new WordExclusionDto { Word = "る", Index = 4 }]
      },
      ParsingResult = new SentenceParsingResultDto
      {
         Sentence = "これ食べる",
         ParserVersion = TextAnalysis.Version,
         ParsedWords = [new ParsedMatchDto { Variant = ParsedMatch.SurfaceVariant, StartIndex = 2, LengthInTheSentence = 3, IsDisplayed = true, ParsedForm = "食べる", VocabId = VocabId }]
      },
      SourceName = "Natsume's Book of Friends",
      SourceData = new SentenceSourceDataDto
      {
         Question = "これ 食べる",
         Answer = "Want to eat this?",
         Comments = "From the subtitles.",
         ExternalId = "ny4-nodup_11_0.15.23.540-0.15.25.620",
         Audio = [AnAudioReference("ny4-nodup_11_0.15.23.540-0.15.25.620.mp3")],
         Screenshots = [AnImageReference("ny4-nodup_11_0.15.24.620.jpg")]
      },
      ParsingCase = new ParsingCaseDto
      {
         Name = "a verb after a pronoun displays",
         Why = "The pronoun must not swallow the verb.",
         VerdictOnTheDisplayedVocab = "verified",
         Expected = new ParsingCaseResultDto
         {
            ParsedWords = [new ParsedWordReportedDto { Variant = ParsedMatch.SurfaceVariant, StartIndex = 2, IsDisplayed = true, ParsedForm = "食べる", VocabId = VocabId }],
            Breakdowns =
            [
               new BreakdownUnderOptionsDto
               {
                  Options = new Dictionary<string, bool> { ["hideAllCompounds"] = true },
                  DisplayedWords =
                  [
                     new BreakdownWordDto
                     {
                        Form = "食べる",
                        StartIndex = 2,
                        Variant = ParsedMatch.SurfaceVariant,
                        ShownAs = "食べる (たべる)",
                        IsEmergencyDisplayed = true,
                        VocabId = AnotherVocabId
                     }
                  ]
               }
            ]
         }
      }
   };

   static WordReferenceDto AWordReference(string text, string disambiguation) => new() { Text = text, Disambiguation = disambiguation };

   static AudioReferenceDto AnAudioReference(string fileName) =>
      new() { FileName = fileName, IsOurs = true, IsTextToSpeech = true, TextToSpeechVoice = "Azure ja-JP-DaichiNeural", VoiceGender = "male" };

   static ImageReferenceDto AnImageReference(string fileName) => new() { FileName = fileName, IsOurs = true, AltText = "A bowl of rice" };
}
