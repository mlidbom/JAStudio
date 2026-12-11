using System.Collections.Generic;

namespace JAStudio.Core.Studying;

/// <summary>
/// The own windows of the SRS, the spaced repetition system, such as Anki's browser and previewer, while Anki runs beside JAStudio: JAStudio opens<br/>
/// notes in them. JAStudio running without a spaced repetition system has none (<see cref="NoSRSWindows"/>), and offers the commands that open<br/>
/// notes in them only while there is one (<see cref="SRSAvailability"/>). While Anki can't be used, as while it isn't running, they fail with<br/>
/// <see cref="SRSCannotBeUsedNowException"/>, changing nothing.
/// </summary>
/// <remarks>
/// review-naming:studying: ISRSWindows was IAnkiWindows (Claude, 2026-11-15). The same day its browser and previewer went from opening on a<br/>
/// search in Anki's search syntax to opening on study-notes by id, which left the syntax to the Anki integration. Until 2026-12-11 JAStudio also<br/>
/// showed its passing messages in them, in Anki's tooltip, and had them draw their cards again once its collection had loaded.
/// </remarks>
public interface ISRSWindows
{
   /// <summary>
   /// Opens the spaced repetition system's browser, in Anki its browser, on the study-notes with the ids <paramref name="studyNoteIds"/>, of which<br/>
   /// there is at least one, and on no others. Anki's previewer opens with its browser.
   /// </summary>
   void OpenTheBrowserOn(IReadOnlyCollection<long> studyNoteIds);

   /// <summary>Opens the spaced repetition system's previewer on the study-note with the id <paramref name="studyNoteId"/>: in Anki, its browser on it, and the previewer.</summary>
   void OpenThePreviewerOn(long studyNoteId);
}
