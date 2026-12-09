using System.Collections.Generic;
using Compze.Teventive.Taggregates.Tevents;
using JAStudio.Core.Note.KanjiReadings;
using JAStudio.Core.Note.Media;
using JAStudio.Core.Note.Tevents;
using JAStudio.Core.Note.Vocabulary;

// ReSharper disable InconsistentNaming
// ReSharper disable PossibleInterfaceMemberAmbiguity

#pragma warning disable CA1715 // Nested tevent interfaces are named without an I, by Compze's semantic-events convention, so that IVocabTevent.Forms.Added reads as what happened (Magnus, 2026-11-16 and 2026-12-09).
#pragma warning disable CA1724 // A type may share its sname with a namespace, even another library's: a word already in use is no collision (Magnus, 2026-12-09).

namespace JAStudio.Core.Note.KanjiTevents;

/// <summary>
/// Apart from <see cref="Created"/>, which gives a kanji its character, the tevent appliers apply only <see cref="PropertyUpdated"/> tevents, each<br/>
/// the whole new value of one property, as a vocab's do (<see cref="Vocabulary.Tevents.IVocabTevent"/>).
/// </summary>
/// <remarks>
/// A kanji's relationship to other kanji goes both ways (<see cref="KanjiRelationships.MutualKanjiRelationship"/>), and publishes the kanji it changed,<br/>
/// with its whole new list: <c>Added</c> and <c>Removed</c> when an edit of the kanji changed it, which a participation handler mirrors in the other<br/>
/// kanji, and <c>AddedAsTheMirrorOf</c> and <c>RemovedAsTheMirrorOf</c> when that mirror changed it, which nothing mirrors back. The kanji of a<br/>
/// mirror's tevent is the one whose edit it mirrors.
/// </remarks>
public interface IKanjiTevent : INoteTevent
{
   public new interface PropertyUpdated : IKanjiTevent, INoteTevent.PropertyUpdated
   {
      public interface CorpusAnswer : PropertyUpdated { new string CorpusAnswer { get; } }
      public interface Mnemonic : PropertyUpdated { new string Mnemonic { get; } }
      public interface KanjiReferences : PropertyUpdated { new string KanjiReferences { get; } }
      public interface Radicals : PropertyUpdated { new IReadOnlyList<string> Radicals { get; } }
      public interface PrimaryVocab : PropertyUpdated { new IReadOnlyList<WordReference> PrimaryVocab { get; } }

      public interface SimilarMeaning : PropertyUpdated
      {
         new IReadOnlyList<string> SimilarMeaning { get; }

         public interface Added : SimilarMeaning { string Kanji { get; } }
         public interface Removed : SimilarMeaning { string Kanji { get; } }
         public interface AddedAsTheMirrorOf : SimilarMeaning { string Kanji { get; } }
         public interface RemovedAsTheMirrorOf : SimilarMeaning { string Kanji { get; } }
      }

      public interface ConfusedWith : PropertyUpdated
      {
         new IReadOnlyList<string> ConfusedWith { get; }

         public interface Added : ConfusedWith { string Kanji { get; } }
         public interface Removed : ConfusedWith { string Kanji { get; } }
         public interface AddedAsTheMirrorOf : ConfusedWith { string Kanji { get; } }
         public interface RemovedAsTheMirrorOf : ConfusedWith { string Kanji { get; } }
      }

      public interface Images : PropertyUpdated { new IReadOnlyList<ImageReference> Images { get; } }
   }

   /// <remarks>Carries the kanji's question, its character, which no tevent changes: a kanji with another character is another kanji.</remarks>
   public interface Created : IKanjiTevent, ITaggregateCreatedTevent { string Question { get; } }

   public new interface Deleted : IKanjiTevent, INoteTevent.Deleted;

   public interface Readings : IKanjiTevent
   {
      public new interface PropertyUpdated : Readings, IKanjiTevent.PropertyUpdated
      {
         public interface On : PropertyUpdated { new IReadOnlyList<KanjiReading> On { get; } }
         public interface Kun : PropertyUpdated { new IReadOnlyList<KanjiReading> Kun { get; } }
         public interface Nanori : PropertyUpdated { new IReadOnlyList<KanjiReading> Nanori { get; } }
      }
   }

   public interface SourceData : IKanjiTevent
   {
      public new interface PropertyUpdated : SourceData, IKanjiTevent.PropertyUpdated
      {
         public interface Answer : PropertyUpdated { new string Answer { get; } }
         public interface MeaningMnemonic : PropertyUpdated { new string MeaningMnemonic { get; } }
         public interface ReadingMnemonic : PropertyUpdated { new string ReadingMnemonic { get; } }
         public interface MeaningInfo : PropertyUpdated { new string MeaningInfo { get; } }
         public interface ReadingInfo : PropertyUpdated { new string ReadingInfo { get; } }
      }
   }
}

/// <summary>Takes any <see cref="INoteTevent"/>: a kanji also publishes the tevents every note has.</summary>
public interface IKanjiTevent<out TTevent> : INoteTevent<TTevent> where TTevent : INoteTevent;
