using System;
using System.Collections.Generic;
using System.Linq;
using JAStudio.Core.LanguageServices.JamdictEx;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Tagging;

namespace JAStudio.Core.Note.Vocabulary;

public class VocabNoteFactory
{
   readonly DictLookup _dictLookup;
   readonly JPCollection _collection;

   internal VocabNoteFactory(DictLookup dictLookup, JPCollection collection)
   {
      _dictLookup = dictLookup;
      _collection = collection;
   }

   /// <summary>
   /// Creates a vocab from the dictionary's entry for <paramref name="question"/>, tagged <see cref="Tags.Source.Jamdict"/>,<br/>
   /// or, when the dictionary has none, an empty vocab of our own, tagged <see cref="Tags.Source.Jastudio"/>, for Magnus or Claude to fill in.
   /// </summary>
   public VocabNote CreateWithDictionary(string question)
   {
      var lookupResult = _dictLookup.LookupWord(question);
      if(!lookupResult.FoundWords())
      {
         return Create(question, "", [], it => it.Tags.Set(Tags.Source.Jastudio));
      }

      var created = Create(question, lookupResult.FormatAnswer(), lookupResult.Readings(), it => it.Tags.Set(Tags.Source.Jamdict));
      created.Edit(it => it.UpdateGeneratedData());
      return created.Reference().Current;
   }

   /// <summary>Creates a vocab in the collection, in a unit of work, whose answer, <paramref name="sourceAnswer"/>, is its source's, such as the dictionary's.</summary>
   public VocabNote Create(string question, string sourceAnswer, IReadOnlyList<string> readings, Action<VocabNote>? initializer = null) => _collection.InAUnitOfWork(unitOfWork =>
   {
      var vocab = unitOfWork.Create<VocabNote>();
      vocab.CreateWithTheQuestion(question);
      vocab.SourceData.SetAnswer(sourceAnswer);
      vocab.SetReadings(readings);
      initializer?.Invoke(vocab);
      FillFromTheDictionaryIfItHasNoPartsOfSpeech(vocab);
      return vocab;
   });

   /// <summary>
   /// Gives a new vocab that has no parts of speech the dictionary's, and decides it as usually written in kana where the dictionary says so.<br/>
   /// Only when the vocab is created, so a vocab whose parts of speech are later removed keeps none: "Repopulate parts of speech" fills them again by hand.
   /// </summary>
   void FillFromTheDictionaryIfItHasNoPartsOfSpeech(VocabNote note)
   {
      if(note.PartsOfSpeech.All().Any()) return;

      if(_dictLookup.LookupVocabWordOrName(note).IsUk()) note.UsuallyWrittenInKana.DecideAsYesUnlessDecided();
      note.PartsOfSpeech.SetAutomaticallyFromDictionary();
   }

   /// <summary>
   /// Creates a vocab whose answer, <paramref name="corpusAnswer"/>, is the corpus's own: a vocab of our own, which came from no source,<br/>
   /// tagged <see cref="Tags.Source.Jastudio"/>.
   /// </summary>
   public VocabNote CreateWithCorpusAnswer(string question, string corpusAnswer, IReadOnlyList<string> readings, Action<VocabNote>? initializer = null)
   {
      var note = Create(question, "", readings, initializer);
      note.Edit(it =>
      {
         it.SetCorpusAnswer(corpusAnswer);
         it.Tags.Set(Tags.Source.Jastudio);
      });
      return note.Reference().Current;
   }
}
