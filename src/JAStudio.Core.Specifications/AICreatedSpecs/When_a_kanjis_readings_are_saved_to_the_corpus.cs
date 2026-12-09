using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.KanjiReadings;
using JAStudio.Core.Storage;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs;

/// <summary>
/// A kanji's readings (<see cref="KanjiNote.Readings"/>), written as the corpus's JSON and read back, as JAStudio saves and loads the corpus:<br/>
/// <c>Readings</c> holds a list per kind, <c>On</c>, <c>Kun</c> and <c>Nanori</c>, of each reading's <c>Kana</c> and whether it <c>IsPrimary</c>.
/// </summary>
public class When_a_kanjis_readings_are_saved_to_the_corpus : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   readonly JsonElement _readings;
   readonly INoteReference<KanjiNote> _readBackReference;
   /// <remarks>review-naming: KanjiReadBack was _readBack (Claude, 2026-12-09): ReadBack alone reads as a verb. It is the kanji as read back from the corpus.</remarks>
   KanjiNote KanjiReadBack => _readBackReference.Current;

   public When_a_kanjis_readings_are_saved_to_the_corpus()
   {
      var kanji = CreateKanji("頁", "page", "<primary>ケツ</primary>, ヨウ", "かしら, <primary>ページ</primary>");
      var serializer = GetService<NoteSerializer>();
      var json = serializer.Serialize(kanji);
      _readings = JsonDocument.Parse(json).RootElement.GetProperty("Readings");
      _readBackReference = serializer.DeserializeKanji(json).Reference();
   }

   static readonly List<KanjiReading> OnReadings = [new("けつ", IsPrimary: true), new("よう", IsPrimary: false)];
   static readonly List<KanjiReading> KunReadings = [new("かしら", IsPrimary: false), new("ページ", IsPrimary: true)];

   List<KanjiReading> Stored(string kind) =>
      [.. _readings.GetProperty(kind).EnumerateArray().Select(it => new KanjiReading(it.GetProperty("Kana").ToString(), it.GetProperty("IsPrimary").GetBoolean()))];

   [XF] public void the_corpus_json_stores_the_on_readings_in_hiragana_each_with_whether_it_is_primary() => Stored("On").Must().SequenceEqual(OnReadings);
   [XF] public void the_corpus_json_stores_the_kun_readings_each_with_whether_it_is_primary() => Stored("Kun").Must().SequenceEqual(KunReadings);
   [XF] public void the_corpus_json_stores_an_empty_list_of_nanori_readings() => Stored("Nanori").Must().BeEmpty();
   [XF] public void the_on_readings_are_read_back_as_they_were() => KanjiReadBack.Readings.On.All().Must().SequenceEqual(OnReadings);
   [XF] public void the_kun_readings_are_read_back_as_they_were() => KanjiReadBack.Readings.Kun.All().Must().SequenceEqual(KunReadings);
}
