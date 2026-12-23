using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Compze.Threading.Tasks;
using JAStudio.SourceCheckouts;

namespace JAStudio.Mcp.Gateway.Headless;

/// <summary>
/// The corpus checkout the headless JAStudio works on unless told otherwise. In a linked worktree of the source repository, the worktree's own<br/>
/// <see cref="SourceCheckout.CorpusCheckout"/>, at the commit its branch records. In the main checkout, whose corpus checkout Magnus's<br/>
/// standalone JAStudio works on, a git worktree of the corpus repository of its own.
/// </summary>
static class DefaultHeadlessCorpusFolder
{
   /// <summary>The corpus checkout a headless JAStudio built from <paramref name="sourceCheckout"/> works on unless told otherwise.</summary>
   public static async Task<DirectoryInfo> OfAsync(SourceCheckout sourceCheckout, CancellationToken cancellationToken) =>
      sourceCheckout.IsTheMainCheckout
         ? await TheMainCheckoutsHeadlessCorpusWorktreeAsync(sourceCheckout, cancellationToken).caf()
         : TheLinkedWorktreesCorpusCheckout(sourceCheckout);

   /// <summary>A linked worktree's <see cref="SourceCheckout.CorpusCheckout"/>, which must be checked out.</summary>
   static DirectoryInfo TheLinkedWorktreesCorpusCheckout(SourceCheckout sourceCheckout) =>
      sourceCheckout.TheCorpusIsCheckedOut
         ? sourceCheckout.CorpusCheckout
         : throw new InvalidOperationException($"This worktree's corpus checkout, {sourceCheckout.CorpusCheckout.FullName}, isn't checked out: {sourceCheckout.HowToCheckOutTheCorpus}, or start the headless JAStudio with a corpusFolder.");

   /// <summary>
   /// The main checkout's headless corpus checkout: a git worktree of the <see cref="SourceCheckout.CorpusCheckout"/> of its own, so that the<br/>
   /// headless JAStudio never writes to the checkout Magnus's standalone JAStudio works on. It is in the<br/>
   /// <see cref="SourceCheckout.CorpusWorktreesFolder"/>: for <c>C:\Dev\JAStudio</c>, <c>C:\Dev\_worktrees\corpus\headless-corpus</c>.
   /// </summary>
   /// <remarks>
   /// It's created the first time it's needed, at the commit the corpus repository has checked out, and after that left as the work leaves it:<br/>
   /// moving it is a git operation like any other.
   /// </remarks>
   static async Task<DirectoryInfo> TheMainCheckoutsHeadlessCorpusWorktreeAsync(SourceCheckout sourceCheckout, CancellationToken cancellationToken)
   {
      var worktree = new DirectoryInfo(Path.Combine(sourceCheckout.CorpusWorktreesFolder.FullName, "headless-corpus"));
      if(!worktree.Exists)
      {
         await ChildProcesses.RunToCompletionAsync(new CommandLine("git", ["-C", sourceCheckout.CorpusCheckout.FullName, "worktree", "add", "--detach", "--quiet", worktree.FullName, "HEAD"]),
                                                   sourceCheckout.Folder,
                                                   cancellationToken).caf();
      }

      return worktree;
   }
}
