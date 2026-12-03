using System;
using System.IO;

namespace JAStudio.Core;

/// <summary>JAStudio's assemblies as files on disk: where they were loaded from.</summary>
public static class JAStudiosAssemblies
{
   /// <summary>
   /// The folder JAStudio's assemblies were loaded from, all of them from the same one. It also holds the files that the build copies next to<br/>
   /// them, such as the tokenizer's dictionary.
   /// </summary>
   /// <remarks>
   /// It's where to look for such files, never the current directory, which is the one JAStudio was started in. It was also where to look while<br/>
   /// JAStudio ran inside Anki, until 2026-12-02, when Python hosted .NET and <see cref="AppContext.BaseDirectory"/> was empty.
   /// </remarks>
   /// <remarks>
   /// A .NET host or web application has to be given it as its content root, for the same reason: left to itself it takes the current directory.<br/>
   /// Inside Anki, which Windows' Start menu starts in the system directory, it took <see cref="AppContext.BaseDirectory"/> instead, and then failed<br/>
   /// to build, with "The path must be absolute".
   /// </remarks>
   public static DirectoryInfo Folder => new(Path.GetDirectoryName(typeof(JAStudiosAssemblies).Assembly.Location)
                                          ?? throw new InvalidOperationException("JAStudio's assemblies weren't loaded from files."));
}
