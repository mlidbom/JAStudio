using System;
using System.Collections.Generic;
using System.Linq;
using Compze.Internals.Contracts;

namespace JAStudio.Core.Note.EditableFields;

/// <summary>
/// A field of a note that holds a set of items in no order, such as a vocab's synonyms, which a person changes one item at a time: the note has<br/>
/// an operation that adds an item and one that removes it (<see cref="Add"/>, <see cref="Remove"/>). Its value is the items in a fixed order.
/// </summary>
/// <remarks>
/// Writing a whole set (<see cref="EditableField{TNote,TValue}.Write"/>) adds each item the note's set lacks and removes each item it has that isn't in the new set, through those<br/>
/// same operations, so whatever they do besides, such as adding the vocab to its new synonym's synonyms too, happens as when a person makes the change.
/// </remarks>
public class EditableSetField<TNote, TItem> : EditableField<TNote, IReadOnlyList<TItem>>, IFieldEditedOneItemAtATime<TNote, TItem> where TNote : JPNote where TItem : notnull
{
   readonly Func<TNote, IEnumerable<TItem>> _itemsOn;
   readonly Action<TNote, TItem> _add;
   readonly Action<TNote, TItem> _remove;
   readonly Func<IEnumerable<TItem>, IEnumerable<TItem>> _inOrder;
   readonly Func<TNote, TItem, bool> _accepts;

   /// <param name="name">The field's <see cref="IEditableField{TNote}.Name"/>: its path in the note as the corpus stores it.</param>
   /// <param name="label">What the note's editor shows above the set.</param>
   /// <param name="itemsOn">Reads the items of the set on a note.</param>
   /// <param name="add">Adds an item to the set on a note, and saves the note.</param>
   /// <param name="remove">Removes an item from the set on a note, and saves the note.</param>
   /// <param name="inOrder">Puts items in the order they have in the field's value.</param>
   /// <param name="changesHowSentencesParse">See <see cref="IEditableField{TNote}.ChangesHowSentencesParse"/>.</param>
   /// <param name="accepts">See <see cref="Accepts"/>. By default the set takes any item.</param>
   public EditableSetField(string name, string label, Func<TNote, IEnumerable<TItem>> itemsOn, Action<TNote, TItem> add, Action<TNote, TItem> remove, Func<IEnumerable<TItem>, IEnumerable<TItem>> inOrder, bool changesHowSentencesParse = false, Func<TNote, TItem, bool>? accepts = null)
      : base(name, label, changesHowSentencesParse)
   {
      _itemsOn = itemsOn;
      _add = add;
      _remove = remove;
      _inOrder = inOrder;
      _accepts = accepts ?? ((_, _) => true);
   }

   public bool HoldsEachItemOnce => true;

   /// <summary>
   /// Whether the set on <paramref name="note"/> can hold <paramref name="item"/> at all: some sets take only certain items, such as a vocab's perfect<br/>
   /// synonyms, which must be vocab that exist. Adding an item it doesn't accept fails.
   /// </summary>
   public bool Accepts(TNote note, TItem item) => _accepts(note, item);

   /// <summary>
   /// Adds <paramref name="item"/>, which the set must accept (<see cref="Accepts"/>), to the set on <paramref name="note"/>, as an edit of it<br/>
   /// (<see cref="EditingANote"/>), and saves the note.
   /// </summary>
   public void Add(TNote note, TItem item) => note.Edit(it => AddToTheEditedNote(it, item));

   /// <summary>Removes <paramref name="item"/> from the set on <paramref name="note"/>, as an edit of it (<see cref="EditingANote"/>), and saves the note.</summary>
   public void Remove(TNote note, TItem item) => note.Edit(it => _remove(it, item));

   public override IReadOnlyList<TItem> Read(TNote note) => [.. _inOrder(_itemsOn(note))];

   protected override void WriteToTheEditedNote(TNote note, IReadOnlyList<TItem> value)
   {
      var itemsNow = Read(note);
      foreach(var item in itemsNow.Except(value)) _remove(note, item);
      foreach(var item in value.Except(itemsNow)) AddToTheEditedNote(note, item);
   }

   void AddToTheEditedNote(TNote note, TItem item)
   {
      Contract.Argument.Assert(Accepts(note, item), () => $"{item} can't be added to \"{Label}\".");
      _add(note, item);
   }
}
