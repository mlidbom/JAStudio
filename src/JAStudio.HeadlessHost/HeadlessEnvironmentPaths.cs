using System;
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

   /// <summary>
   /// The media folder of the Anki profile whose collection the headless JAStudio reads, in the profile's folder, as Anki keeps it. Only importing<br/>
   /// asks for it, which the headless JAStudio refuses: it fails when the headless JAStudio was started with no Anki profile.
   /// </summary>
   public string AnkiMediaDir => _setup.AnkiProfileFolder is {} ankiProfileFolder
                                    ? Path.Combine(ankiProfileFolder.FullName, "collection.media")
                                    : throw new InvalidOperationException("The headless JAStudio was started with no Anki profile, so it has no Anki media folder.");

   public string UserFilesDir => HeadlessUserFiles.Folder.FullName;
   public string CorpusCheckoutDir => _setup.CorpusFolder.FullName;
   public string MediaDir => Path.Combine(CorpusCheckoutDir, "media");

   /// <summary>
   /// In the headless JAStudio's own user files, where there is none: it never reads Magnus's keys, so it calls no tts-provider with them, and a TTS<br/>
   /// dialog it opens, such as for <c>render_window</c>, offers none.
   /// </summary>
   public string TextToSpeechSettingsFile => Path.Combine(UserFilesDir, "text-to-speech.json");
}
