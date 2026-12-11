using System.IO;
using JAStudio.Core;

namespace JAStudio.HeadlessHost;

/// <summary>
/// Where the headless JAStudio finds things: the notes and their media in the corpus checkout it was started with, which needn't be the source<br/>
/// checkout's own, and the user files in a copy of its own (<see cref="HeadlessUserFiles"/>), of the source checkout's.
/// </summary>
class HeadlessEnvironmentPaths : IEnvironmentPaths
{
   readonly HeadlessJAStudioSetup _setup;

   public HeadlessEnvironmentPaths(HeadlessJAStudioSetup setup) => _setup = setup;

   public string SourceCheckoutDir => _setup.SourceCheckout.Folder.FullName;

   /// <summary>The media folder of the Anki profile whose collection the headless JAStudio reads, in the profile's folder, as Anki keeps it.</summary>
   public string AnkiMediaDir => Path.Combine(_setup.AnkiProfileFolder.FullName, "collection.media");

   public string UserFilesDir => HeadlessUserFiles.Folder.FullName;
   public string CorpusCheckoutDir => _setup.CorpusFolder.FullName;
   public string MediaDir => Path.Combine(CorpusCheckoutDir, "media");

   /// <summary>
   /// In the headless JAStudio's own user files, where there is none: it never reads Magnus's keys, so it calls no tts-provider with them, and a TTS<br/>
   /// dialog it opens, such as for <c>render_window</c>, offers none.
   /// </summary>
   public string TextToSpeechSettingsFile => Path.Combine(UserFilesDir, "text-to-speech.json");
}
