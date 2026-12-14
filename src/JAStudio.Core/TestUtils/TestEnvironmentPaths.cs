using System.IO;

namespace JAStudio.Core.TestUtils;

/// <summary>
/// The user files, corpus and media of a specification's JAStudio, in the source checkout its specification owns.
/// </summary>
public class TestEnvironmentPaths : IEnvironmentPaths
{
   public TestEnvironmentPaths(DirectoryInfo sourceCheckout)
   {
      SourceCheckoutDir = sourceCheckout.FullName;
      Directory.CreateDirectory(UserFilesDir);
      Directory.CreateDirectory(CorpusCheckoutDir);
      Directory.CreateDirectory(MediaDir);
   }

   public string SourceCheckoutDir { get; }
   public string AnkiMediaDir => Path.Combine(SourceCheckoutDir, "anki_media");
   public string UserFilesDir => Path.Combine(SourceCheckoutDir, "user-files");
   public string CorpusCheckoutDir => Path.Combine(SourceCheckoutDir, "corpus");
   public string MediaDir => Path.Combine(CorpusCheckoutDir, "media");
   public string TextToSpeechSettingsFile => Path.Combine(UserFilesDir, "text-to-speech.json");
}
