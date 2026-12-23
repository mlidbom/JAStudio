using System;
using System.IO;
using System.Linq;

namespace JAStudio.SourceCheckouts;

/// <summary>
/// A checkout of JAStudio's source repository, such as <c>C:\Dev\JAStudio</c> or one of its linked worktrees: the folder holding<br/>
/// <c>JAStudio.slnx</c>, and where in it each thing is that JAStudio's programs and specifications look for, such as the corpus checkout.
/// </summary>
/// <remarks>
/// The one place in the code that knows the checkout's layout, so that moving a folder of it changes one member here.<br/>
/// The scripts in <c>dev_scripts</c> can't use it, and spell out the paths they need themselves.
/// </remarks>
public class SourceCheckout
{
   const string TheSolutionFile = "JAStudio.slnx";

   SourceCheckout(DirectoryInfo folder) => Folder = folder;

   /// <summary>The checkout's folder, the one holding <c>JAStudio.slnx</c>.</summary>
   public DirectoryInfo Folder { get; }

   /// <summary>The checkout in <paramref name="folder"/>, which must hold <c>JAStudio.slnx</c>.</summary>
   public static SourceCheckout In(DirectoryInfo folder) =>
      IsACheckout(folder)
         ? new SourceCheckout(folder)
         : throw new ArgumentException($"{folder.FullName} is no checkout of JAStudio's source repository: it has no {TheSolutionFile}.", nameof(folder));

   /// <summary>
   /// The checkout the running build was built in: the nearest folder holding <c>JAStudio.slnx</c> above the build's output folder. Such as the<br/>
   /// checkout whose specifications are running, which read the corpus checkout and the add-on's tests in it.
   /// </summary>
   /// <remarks>Found the first time it's asked for, as a build run elsewhere, such as the MCP gateway's, has no checkout above it.</remarks>
   public static SourceCheckout OfThisBuild => TheCheckoutOfThisBuild.Value;

   static readonly Lazy<SourceCheckout> TheCheckoutOfThisBuild = new(() => Above(new DirectoryInfo(AppContext.BaseDirectory)));

   static SourceCheckout Above(DirectoryInfo start)
   {
      for(var folder = start; folder != null; folder = folder.Parent)
         if(IsACheckout(folder)) return new SourceCheckout(folder);

      throw new InvalidOperationException($"No folder above {start.FullName} holds {TheSolutionFile}.");
   }

   static bool IsACheckout(DirectoryInfo folder) => folder.Exists && folder.EnumerateFiles(TheSolutionFile).Any();

   /// <summary>
   /// The corpus checkout: the corpus repository's submodule, <c>corpus</c>. In the main checkout it's the one Magnus's standalone JAStudio works<br/>
   /// on; in a linked worktree, the worktree's own, which git keeps a clone of the corpus repository of its own for. A linked worktree's is an<br/>
   /// empty folder until it's checked out: see <see cref="TheCorpusIsCheckedOut"/>.
   /// </summary>
   public DirectoryInfo CorpusCheckout => new(Path.Combine(Folder.FullName, "corpus"));

   /// <summary>
   /// Whether the <see cref="CorpusCheckout"/> is checked out. A submodule never checked out is an empty folder, as a new linked worktree's is,<br/>
   /// since nothing in the Definition of Done reads it: <see cref="HowToCheckOutTheCorpus"/>.
   /// </summary>
   public bool TheCorpusIsCheckedOut => Path.Exists(Path.Combine(CorpusCheckout.FullName, ".git"));

   /// <summary>What to do when the <see cref="CorpusCheckout"/> isn't checked out, said to whoever needs it: run the script that checks it out.</summary>
   public string HowToCheckOutTheCorpus => $"run dev_scripts/check-out-the-corpus.ps1 in {Folder.FullName}, which takes about a minute";

   /// <summary>The <see cref="CorpusCheckout"/>, which must be checked out: when it isn't, the exception says how to check it out.</summary>
   public DirectoryInfo CheckedOutCorpusCheckout =>
      TheCorpusIsCheckedOut
         ? CorpusCheckout
         : throw new InvalidOperationException($"The corpus isn't checked out in {CorpusCheckout.FullName}: {HowToCheckOutTheCorpus}.");

   /// <summary>
   /// JAStudio's user files in this checkout, <c>user-files</c>, which git ignores: the configuration, the window places and the workspace's<br/>
   /// state of the standalone JAStudio that starts on the checkout.
   /// </summary>
   public DirectoryInfo UserFiles => new(Path.Combine(Folder.FullName, "user-files"));

   /// <summary>The folder of the sproj <paramref name="sproj"/>, such as <c>JAStudio.HeadlessHost</c>: each sproj is a folder of <c>src</c>.</summary>
   public DirectoryInfo FolderOfTheSproj(string sproj) => new(Path.Combine(Folder.FullName, "src", sproj));

   /// <summary>The project file of the sproj <paramref name="sproj"/>, such as <c>JAStudio.HeadlessHost</c>, in its <see cref="FolderOfTheSproj"/>.</summary>
   public FileInfo ProjectFileOfTheSproj(string sproj) => new(Path.Combine(FolderOfTheSproj(sproj).FullName, $"{sproj}.csproj"));

   /// <summary>The Anki add-on's tests, <c>anki-addon/tests</c>, with the test collection the specifications read Anki's notes from.</summary>
   public DirectoryInfo TheAnkiAddOnsTests => new(Path.Combine(Folder.FullName, "anki-addon", "tests"));

   /// <summary>The checkout's Python environment, <c>venv</c>, which the add-on's tests run in.</summary>
   public DirectoryInfo PythonEnvironment => new(Path.Combine(Folder.FullName, "venv"));

   /// <summary>
   /// Whether this is the source repository's main checkout, such as <c>C:\Dev\JAStudio</c>, rather than one of its linked worktrees: the main<br/>
   /// checkout's <c>.git</c> is a folder, and a linked worktree's a file naming the folder git keeps for it.
   /// </summary>
   public bool IsTheMainCheckout => Directory.Exists(Path.Combine(Folder.FullName, ".git"));

   /// <summary>
   /// Where the worktrees of the corpus repository are kept, made from the <see cref="CorpusCheckout"/>: for <c>C:\Dev\JAStudio</c>,<br/>
   /// <c>C:\Dev\_worktrees\corpus</c>.
   /// </summary>
   /// <remarks>
   /// Where Cloyt would make them: in the folder Magnus chose for every repository's worktrees, which his backup leaves out, under the folder name<br/>
   /// of the repository's main checkout. That folder is a setting of Cloyt's, which JAStudio doesn't read: when he changes it, change it here.
   /// </remarks>
   public DirectoryInfo CorpusWorktreesFolder => new(Path.Combine(FolderItIsIn.FullName, "_worktrees", CorpusCheckout.Name));

   DirectoryInfo FolderItIsIn =>
      Folder.Parent ?? throw new InvalidOperationException($"The source checkout {Folder.FullName} is a drive's root, with no folder next to it to keep worktrees in.");
}
