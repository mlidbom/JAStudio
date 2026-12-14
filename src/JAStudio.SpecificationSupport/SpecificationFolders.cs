using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Compze.Threading;

namespace JAStudio.SpecificationSupport;

/// <summary>
/// Gives each specification a folder under this process's folder in <c>JAStudio.Specifications</c>. The specification deletes its own folder.<br/>
/// As an assembly fixture, it removes anything left when the last assembly finishes, even if the runner keeps the process alive.
/// </summary>
//todo:compze: Compze.xUnit could give specifications disposable temporary folders with assembly-run cleanup and a root chosen by the consumer.
//   Replace this fixture and its registration when Compze provides that lifetime.
public sealed class SpecificationFolders : IDisposable
{
   static readonly DirectoryInfo ProcessFolder = new(Path.Combine(Path.GetTempPath(), "JAStudio.Specifications",
                                                                  string.Create(CultureInfo.InvariantCulture, $"{Environment.ProcessId}-{Guid.NewGuid():N}")));
   static readonly IMonitor AssemblyLifetimes = IMonitor.New();
   static readonly HashSet<SpecificationFolders> RunningAssemblies = [];

   /// <summary>Starts an assembly's use of the process folder.</summary>
   public SpecificationFolders() => AssemblyLifetimes.Locked(() => RunningAssemblies.Add(this));

   /// <summary>Creates a fresh folder labelled with its <paramref name="purpose"/> so an interrupted run can be inspected.</summary>
   public static DirectoryInfo Create(string purpose) => ProcessFolder.CreateSubdirectory($"{purpose}-{Guid.NewGuid():N}");

   /// <summary>Deletes the specification's <paramref name="folder"/>, including read-only files such as git objects.</summary>
   public static void Delete(DirectoryInfo folder)
   {
      if(folder.Parent?.FullName != ProcessFolder.FullName)
         throw new ArgumentException($"The folder {folder.FullName} doesn't belong to this specification process.", nameof(folder));
      DeleteIncludingReadOnlyFiles(folder);
   }

   static void DeleteIncludingReadOnlyFiles(DirectoryInfo folder)
   {
      if(!Directory.Exists(folder.FullName)) return;
      var filesInTheFolder = new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = false };
      foreach(var file in folder.EnumerateFiles("*", filesInTheFolder))
         if(file.IsReadOnly) file.IsReadOnly = false;
      folder.Delete(recursive: true);
   }

   /// <summary>Deletes this process's folder when its last specification assembly has finished.</summary>
   public void Dispose() => AssemblyLifetimes.Locked(() =>
   {
      if(RunningAssemblies.Remove(this) && RunningAssemblies.Count == 0) DeleteIncludingReadOnlyFiles(ProcessFolder);
   });
}
