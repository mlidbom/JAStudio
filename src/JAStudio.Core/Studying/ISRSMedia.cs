using System.Collections.Generic;
using JAStudio.Core.Storage.Media;

namespace JAStudio.Core.Studying;

/// <summary>
/// The media of the SRS, the spaced repetition system: its own copies of the files its study-notes reference, which it plays as a card is studied,<br/>
/// and which its own sync takes to the student's other devices. In Anki, the files in its media folder. JAStudio keeps its media in the media<br/>
/// layer, and gives the spaced repetition system a copy of each file a study-note it writes references (<see cref="SRSSync"/>). JAStudio running<br/>
/// without a spaced repetition system has none (<see cref="NoSRSMedia"/>).
/// </summary>
/// <remarks>
/// review-naming:studying: ISRSMedia is Claude's (2026-11-15), named as <see cref="ISRSWindows"/> is. Until then the UI copied the file into Anki's<br/>
/// media folder itself, through the Anki integration. Until 2026-12-11 using a TTS attempt gave Anki its copy at once, which failed while Anki<br/>
/// wasn't running: since then a sync gives it.
/// </remarks>
public interface ISRSMedia
{
   /// <summary>
   /// Gives the spaced repetition system a copy of each of <paramref name="files"/>, files in the media layer, that it hasn't a file by that name<br/>
   /// of, under the file's own name, by which a study-note references it. A file it has by that name already is taken to be the same: JAStudio's<br/>
   /// files are named so that no two differ by one name, as a TTS file is named by its voice and a unique id. It fails when the spaced repetition<br/>
   /// system would keep a copy under another name.
   /// </summary>
   void AddTheFilesItLacks(IReadOnlyCollection<AudioAttachment> files);
}
