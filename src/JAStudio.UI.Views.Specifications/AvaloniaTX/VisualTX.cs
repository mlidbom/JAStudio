using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace JAStudio.UI.Views.Specifications.AvaloniaTX;

static class VisualTX
{
   extension(Visual @this)
   {
      /// <summary>The one <typeparamref name="TControl"/> in this visual that shows <paramref name="text"/>, such as a button or a tab.</summary>
      internal TControl FindDescendantShowing<TControl>(string text) where TControl : Control =>
         @this.GetVisualDescendants().OfType<TControl>().Single(it => it.Shows(text));

      bool Shows(string text) => @this.GetVisualDescendants().OfType<TextBlock>().Any(it => it.Text == text && it.IsEffectivelyVisible);
   }
}
