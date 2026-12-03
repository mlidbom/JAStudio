using System;
using System.IO;

namespace JAStudio.Core;

/// <summary>
/// Where JAStudio finds its files: the corpus checkout it works on, its user files, Anki's media folder. Each host says where they are: the<br/>
/// standalone and the headless JAStudio in the source checkout they were started on, and the specifications in folders of their own.
/// </summary>
public interface IEnvironmentPaths
{
   /// <summary>
   /// The checkout of JAStudio's source repository the JAStudio was started on, such as <c>C:\Dev\JAStudio</c>, whose code it runs. The standalone<br/>
   /// JAStudio's corpus checkout and user files are in it. The specifications' stand-in for it is a folder of their own.
   /// </summary>
   string SourceCheckoutDir { get; }
   string AnkiMediaDir { get; }
   string UserFilesDir { get; }
   string CorpusCheckoutDir { get; }
   string MediaDir { get; }

   /// <summary>
   /// The text-to-speech settings file: the tts-providers' keys and the chosen voices. Unless the environment says otherwise, in the user's profile,<br/>
   /// outside every repository, so that the keys are never committed: <c>%APPDATA%\JAStudio\text-to-speech.json</c>. See <c>dev_docs/text-to-speech.md</c>.
   /// </summary>
   /// <remarks>The specifications' environment has it in their own folder, where there is none, so they never read the user's keys, nor write over them.</remarks>
   string TextToSpeechSettingsFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "JAStudio", "text-to-speech.json");
}
