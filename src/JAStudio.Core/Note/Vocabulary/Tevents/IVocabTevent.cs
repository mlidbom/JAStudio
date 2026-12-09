using System.Collections.Generic;
using Compze.Abstractions;
using Compze.Teventive.Taggregates.Tevents;
using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction;
using JAStudio.Core.Note.Media;
using JAStudio.Core.Note.Tevents;
using JAStudio.Core.Note.Vocabulary.Matching;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Grouping;
using JAStudio.Core.Storage.Dto;

// ReSharper disable InconsistentNaming
// ReSharper disable PossibleInterfaceMemberAmbiguity

#pragma warning disable CA1715 // Nested tevent interfaces are named without an I, by Compze's semantic-events convention, so that IVocabTevent.Forms.Added reads as what happened (Magnus, 2026-11-16 and 2026-12-09).
#pragma warning disable CA1724 // A type may share its sname with a namespace, even another library's: a word already in use is no collision (Magnus, 2026-12-09).

namespace JAStudio.Core.Note.Vocabulary.Tevents;

/// <summary>
/// Apart from <see cref="Cloned"/>, which gives a new vocab all its data at once, the tevent appliers apply only <see cref="PropertyUpdated"/><br/>
/// tevents, each the whole new value of one property: the vocab's own, and its parts', such as <see cref="Question.PropertyUpdated"/>, which<br/>
/// extend it. A domain tevent, such as <see cref="Question.Renamed"/>, is also the <see cref="PropertyUpdated"/> tevent it causes.
/// </summary>
public interface IVocabTevent : INoteTevent
{
   public new interface PropertyUpdated : IVocabTevent, INoteTevent.PropertyUpdated
   {
      public interface CorpusAnswer : PropertyUpdated { new string CorpusAnswer { get; } }
      public interface Explanation : PropertyUpdated { new string Explanation { get; } }
      public interface ExplanationLong : PropertyUpdated { new string ExplanationLong { get; } }
      public interface Mnemonic : PropertyUpdated { new string Mnemonic { get; } }
      public interface TechnicalNotes : PropertyUpdated { new string TechnicalNotes { get; } }
      public interface References : PropertyUpdated { new string References { get; } }
      public interface Readings : PropertyUpdated { new IReadOnlyList<string> Readings { get; } }
      public interface Audio : PropertyUpdated { new IReadOnlyList<AudioReference> Audio { get; } }
      public interface Images : PropertyUpdated { new IReadOnlyList<ImageReference> Images { get; } }
      public interface PartsOfSpeech : PropertyUpdated { new IReadOnlyList<PartOfSpeech> PartsOfSpeech { get; } }
   }

   public interface Created : IVocabTevent, ITaggregateCreatedTevent, Question.PropertyUpdated.Text;

   /// <summary>
   /// A vocab created as a clone of another, <see cref="Original"/>: holding <see cref="State"/>, the original's data under a question of its own,<br/>
   /// which no other vocab has. The vocab's creation, as <see cref="IVocabTevent.Created"/> is a new vocab's.
   /// </summary>
   public interface Cloned : IVocabTevent, ITaggregateCreatedTevent
   {
      EntityId Original { get; }
      VocabDto State { get; }
   }

   /// <remarks>
   /// Carries the deleted vocab's name, which nothing else has inside the unit of work: the vocab is gone from it as it publishes this. A deleted<br/>
   /// vocab leaves its web of perfect synonyms (<see cref="JAStudio.Core.Note.Vocabulary.RelatedVocab.PerfectSynonyms"/>).
   /// </remarks>
   public new interface Deleted : IVocabTevent, INoteTevent.Deleted
   {
      WordReference Word { get; }
   }

   public interface Question : IVocabTevent
   {
      public new interface PropertyUpdated : Question, IVocabTevent.PropertyUpdated
      {
         public interface Text : PropertyUpdated { new string Text { get; } }
         public interface Disambiguation : PropertyUpdated { new string Disambiguation { get; } }
      }

