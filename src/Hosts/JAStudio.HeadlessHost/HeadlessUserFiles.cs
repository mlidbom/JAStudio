using System;
using System.IO;

namespace JAStudio.HeadlessHost;

/// <summary>
/// The headless JAStudio's own user files: a copy of the source checkout's user files, made as it starts, beside the copy of its build output it runs<br/>
/// from. It reads them as the standalone JAStudio reads its own, such as the configuration, but what it writes, such as where its windows<br/>
/// were, stays in the copy, apart from the live JAStudio's.
/// </summary>
/// <remarks>
/// The source checkout's user files are the standalone JAStudio's: the window places and the workspace's state, its tabs and its search, are saved there.<br/>
/// Rendering the headless JAStudio's windows would otherwise move Magnus's windows, and change his workspace, the next time Anki starts.
/// </remarks>
static class HeadlessUserFiles
{
   public static DirectoryInfo Folder => new(Path.Combine(AppContext.BaseDirectory, "user-files"));

   /// <summary>
   /// Replaces <see cref="Folder"/> with a copy of the user files of <paramref name="sourceCheckout"/>, or with an empty folder where it has none, as<br/>
   /// a checkout has none until a standalone JAStudio has started on it.
   /// </summary>
   public static void ReplaceWithACopyOfTheUserFilesOf(DirectoryInfo sourceCheckout)
   {
      var folder = Folder;
      if(folder.Exists) folder.Delete(recursive: true);
      var theCheckoutsUserFiles = new DirectoryInfo(Path.Combine(sourceCheckout.FullName, "user-files"));
      if(theCheckoutsUserFiles.Exists) CopyEverything(theCheckoutsUserFiles, folder);
      else folder.Create();
   }

   static void CopyEverything(DirectoryInfo from, DirectoryInfo to)
   {
      to.Create();
      foreach(var file in from.EnumerateFiles()) file.CopyTo(Path.Combine(to.FullName, file.Name));
      foreach(var subfolder in from.EnumerateDirectories()) CopyEverything(subfolder, new DirectoryInfo(Path.Combine(to.FullName, subfolder.Name)));
   }
}
