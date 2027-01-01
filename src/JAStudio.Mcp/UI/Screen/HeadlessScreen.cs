using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using JAStudio.Core.UI;
using Testalonia;

namespace JAStudio.Mcp.UI.Screen;

/// <summary>
/// The screen of the headless JAStudio: the windows and popups on its <see cref="IDesktop"/>, as the screen-tools<br/>
/// (<see cref="JAStudio.Mcp.Tools.Screen.ScreenTools"/>) show them to Claude, each with its controls named by refs.
/// </summary>
/// <remarks>Used on the UI thread only.</remarks>
public sealed class HeadlessScreen
{
   readonly IDesktop _desktop;

   internal HeadlessScreen(IDesktop desktop) => _desktop = desktop;

   /// <summary>The refs the screen-tools name its controls by.</summary>
   public ControlRefs Refs { get; } = new();

   /// <summary>Everything the screen shows, windows and popups, each a <see cref="TopLevel"/>, from the one in front to the one at the back.</summary>
   public IReadOnlyList<TopLevel> TopLevelsFromTheFront => _desktop.TopLevels;

   /// <summary>The control the keyboard's input goes to, or null when none has it.</summary>
   public Control? ControlWithTheKeyboard => _desktop.ActiveWindow?.FocusManager.GetFocusedElement() as Control;

   /// <summary>The window or popup on the screen that <paramref name="topLevelRef"/> names, or an exception saying it names none.</summary>
   public TopLevel TopLevelWithRef(ControlRef topLevelRef) =>
      Refs.ControlWithRef(topLevelRef) is TopLevel topLevel && TopLevelsFromTheFront.Contains(topLevel)
         ? topLevel
         : throw new ArgumentException($"{topLevelRef} is no window or popup on the screen: render_the_screen lists them.", nameof(topLevelRef));

   /// <summary>Where on the screen <paramref name="topLevel"/> is, in the screen's pixels.</summary>
   public static PixelRect PlaceOf(TopLevel topLevel) => new(topLevel.PointToScreen(default), PixelSize.FromSize(topLevel.ClientSize, topLevel.RenderScaling));

   /// <summary>The part of the screen the windows and popups cover, in the screen's pixels, which <see cref="Render"/> shows, or null when nothing is open.</summary>
   public PixelRect? AreaShown => TopLevelsFromTheFront.Select(PlaceOf).Aggregate((PixelRect?)null, (area, place) => area?.Union(place) ?? place);

   /// <summary>
   /// The <see cref="AreaShown"/> as an image, once the UI has handled what was started: each window and popup drawn where it is, the ones in front<br/>
   /// over the ones behind, each window with an outline.
   /// </summary>
   public PngImage Render()
   {
      using var screenshot = _desktop.CaptureScreenshot();
      return screenshot.ToPngImage();
   }
}