      /// <remarks>Carries the old name, which nothing else has inside the unit of work: the vocab read there is its own copy, already renamed.</remarks>
      public interface Renamed : PropertyUpdated.Text, PropertyUpdated.Disambiguation
      {
         WordReference From { get; }
      }
   }

   public interface SourceData : IVocabTevent
   {
      public new interface PropertyUpdated : SourceData, IVocabTevent.PropertyUpdated
      {
         public interface Answer : PropertyUpdated { new string Answer { get; } }
         public new interface Mnemonic : PropertyUpdated { new string Mnemonic { get; } }
         public interface ReadingMnemonic : PropertyUpdated { new string ReadingMnemonic { get; } }
         public new interface Audio : PropertyUpdated { new IReadOnlyList<AudioReference> Audio { get; } }
         public new interface Images : PropertyUpdated { new IReadOnlyList<ImageReference> Images { get; } }
      }
   }

   public interface MetaData : IVocabTevent
   {
      public new interface PropertyUpdated : MetaData, IVocabTevent.PropertyUpdated
      {
         public interface SentenceCount : PropertyUpdated { new int SentenceCount { get; } }
      }
   }

   public interface CompoundParts : IVocabTevent
   {
      public new interface PropertyUpdated : CompoundParts, IVocabTevent.PropertyUpdated
      {
         public interface Primary : PropertyUpdated { new IReadOnlyList<WordReference> Primary { get; } }
         public interface EnteredAlternatives : PropertyUpdated { new IReadOnlySet<WordReference> EnteredAlternatives { get; } }
      }
   }

   /// <remarks>
   /// A relationship that goes both ways (<see cref="JAStudio.Core.Note.Vocabulary.RelatedVocab.MutualWordRelationship"/>) publishes the word it changed, with its whole new set:<br/>
   /// <c>Added</c> and <c>Removed</c> when an edit of the vocab changed it, which a participation handler mirrors in each vocab the word refers to,<br/>
   /// and <c>AddedAsTheMirrorOf</c> and <c>RemovedAsTheMirrorOf</c> when that mirror changed it, which nothing mirrors back. The word of a mirror's<br/>
   /// tevent names the vocab whose edit it mirrors.
   /// </remarks>
   /// <remarks>
   /// The perfect synonyms are one web (<see cref="JAStudio.Core.Note.Vocabulary.RelatedVocab.PerfectSynonyms"/>): <c>Added</c> and <c>Removed</c> come<br/>
   /// from an edit of the vocab, and a participation handler of each changes the rest of the web, whose changes publish only the whole new set.
   /// </remarks>
   public interface RelatedVocab : IVocabTevent
   {
      public new interface PropertyUpdated : RelatedVocab, IVocabTevent.PropertyUpdated
      {
         public interface ErgativeTwins : PropertyUpdated
         {
            new IReadOnlySet<WordReference> ErgativeTwins { get; }

            public interface Added : ErgativeTwins { WordReference Word { get; } }
            public interface Removed : ErgativeTwins { WordReference Word { get; } }
            public interface AddedAsTheMirrorOf : ErgativeTwins { WordReference Word { get; } }
            public interface RemovedAsTheMirrorOf : ErgativeTwins { WordReference Word { get; } }
         }

         public interface Synonyms : PropertyUpdated
         {
            new IReadOnlySet<WordReference> Synonyms { get; }

            public interface Added : Synonyms { WordReference Word { get; } }
            public interface Removed : Synonyms { WordReference Word { get; } }
            public interface AddedAsTheMirrorOf : Synonyms { WordReference Word { get; } }
            public interface RemovedAsTheMirrorOf : Synonyms { WordReference Word { get; } }
         }

         public interface PerfectSynonyms : PropertyUpdated
         {
            new IReadOnlySet<WordReference> PerfectSynonyms { get; }

            public interface Added : PerfectSynonyms { WordReference Word { get; } }
            public interface Removed : PerfectSynonyms { WordReference Word { get; } }
         }

         public interface Antonyms : PropertyUpdated
         {
            new IReadOnlySet<WordReference> Antonyms { get; }

            public interface Added : Antonyms { WordReference Word { get; } }
            public interface Removed : Antonyms { WordReference Word { get; } }
            public interface AddedAsTheMirrorOf : Antonyms { WordReference Word { get; } }
            public interface RemovedAsTheMirrorOf : Antonyms { WordReference Word { get; } }
         }

         public interface SeeAlso : PropertyUpdated
         {
            new IReadOnlySet<WordReference> SeeAlso { get; }

            public interface Added : SeeAlso { WordReference Word { get; } }
            public interface Removed : SeeAlso { WordReference Word { get; } }
            public interface AddedAsTheMirrorOf : SeeAlso { WordReference Word { get; } }
            public interface RemovedAsTheMirrorOf : SeeAlso { WordReference Word { get; } }
         }

         public interface DerivedFrom : PropertyUpdated { new WordReference? DerivedFrom { get; } }
         public interface ConfusedWith : PropertyUpdated { new IReadOnlySet<WordReference> ConfusedWith { get; } }
      }
   }

