using System;
using System.Collections.Generic;
using System.Linq;
using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using Compze.Teventive.MemoryImageStateStore;

namespace JAStudio.Core.Note.Collection;

/// <summary>
/// One of the memory image state store's indexes of the notes, such as vocab by form, as a collection reads it: the notes filed under a key, as they are<br/>
/// now, each lookup passed through the collection's <see cref="LookupRecorder{TNote}"/>. The store keeps the index as units of work commit,<br/>
/// filing each note under the keys its declaration where the store is composed gives (<see cref="VocabIndexes.DeclareIn"/>).
/// </summary>
/// <remarks>
/// The store's index is resolved at the first lookup, not when the collection is built: resolving it builds the store, which resolves its<br/>
/// storage, and a host may only know where the corpus is once it has started.
/// </remarks>
sealed class NoteIndex<TNote, TKey>
   where TNote : JPNote
   where TKey : notnull
{
   readonly Lazy<ITaggregateIndex<TNote, TKey>> _index;
   readonly LookupRecorder<TNote> _lookupRecorder;

   public NoteIndex(IRootResolver resolver, LookupRecorder<TNote> lookupRecorder)
   {
      _index = new Lazy<ITaggregateIndex<TNote, TKey>>(resolver.Resolve<ITaggregateIndex<TNote, TKey>>);
      _lookupRecorder = lookupRecorder;
   }

   /// <summary>
   /// The notes filed under <paramref name="key"/>, as they are now, inside a unit of work as it has changed them, in the order of their ids.
   /// </summary>
   /// <remarks>
   /// The store's index gives them in no particular order, and JAStudio puts them in one, so that what a lookup gives is a function of the notes'<br/>
   /// state alone, and a full rebuild reproduces the corpus exactly. Two things depend on it: what takes the first of several, as the tokenizer's<br/>
   /// godan check does (<see cref="LanguageServices.JanomeEx.Tokenizing.PreProcessingStage.WordInfo"/>), and the order a sentence's parsing result<br/>
   /// stores the vocab matched to one form in. The id order is the order the corpus's notes load in, which the corpus was built with.
   /// </remarks>
   public IReadOnlyList<TNote> NotesWith(TKey key)
   {
      List<TNote> notes = [.. _index.Value.Lookup(key).Select(it => it.Current)];
      if(notes.Count > 1) notes.Sort(InTheOrderOfTheirIds);
      return _lookupRecorder.LookedUp(notes);
   }

   static int InTheOrderOfTheirIds(TNote one, TNote other) => one.Id.Value.CompareTo(other.Id.Value);

   /// <summary>Whether any note is filed under <paramref name="key"/>.</summary>
   public bool HasNotesWith(TKey key) => _index.Value.Lookup(key).Count > 0;
}
