using System;
using System.Collections.Concurrent;
using Compze.Abstractions;

namespace JAStudio.Core.Note;

/// <summary>
/// The id of a note of the corpus, by a <see cref="Guid"/>, and the base of each class of note's own id: <see cref="VocabId"/>, <see cref="KanjiId"/><br/>
/// and <see cref="SentenceId"/>. Its <see cref="EntityId"/> is the same id as Compze knows it: the note's <see cref="Entity{TEntity}.Id"/> as a taggregate.
/// </summary>
/// <remarks>
/// Equality is hierarchy-aware: a <see cref="NoteId"/> and a <see cref="VocabId"/> of the same <see cref="Guid"/> are equal, as a note and the vocab it is,<br/>
/// but a <see cref="VocabId"/> and a <see cref="KanjiId"/> of the same <see cref="Guid"/> are not.
/// </remarks>
/// <remarks>
/// JAStudio's own, beside Compze's <see cref="Compze.Abstractions.EntityId"/>: Compze identifies every taggregate by an <see cref="Compze.Abstractions.EntityId"/>,<br/>
/// which is sealed, so a note's id is no longer one, as it was until Compze.Abstractions 0.6.0-alpha.
/// </remarks>
public class NoteId(Guid value) : IEquatable<NoteId>
{
   /// <summary>This id as Compze knows it: the note's <see cref="Entity{TEntity}.Id"/>, by which the memory image state store keeps it.</summary>
   public EntityId EntityId { get; } = new(value);

   public Guid Value => EntityId.Value;

   public static NoteId Parse(string value) => new(Guid.Parse(value));

   /// <summary>The id of the note that Compze knows by <paramref name="id"/>, where its class of note isn't known: equal to that class's own id of it.</summary>
   public static NoteId Of(EntityId id) => new(id.Value);

   public bool Equals(NoteId? other) => other is not null && other.Value == Value && IsOfTheSameClassOfNoteAs(other);

   /// <summary>Whether <paramref name="other"/> could be the id of the same note: one id's type is the other's or derives from it.</summary>
   bool IsOfTheSameClassOfNoteAs(NoteId other) => GetType().IsInstanceOfType(other) || other.GetType().IsInstanceOfType(this);

   public override bool Equals(object? other) => Equals(other as NoteId);
   public override int GetHashCode() => Value.GetHashCode();

   /// <summary>The string of the <see cref="Value"/>.</summary>
   public override string ToString() => Value.ToString();

   public static bool operator ==(NoteId? left, NoteId? right) => Equals(left, right);
   public static bool operator !=(NoteId? left, NoteId? right) => !Equals(left, right);
}

public class VocabId(Guid value) : NoteId(value)
{
   /// <summary>The one <see cref="VocabId"/> of each vocab's <see cref="Guid"/> that <see cref="Shared"/> gives: a few tens of thousands.</summary>
   static readonly ConcurrentDictionary<Guid, VocabId> SharedInstances = new();

   public static VocabId New() => new(Guid.NewGuid());

   /// <summary>
   /// The one <see cref="VocabId"/> of <paramref name="id"/> that all who ask here share: for what holds a vocab's id many times over, such as<br/>
   /// the sentences' stored matches, of which the corpus loaded 600,000 with an id each, 22 MB of them (2026-11-12). An id equals another of<br/>
   /// the same <see cref="Guid"/>, shared or not.
   /// </summary>
   public static VocabId Shared(Guid id) => SharedInstances.GetOrAdd(id, it => new VocabId(it));
}

public class KanjiId(Guid value) : NoteId(value)
{
   public static KanjiId New() => new(Guid.NewGuid());
}

public class SentenceId(Guid value) : NoteId(value)
{
   public static SentenceId New() => new(Guid.NewGuid());
}
