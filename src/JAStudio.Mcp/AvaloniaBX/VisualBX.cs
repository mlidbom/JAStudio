using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace JAStudio.Mcp.AvaloniaBX;

static class VisualBX
{
   extension(Visual @this)
   {
      /// <summary>
      /// The part of this visual, in its own coordinates, that isn't clipped away by what it's in, such as the part of a scrolled list or editor<br/>
      /// out of view, or by the edge of its window. Its width or height is 0 when all of the visual is clipped away.
      /// </summary>
      internal Rect VisiblePart
      {
         get
         {
            return @this.GetVisualAncestors().Where(it => it.ClipToBounds || it is TopLevel).Aggregate(new Rect(@this.Bounds.Size), ThePartWithin);

            Rect ThePartWithin(Rect visible, Visual clipping) =>
               clipping.TransformToVisual(@this) is {} toThisVisual ? visible.Intersect(new Rect(clipping.Bounds.Size).TransformToAABB(toThisVisual)) : visible;
         }
      }
   }
}
