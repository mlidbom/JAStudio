using System.Collections.Generic;
using Compze.Teventive.Taggregates.Tevents;
using JAStudio.Core.Note.Tagging;

// ReSharper disable InconsistentNaming

#pragma warning disable CA1715 // Nested tevent interfaces are named without an I, by Compze's semantic-events convention, so that IVocabTevent.Forms.Added reads as what happened (Magnus, 2026-11-16 and 2026-12-09).

namespace JAStudio.Core.Note.Tevents;

/// <summary>A tevent of any note. Each note class's tevents extend it, and every note also publishes these.</summary>
public interface INoteTevent : ITaggregateTevent
{
   /// <summary>
   /// A property of a note updated: each such tevent carries the whole new value of one property, which a tevent applier sets.<br/>
   /// Each note class's own, such as <see cref="Vocabulary.Tevents.IVocabTevent.PropertyUpdated"/>, and each of its parts', such as<br/>
   /// <see cref="Vocabulary.Tevents.IVocabTevent.Question.PropertyUpdated"/>, extends it, so a subscriber to it follows every property update of<br/>
   /// every note.
   /// </summary>
   public interface PropertyUpdated : INoteTevent
   {
      public interface Tags : PropertyUpdated { new IReadOnlySet<Tag> Tags { get; } }
   }

   /// <summary>
   /// The note is deleted: the unit of work that publishes this holds it no more, and removes it from the collection when it commits<br/>
   /// (<see cref="JPNote.Delete"/>). What a deleted note leaves in other notes is changed by participation handlers of it.
   /// </summary>
   public interface Deleted : INoteTevent, ITaggregateDeletedTevent;
}

public interface INoteTevent<out TTevent> : ITaggregateTevent<TTevent> where TTevent : INoteTevent;
