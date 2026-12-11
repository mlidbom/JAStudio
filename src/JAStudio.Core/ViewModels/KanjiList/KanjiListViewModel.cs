using System.Collections.Generic;
using System.Linq;

namespace JAStudio.Core.ViewModels.KanjiList;

public class KanjiListViewModel
{
   public IReadOnlyList<KanjiViewModel> KanjiList { get; }

   public KanjiListViewModel(IReadOnlyList<KanjiViewModel> kanjiList) => KanjiList = kanjiList;

   public override string ToString()
   {
      return string.Join("\n", KanjiList.Select(kan => kan.ToString()));
   }
}
