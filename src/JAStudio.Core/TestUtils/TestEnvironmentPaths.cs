using System;
using System.IO;
using JAStudio.Core.SysUtils.IO;

namespace JAStudio.Core.TestUtils;

/// <summary>
/// Creates an isolated temporary directory tree for each test instance, which disposing it deletes: the specifications' JAStudio does, once its<br/>
/// services have stopped (<c>CollectionFactory.AppScope</c>).
/// </summary>
public class TestEnvironmentPaths : IEnvironmentPaths, IDisposable
{
   public TestEnvironmentPaths()
   {
      SourceCheckoutDir = Path.Combine(Path.GetTempPath(), $"JAStudio_test_{Guid.NewGuid():N}");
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

   /// <summary>Deletes the folder tree.</summary>
   public void Dispose()
   {
      var theFolderTree = new DirectoryInfo(SourceCheckoutDir);
      if(theFolderTree.Exists) theFolderTree.DeleteWithEverythingInIt();
   }
}
