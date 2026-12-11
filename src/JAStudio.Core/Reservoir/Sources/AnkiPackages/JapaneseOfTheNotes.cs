using System.Collections.Generic;
using System.Linq;
using JAStudio.Core.Importing.RawNotes;

namespace JAStudio.Core.Reservoir.Sources.AnkiPackages;

/// <summary>
/// The Japanese a deck's note type holds in its Japanese field, across every one of its notes, cleaned as the reservoir keeps it: how many notes<br/>
/// it has, the Japanese of those that hold some, and how long that is on average. It decides whether the note type gives words rather than<br/>
/// sentences, and the deck check reports it (<see cref="WhatANoteTypeGives"/>), so the two can't disagree.
/// </summary>
public sealed class JapaneseOfTheNotes
{
   /// <summary>
   /// Japanese averaging fewer characters than this is most likely words, as a vocabulary deck's are, not sentences: a subs2srs deck's sentences<br/>
   /// average 10 to 25 characters.
   /// </summary>
   const double ShortestAverageLengthOfSentences = 6;

   JapaneseOfTheNotes(int noteCount, IReadOnlyList<ReservoirSentenceText> texts)
   {
      NoteCount = noteCount;
      Texts = texts;
      AverageLength = ReservoirSentenceText.AverageLengthOf(texts);
   }

   /// <summary>The Japanese <paramref name="notes"/>, every note of a note type, hold in <paramref name="japaneseField"/>; none when the note type has no Japanese field.</summary>
   internal static JapaneseOfTheNotes In(IReadOnlyList<RawNote> notes, FieldContents? japaneseField) =>
      new(notes.Count, japaneseField is null ? [] : [.. notes.Select(it => japaneseField.TextOf(it.Field(japaneseField.Name))).OfType<ReservoirSentenceText>()]);

   /// <summary>How many notes the note type has.</summary>
   public int NoteCount { get; }

   /// <summary>The Japanese of each of the notes that hold some, in the order of the notes.</summary>
   public IReadOnlyList<ReservoirSentenceText> Texts { get; }

   /// <summary>The average length of the <see cref="Texts"/>, in characters.</summary>
   public double AverageLength { get; }

   /// <summary>Whether it's most likely words, not sentences: it averages fewer than <see cref="ShortestAverageLengthOfSentences"/> characters.</summary>
   public bool IsWordsRatherThanSentences => Texts.Count > 0 && AverageLength < ShortestAverageLengthOfSentences;
}
