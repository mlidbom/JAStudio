using System.Collections.Generic;
using Compze.Teventive.Taggregates.Tevents;
using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction;
using JAStudio.Core.Note.Media;
using JAStudio.Core.Note.Tevents;
using JAStudio.Core.Storage.Dto;

// ReSharper disable InconsistentNaming
// ReSharper disable PossibleInterfaceMemberAmbiguity

#pragma warning disable CA1715 // Nested tevent interfaces are named without an I, by Compze's semantic-events convention, so that IVocabTevent.Forms.Added reads as what happened (Magnus, 2026-11-16 and 2026-12-09).
#pragma warning disable CA1724 // A type may share its sname with a namespace, even another library's: a word already in use is no collision (Magnus, 2026-12-09).

namespace JAStudio.Core.Note.Sentences.Tevents;

/// <summary>
/// Apart from <see cref="Imported"/>, which gives a new sentence all its data at once, the tevent appliers apply only <see cref="PropertyUpdated"/><br/>
/// tevents, each the whole new value of one property, as a vocab's do (<see cref="Vocabulary.Tevents.IVocabTevent"/>).
/// </summary>
public interface ISentenceTevent : INoteTevent
{
   public new interface PropertyUpdated : ISentenceTevent, INoteTevent.PropertyUpdated
   {
      public interface CorpusQuestion : PropertyUpdated { new string CorpusQuestion { get; } }
      public interface CorpusAnswer : PropertyUpdated { new string CorpusAnswer { get; } }
      public interface Comments : PropertyUpdated { new string Comments { get; } }
      public interface SourceName : PropertyUpdated { new string SourceName { get; } }
      public interface Reading : PropertyUpdated { new string Reading { get; } }
      public interface ParsingResult : PropertyUpdated { new Sentences.ParsingResult ParsingResult { get; } }
      public interface ParsingCase : PropertyUpdated { new ParsingCases.ParsingCase? ParsingCase { get; } }
      public interface Audio : PropertyUpdated { new IReadOnlyList<AudioReference> Audio { get; } }
      public interface Screenshots : PropertyUpdated { new IReadOnlyList<ImageReference> Screenshots { get; } }
   }

   /// <remarks>Carries the question the sentence's source gave it, which a new sentence is created with.</remarks>
   public interface Created : ISentenceTevent, ITaggregateCreatedTevent, SourceData.PropertyUpdated.Question;

   /// <summary>
   /// A sentence created by an import run from a note of Anki (<see cref="Importing.ImportRun"/>): holding <see cref="State"/>, what the import profile<br/>
   /// takes from the note's fields, and its tags. The sentence's creation, as <see cref="ISentenceTevent.Created"/> is a new sentence's.
   /// </summary>
   public interface Imported : ISentenceTevent, ITaggregateCreatedTevent
   {
      SentenceDto State { get; }
   }

   public new interface Deleted : ISentenceTevent, INoteTevent.Deleted;

   public interface SourceData : ISentenceTevent
   {
      public new interface PropertyUpdated : SourceData, ISentenceTevent.PropertyUpdated
      {
         public interface Question : PropertyUpdated { new string Question { get; } }
         public interface Answer : PropertyUpdated { new string Answer { get; } }
         public new interface Comments : PropertyUpdated { new string Comments { get; } }
         public interface ExternalId : PropertyUpdated { new string ExternalId { get; } }
         public new interface Audio : PropertyUpdated { new IReadOnlyList<AudioReference> Audio { get; } }
         public new interface Screenshots : PropertyUpdated { new IReadOnlyList<ImageReference> Screenshots { get; } }
      }
   }

   public interface Configuration : ISentenceTevent
   {
      public new interface PropertyUpdated : Configuration, ISentenceTevent.PropertyUpdated
      {
         public interface HighlightedWords : PropertyUpdated { new IReadOnlyList<string> HighlightedWords { get; } }
         public interface IncorrectMatches : PropertyUpdated { new IReadOnlySet<WordExclusion> IncorrectMatches { get; } }
         public interface HiddenMatches : PropertyUpdated { new IReadOnlySet<WordExclusion> HiddenMatches { get; } }
      }
   }
}

/// <summary>Takes any <see cref="INoteTevent"/>: a sentence also publishes the tevents every note has.</summary>
public interface ISentenceTevent<out TTevent> : INoteTevent<TTevent> where TTevent : INoteTevent;