   public interface Register : IVocabTevent
   {
      public new interface PropertyUpdated : Register, IVocabTevent.PropertyUpdated
      {
         public interface NamesOfTheSetFlags : PropertyUpdated { new IReadOnlyList<string> NamesOfTheSetFlags { get; } }
      }
   }

   public interface UsuallyWrittenInKana : IVocabTevent
   {
      public new interface PropertyUpdated : UsuallyWrittenInKana, IVocabTevent.PropertyUpdated
      {
         public interface Decision : PropertyUpdated { new UsuallyWrittenInKanaDecision Decision { get; } }
      }
   }

   public interface MatchingConfiguration : IVocabTevent
   {
      public new interface PropertyUpdated : MatchingConfiguration, IVocabTevent.PropertyUpdated
      {
         public interface NamesOfTheSetFlags : PropertyUpdated { new IReadOnlyList<string> NamesOfTheSetFlags { get; } }
         public interface DictionaryFormStart : PropertyUpdated { new RequireForbidChoice DictionaryFormStart { get; } }
         public interface YieldLastToken : PropertyUpdated { new RequireForbidChoice YieldLastToken { get; } }
         public interface YieldToSurface : PropertyUpdated { new IReadOnlyList<string> YieldToSurface { get; } }
         public interface MatchCondition : PropertyUpdated { new AllOfGroup<CandidateWordVariant> MatchCondition { get; } }
      }

      /// <summary>
      /// A shared-condition its match-condition uses was renamed (<see cref="Matching.Conditions.Sharing.SharedConditions.Rename"/>), so the vocab's file<br/>
      /// changes, though nothing of the vocab's own does: the match-condition holds the shared-condition object itself, which<br/>
      /// <see cref="Matching.Conditions.Sharing.SharedConditions"/> owns and renamed in place, while the file stores it by its name. The tevent sets<br/>
      /// nothing: it has the memory image state store write the vocab again, which it does only for a vocab that published a tevent.
      /// </summary>
      /// <remarks>review-naming:matching: SharedConditionRenamed, a tevent that sets no property (Claude, 2026-11-17).</remarks>
      public interface SharedConditionRenamed : MatchingConfiguration;
   }

   public interface Forms : IVocabTevent
   {
      public new interface PropertyUpdated : Forms, IVocabTevent.PropertyUpdated
      {
         public interface EnteredForms : PropertyUpdated
         {
            new IReadOnlyList<EnteredForm> EnteredForms { get; }

            public interface Added : EnteredForms { string Form { get; } }
            public interface Removed : EnteredForms { string Form { get; } }
         }
      }
   }
}

/// <summary>Takes any <see cref="INoteTevent"/>: a vocab also publishes the tevents every note has.</summary>
public interface IVocabTevent<out TTevent> : INoteTevent<TTevent> where TTevent : INoteTevent;
