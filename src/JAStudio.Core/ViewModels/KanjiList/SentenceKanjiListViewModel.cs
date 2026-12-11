using System.Collections.Generic;
using System.Linq;
using JAStudio.Core.Note.Collection;

namespace JAStudio.Core.ViewModels.KanjiList;

public class SentenceKanjiListViewModel
{
   readonly KanjiCollection _kanji;
   internal SentenceKanjiListViewModel(KanjiCollection kanji) => _kanji = kanji;

   public KanjiListViewModel Create(IEnumerable<string> kanji)
   {
      var kanjiNotes = _kanji.WithAnyKanjiIn(kanji);
      var kanjiViewModels = kanjiNotes.Select(note => new KanjiViewModel(note)).ToList();
      return new KanjiListViewModel(kanjiViewModels);
   }
}
