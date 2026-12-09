using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Vocabulary;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs;

/// <summary>
/// Cloning a vocab to one of its forms (<see cref="VocabCloner.CloneToForm"/>), such as それなり to 其れなり, keeps whether it's usually written in kana<br/>
/// (<see cref="VocabNoteUsuallyWrittenInKana"/>): the clone is the same word, written another way.
/// </summary>
public class When_a_vocab_is_cloned_to_one_of_its_forms : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   readonly INoteReference<VocabNote> _vocabReference;
   VocabNote Vocab => _vocabReference.Current;

   public When_a_vocab_is_cloned_to_one_of_its_forms() => _vocabReference = CreateVocab("それなり", "as-it-is", "それなり").Reference();

   public class that_is_decided_as_usually_written_in_kana : When_a_vocab_is_cloned_to_one_of_its_forms
   {
      readonly INoteReference<VocabNote> _cloneReference;
      VocabNote Clone => _cloneReference.Current;

      public that_is_decided_as_usually_written_in_kana()
      {
         Vocab.Edit(it => it.UsuallyWrittenInKana.Decide(UsuallyWrittenInKanaDecision.Yes));
         _cloneReference = Vocab.Cloner.CloneToForm("其れなり").Vocab.Reference();
      }

      [XF] public void the_clone_is_decided_as_usually_written_in_kana() => Clone.UsuallyWrittenInKana.Decision.Must().Be(UsuallyWrittenInKanaDecision.Yes);
   }

   public class that_is_decided_as_not_usually_written_in_kana : When_a_vocab_is_cloned_to_one_of_its_forms
   {
      readonly INoteReference<VocabNote> _cloneReference;
      VocabNote Clone => _cloneReference.Current;

      public that_is_decided_as_not_usually_written_in_kana()
      {
         Vocab.Edit(it => it.UsuallyWrittenInKana.Decide(UsuallyWrittenInKanaDecision.No));
         _cloneReference = Vocab.Cloner.CloneToForm("其れなり").Vocab.Reference();
      }

      [XF] public void the_clone_is_decided_as_not_usually_written_in_kana() => Clone.UsuallyWrittenInKana.Decision.Must().Be(UsuallyWrittenInKanaDecision.No);
   }
}
