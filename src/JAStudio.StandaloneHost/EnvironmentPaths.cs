using System.IO;
using JAStudio.Anki.AnkisFunctions;
using JAStudio.Core;

namespace JAStudio.StandaloneHost;

/// <summary>
/// Where the standalone JAStudio finds things: in the source checkout it was started on, such as <c>C:\Dev\JAStudio</c>, the corpus checkout,<br/>
/// <c>corpus</c>, and its user files, <c>user-files</c>, such as the configuration, the window places and the workspace's state. Anki's media folder<br/>
/// is asked of the Anki that runs.
/// </summary>
sealed class EnvironmentPaths : IEnvironmentPaths
{
   readonly DirectoryInfo _sourceCheckout;
   readonly IAnkisMedia _ankisMedia;

   /// <param name="sourceCheckout">The source checkout the standalone JAStudio was started on.</param>
   /// <param name="ankisMedia">Anki's media, which says where its folder is.</param>
   public EnvironmentPaths(DirectoryInfo sourceCheckout, IAnkisMedia ankisMedia)
   {
      _sourceCheckout = sourceCheckout;
      _ankisMedia = ankisMedia;
      Directory.CreateDirectory(UserFilesDir);
   }

   public string SourceCheckoutDir => _sourceCheckout.FullName;

   /// <summary>The media folder of the collection Anki has open, asked of Anki each time: only importing reads it. It fails, as any call to Anki, while Anki can't be used.</summary>
   public string AnkiMediaDir => _ankisMedia.Folder;

   /// <summary>The user files, which git ignores: a new checkout has none until the standalone JAStudio starts on it, which makes the folder.</summary>
   public string UserFilesDir => Path.Combine(SourceCheckoutDir, "user-files");

   public string CorpusCheckoutDir => Path.Combine(SourceCheckoutDir, "corpus");
   public string MediaDir => Path.Combine(CorpusCheckoutDir, "media");
}
