using System.Collections.Generic;
using System.IO;
using System.Linq;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Core.Storage;
using JAStudio.Mcp.Tools.Reloading;
using ModelContextProtocol.Protocol;

// ReSharper disable InconsistentNaming

namespace JAStudio.Mcp.Specifications.Tools.Reloading;

/// <summary>
/// The corpus repository has committed files for the vocab 行く and 来る on the branch checked out. The branch <c>ahead</c> is one commit ahead of<br/>
/// it, in which 行く's file changed.
/// </summary>
public abstract class When_fast_forwarding_the_corpus_checkout : CorpusRepositorySpecification
{
   const string BranchAhead = "ahead";
   protected string CommitBefore { get; }
   protected string CommitOfTheBranchAhead { get; }
   protected VocabNote Vocab来る { get; }

   protected When_fast_forwarding_the_corpus_checkout()
   {
      var vocab行く = CreateVocab("行く", "to go", "いく");
      Vocab来る = CreateVocab("来る", "to come", "くる");
      CommitBefore = CommitEverything();

      Git("checkout", "--quiet", "-b", BranchAhead);
      Write(FileOf(vocab行く), TheFileOf(vocab行く, withTheAnswer: "to walk"));
      CommitOfTheBranchAhead = CommitEverything("行く changed");
      Git("checkout", "--quiet", "-");
   }

   /// <summary>The file of <paramref name="vocab"/> as JAStudio writes it, had its answer been changed to <paramref name="withTheAnswer"/>.</summary>
   string TheFileOf(VocabNote vocab, string withTheAnswer)
   {
      var serializer = GetService<NoteSerializer>();
      var copy = serializer.DeserializeVocab(serializer.Serialize(vocab));
      copy.SetCorpusAnswer(withTheAnswer);
      return serializer.Serialize(copy);
   }

   protected CallToolResult FastForwardTo(string commit) =>
      CallTool("fast_forward_the_corpus_checkout", new Dictionary<string, object?> { ["commit"] = commit });

   protected CallToolResult FastForwardFetchingFrom(DirectoryInfo otherClone, string commit) =>
      CallTool("fast_forward_the_corpus_checkout", new Dictionary<string, object?> { ["commit"] = commit, ["fetchingItFrom"] = otherClone.FullName });

   public class to_a_branch_ahead_of_the_checkouts_head : When_fast_forwarding_the_corpus_checkout
   {
      readonly FastForwardResult _result;

      public to_a_branch_ahead_of_the_checkouts_head() => _result = ResultOf<FastForwardResult>(FastForwardTo(BranchAhead));

      [XF] public void the_checkout_is_at_the_commit_of_the_branch() => HeadCommit().Must().Be(CommitOfTheBranchAhead);
      [XF] public void the_commit_before_is_reported() => _result.CommitBefore.Must().Be(CommitBefore);
      [XF] public void the_commit_after_is_reported() => _result.CommitAfter.Must().Be(CommitOfTheBranchAhead);
      [XF] public void the_vocab_whose_file_changed_is_the_one_note_listed() => _result.ChangedNotes.Vocab.Notes.Select(it => it.Question).Must().SequenceEqual(["行く"]);
   }

   /// <summary>A clone of the corpus repository, as a linked worktree has, in which 来る's file changed in a commit made with no branch.</summary>
   public class to_a_commit_made_in_another_clone_fetching_it_from_there : When_fast_forwarding_the_corpus_checkout
   {
      readonly string _commitInTheOtherClone;
      readonly FastForwardResult _result;

      public to_a_commit_made_in_another_clone_fetching_it_from_there()
      {
         var otherClone = new DirectoryInfo(Path.Combine(GetService<IEnvironmentPaths>().SourceCheckoutDir, "another-corpus-clone"));
         Git("clone", "--quiet", ".", otherClone.FullName);
         Git("-C", otherClone.FullName, "checkout", "--quiet", "--detach");
         File.WriteAllText(Path.Combine(otherClone.FullName, Path.GetRelativePath(GetService<IEnvironmentPaths>().CorpusCheckoutDir, FileOf(Vocab来る).FullName)), TheFileOf(Vocab来る, withTheAnswer: "to arrive"));
         Git("-C", otherClone.FullName, "-c", "user.name=Specification", "-c", "user.email=specification@localhost", "commit", "--quiet", "--all", "--message", "来る changed");
         _commitInTheOtherClone = Git("-C", otherClone.FullName, "rev-parse", "HEAD").Trim();

         _result = ResultOf<FastForwardResult>(FastForwardFetchingFrom(otherClone, _commitInTheOtherClone));
      }

      [XF] public void the_checkout_is_at_the_commit_made_in_the_other_clone() => HeadCommit().Must().Be(_commitInTheOtherClone);
      [XF] public void the_vocab_whose_file_changed_is_the_one_note_listed() => _result.ChangedNotes.Vocab.Notes.Select(it => it.Question).Must().SequenceEqual(["来る"]);
   }

   /// <summary>Since the branch <c>ahead</c> was made, 来る's file changed in a commit on the branch checked out, so <c>ahead</c> isn't ahead of it.</summary>
   public class to_a_branch_that_is_not_ahead_of_the_checkouts_head : When_fast_forwarding_the_corpus_checkout
   {
      readonly string _commitOfTheCheckout;
      readonly CallToolResult _result;

      public to_a_branch_that_is_not_ahead_of_the_checkouts_head()
      {
         Write(FileOf(Vocab来る), TheFileOf(Vocab来る, withTheAnswer: "to arrive"));
         _commitOfTheCheckout = CommitEverything("来る changed");

         _result = FastForwardTo(BranchAhead);
      }

      [XF] public void the_tool_fails() => _result.IsError.Must().Be(true);
      [XF] public void the_failure_is_gits_refusal_to_fast_forward() => TextOf(_result).Must().Contain("Not possible to fast-forward");
      [XF] public void the_checkout_stays_at_its_commit() => HeadCommit().Must().Be(_commitOfTheCheckout);
      [XF] public void the_collection_holds_its_notes_again() => GetService<JPCollection>().Vocab.All().Count.Must().Be(2);
   }
}
