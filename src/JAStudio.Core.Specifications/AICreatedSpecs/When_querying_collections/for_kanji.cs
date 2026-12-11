using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs.When_querying_collections;

public class for_kanji : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   public class given_two_kanji : for_kanji
   {
      readonly INoteReference<KanjiNote> _kanji1Reference;
      /// <remarks>review-naming: Eat was _kanji1 (Claude, 2026-12-09): the number told nothing. Eat is the answer of the kanji 食, as <c>When_editing_a_kanji_in_the_workspace</c> calls the kanji 歩 Walk.</remarks>
      KanjiNote Eat => _kanji1Reference.Current;

      public given_two_kanji()
      {
         _kanji1Reference = CreateKanji("食", "eat", "ショク", "た").Reference();
         CreateKanji("本", "book", "ホン", "もと");
      }

      [XF] public void WithKanji_finds_the_matching_kanji() =>
         GetService<KanjiCollection>().WithKanji("食").Must().Be(Eat);

      [XF] public void WithKanji_returns_null_for_a_nonexistent_character() =>
         GetService<KanjiCollection>().WithKanji("存").Must().BeNull();
   }
}
