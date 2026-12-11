using System;
using System.Collections.Generic;
using System.Linq;
using Compze.SystemCE;
using JAStudio.Core.Importing.RawNotes;

namespace JAStudio.Core.Reservoir.Sources.AnkiPackages;

/// <summary>
/// Which fields of a deck's note type hold the parts of a sentence: the Japanese, its translation, its audio and its image. Every deck names<br/>
/// them as it likes, such as Expression, source_question or Sentence for the Japanese, so a field is recognized by its name where the name is a<br/>
/// known one, and by what it holds in a sample of the notes otherwise. Whether the Japanese field holds words rather than sentences is decided<br/>
/// by every note (<see cref="JapaneseOfTheNotes"/>).
/// </summary>
/// <remarks>
/// The Japanese field is the first of these that holds Japanese: one with a known name and no furigana; one with a known name and furigana, as<br/>
/// Migaku's decks give their sentences; one with no furigana whose name isn't a name of fields holding no sentence, such as Reading; the same<br/>
/// with furigana; and last, one named as a translation, as a deck with its fields swapped has its Japanese in Meaning.
/// </remarks>
public sealed class DeckFieldRoles
{
   static readonly string[] KnownJapaneseFieldNames = ["expression", "source_question", "sentence", "japanese", "jp", "sentence-jp", "japanese sentence", "sentkanji", "text", "front"];
   static readonly string[] KnownTranslationFieldNames = ["meaning", "english", "source_answer", "translation", "englishtl", "sentence-en", "english translation", "senteng", "back"];
   static readonly string[] NamePartsOfTranslationFields = ["meaning", "english", "translation"];
   static readonly string[] NamePartsOfFieldsThatHoldNoSentence =
      [.. NamePartsOfTranslationFields, "reading", "furigana", "kana", "morph", "focus", "vocab", "word", "target", "notes", "definition", "hint", "kanji", "parsed", "id", "sequence", "tags"];

   /// <summary>How many of a note type's notes are read to recognize its fields: the first, enough to tell what each field holds.</summary>
   const int NotesSampledToRecognizeTheFields = 200;

   readonly FieldContents? _japanese;

   DeckFieldRoles(AnkiNoteType noteType, FieldContents? japanese, JapaneseOfTheNotes japaneseOfTheNotes, string? translationField, string? audioField, string? imageField)
   {
      NoteType = noteType;
      _japanese = japanese;
      JapaneseOfTheNotes = japaneseOfTheNotes;
      TranslationField = translationField;
      AudioField = audioField;
      ImageField = imageField;
   }

   public AnkiNoteType NoteType { get; }

   /// <summary>The field holding the sentence in Japanese, or null when none was recognized, and the note type gives no sentences.</summary>
   public string? JapaneseField => _japanese?.Name;

   /// <summary>Whether the Japanese field gives its sentences with furigana, which are taken away (<see cref="AnkiFieldMarkup.TextWithoutFurigana"/>).</summary>
   public bool JapaneseFieldHoldsFurigana => _japanese?.HoldsFurigana ?? false;

   /// <summary>The Japanese the Japanese field holds across every note of the note type: none when no field was recognized as the Japanese.</summary>
   public JapaneseOfTheNotes JapaneseOfTheNotes { get; }

   /// <summary>
   /// Whether the Japanese field holds words rather than sentences, as a vocabulary deck's does, by every note (<see cref="JapaneseOfTheNotes.IsWordsRatherThanSentences"/>):<br/>
   /// the note type then gives no sentences.
   /// </summary>
   public bool JapaneseFieldHoldsWordsRatherThanSentences => JapaneseOfTheNotes.IsWordsRatherThanSentences;

   /// <summary>The field holding the sentence's translation, or null when none was recognized.</summary>
   public string? TranslationField { get; }

   /// <summary>The field referring to the sentence's audio file, or null when none was recognized.</summary>
   public string? AudioField { get; }

   /// <summary>The field holding the sentence's image, such as a screenshot of the scene, or null when none was recognized.</summary>
   public string? ImageField { get; }

