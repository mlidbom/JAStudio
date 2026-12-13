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
}
