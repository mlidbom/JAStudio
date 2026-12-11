using System;

namespace JAStudio.Anki.AnkisFunctions;

/// <summary>
/// Anki's own windows, its reviewer, browser and previewer: one group of the functions JAStudio calls in Anki (see <see cref="IAnkisNotes"/> for<br/>
/// the groups). Each call returns at once: Anki does the work on its own UI thread afterwards.
/// </summary>
public interface IAnkisWindows
{
   /// <summary>
   /// Opens Anki's browser, if it isn't open, and runs <paramref name="search"/> in it, a search in Anki's search syntax. Its previewer opens<br/>
   /// with it, on what the search finds (Magnus, 2026-11-15: "Keep"). The add-on's <c>browser_execute_lookup</c>.
   /// </summary>
   void OpenTheBrowserOn(string search);

   /// <summary>
   /// As <see cref="OpenTheBrowserOn"/>, which opens the previewer too: the two do the same today. The add-on's<br/>
   /// <c>browser_execute_lookup_and_show_previewer</c>.
   /// </summary>
   void OpenTheBrowserAndThePreviewerOn(string search);

   /// <summary>Shows <paramref name="message"/> in Anki's tooltip for <paramref name="shownFor"/>. The add-on's <c>ui_show_tooltip</c>.</summary>
   /// <remarks>
   /// todo: remove it, with the add-on's ui_show_tooltip, once the branch unidic has merged main (jastudio-owner-rep, 2026-12-11). JAStudio on main<br/>
   /// no longer calls it, since its passing messages show in its workspace: only the specifications of the calls over HTTP do. The JAStudio Magnus<br/>
   /// runs from worktree_1, on unidic, still calls it, and his Anki loads the add-on from the main checkout.
   /// </remarks>
   void ShowATooltip(string message, TimeSpan shownFor);

   /// <summary>Has Anki's reviewer, previewer and browser draw what they show again, so that it shows the notes as they are now. The add-on's <c>ui_refresh</c>.</summary>
   /// <remarks>
   /// todo: remove it, with the add-on's ui_refresh, once the branch unidic has merged main (jastudio-owner-rep, 2026-12-11). JAStudio on main no<br/>
   /// longer calls it: only the specifications of the calls over HTTP do. The JAStudio Magnus runs from worktree_1, on unidic, may still, and his<br/>
   /// Anki loads the add-on from the main checkout.
   /// </remarks>
   void Refresh();
}