   /// <summary>
   /// The roles of <paramref name="noteType"/>'s fields, recognized from their names and from a sample of <paramref name="notes"/>, every note of it,<br/>
   /// and whether its Japanese is words rather than sentences, from all of them.
   /// </summary>
   public static DeckFieldRoles RecognizedIn(AnkiNoteType noteType, IReadOnlyList<RawNote> notes)
   {
      var sample = notes.Take(NotesSampledToRecognizeTheFields).ToList();
      var fields = noteType.FieldNames.Select(name => FieldContents.Of(name, sample)).ToList();
      var japanese = TheJapaneseField();
      return new DeckFieldRoles(noteType, japanese, JapaneseOfTheNotes.In(notes, japanese), TheTranslationField()?.Name, TheMediaField(it => it.SoundShare)?.Name,
                                TheMediaField(it => it.ImageShare)?.Name);

      FieldContents? TheJapaneseField()
      {
         var holdingJapanese = fields.Where(it => it.HoldsJapanese).ToList();
         var plain = holdingJapanese.Where(it => !it.HoldsFurigana).ToList();
         var withFurigana = holdingJapanese.Where(it => it.HoldsFurigana).ToList();
         return TheFirstOfTheKnownNames(plain, KnownJapaneseFieldNames)
             ?? TheFirstOfTheKnownNames(withFurigana, KnownJapaneseFieldNames)
             ?? TheLikeliestToHoldTheSentences(plain.Where(it => !IsNamedAsAFieldThatHoldsNoSentence(it)))
             ?? TheLikeliestToHoldTheSentences(withFurigana.Where(it => !IsNamedAsAFieldThatHoldsNoSentence(it)))
             ?? TheLikeliestToHoldTheSentences(holdingJapanese.Where(IsNamedAsATranslationField));
      }

      FieldContents? TheTranslationField()
      {
         var candidates = fields.Where(it => it != japanese && it.HoldsTranslations).ToList();
         return TheFirstOfTheKnownNames(candidates, KnownTranslationFieldNames)
             ?? candidates.Where(it => it.HoldsTranslationsByWhatItHoldsAlone).MaxBy(it => it.LatinShare);
      }

      // Several fields of one kind of media, such as a sentence's audio and a word's, are told apart by "sentence" in the name.
      FieldContents? TheMediaField(Func<FieldContents, double> share) =>
         fields.Where(it => share(it) >= 0.5).OrderByDescending(it => it.Name.ContainsOrdinalIgnoreCase("sentence")).ThenByDescending(share).FirstOrDefault();
   }

   /// <summary>
   /// The Japanese <paramref name="note"/>'s Japanese field holds, words or a sentence, cleaned as the reservoir keeps it, or null when it holds<br/>
   /// none, or the note type has no Japanese field.
   /// </summary>
   public ReservoirSentenceText? JapaneseTextOf(RawNote note) => _japanese?.TextOf(note.Field(_japanese.Name));

   /// <summary>The sentence <paramref name="note"/> holds, or null when it holds none, or the note type holds words rather than sentences, or has no Japanese field.</summary>
   public SourceSentence? SentenceOf(RawNote note)
   {
      if(JapaneseFieldHoldsWordsRatherThanSentences || JapaneseTextOf(note) is not {} text) return null;

      return new SourceSentence(text,
                                $"note {note.AnkiNoteId}",
                                TranslationField is null ? null : AnkiFieldMarkup.TextIn(note.Field(TranslationField)),
                                AudioField is null ? null : AnkiFieldMarkup.SoundFileIn(note.Field(AudioField)),
                                ImageField is null ? null : AnkiFieldMarkup.ImageFileIn(note.Field(ImageField)));
   }

   public override string ToString() => $"{NoteType.Name}: Japanese {TheJapaneseFieldDescribed()}, translation {TranslationField ?? "-"}, audio {AudioField ?? "-"}, image {ImageField ?? "-"}";

   /// <summary>The Japanese field's name, <c>-</c> when none was recognized, with what it holds when that's furigana to take away, or words.</summary>
   string TheJapaneseFieldDescribed() =>
      $"{JapaneseField ?? "-"}{(JapaneseFieldHoldsFurigana ? " (furigana taken away)" : "")}{(JapaneseFieldHoldsWordsRatherThanSentences ? " (words, not sentences)" : "")}";

   /// <summary>The one of <paramref name="candidates"/> named first in <paramref name="knownNames"/>, whatever the case, or none when none is named so.</summary>
   static FieldContents? TheFirstOfTheKnownNames(IEnumerable<FieldContents> candidates, string[] knownNames) =>
      candidates.Where(it => knownNames.Contains(it.Name, StringComparer.OrdinalIgnoreCase))
                .MinBy(it => Array.FindIndex(knownNames, knownName => knownName.EqualsOrdinalIgnoreCase(it.Name)));

   /// <summary>The one of <paramref name="candidates"/> likeliest to hold the sentences: the more Japanese, and the longer up to a sentence's length, the likelier.</summary>
   static FieldContents? TheLikeliestToHoldTheSentences(IEnumerable<FieldContents> candidates) => candidates.MaxBy(it => it.JapaneseShare + Math.Min(it.AverageTextLength, 40) / 400.0);

   static bool IsNamedAsAFieldThatHoldsNoSentence(FieldContents field) => field.IsNamedWithAnyOf(NamePartsOfFieldsThatHoldNoSentence);

   static bool IsNamedAsATranslationField(FieldContents field) => field.IsNamedWithAnyOf(NamePartsOfTranslationFields);
}
