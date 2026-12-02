using System;
using System.IO;
using JAStudio.Core.SysUtils.IO;

namespace JAStudio.Core.TestUtils;

/// <summary>
/// Creates an isolated temporary directory tree for each test instance, which disposing it deletes: the specifications do, once the JAStudio's<br/>
/// container is disposed.
/// </summary>
public class TestEnvironmentPaths : IEnvironmentPaths, IDisposable
{
   public TestEnvironmentPaths()
   {
      AddonRootDir = Path.Combine(Path.GetTempPath(), $"JAStudio_test_{Guid.NewGuid():N}");
      Directory.CreateDirectory(UserFilesDir);
      Directory.CreateDirectory(DatabaseDir);
      Directory.CreateDirectory(MediaDir);
   }

   public string AddonRootDir { get; }
   public string AnkiMediaDir => Path.Combine(AddonRootDir, "anki_media");
   public string UserFilesDir => Path.Combine(AddonRootDir, "user_files");
   public string DatabaseDir => Path.Combine(AddonRootDir, "jas_database");
   public string MediaDir => Path.Combine(DatabaseDir, "media");
   public string TextToSpeechSettingsFile => Path.Combine(UserFilesDir, "text-to-speech.json");

   /// <summary>Deletes the folder tree.</summary>
   public void Dispose()
   {
      var addonRoot = new DirectoryInfo(AddonRootDir);
      if(addonRoot.Exists) addonRoot.DeleteWithEverythingInIt();
   }
}
