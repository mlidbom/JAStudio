using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using JAStudio.Mcp.Corpus;

namespace JAStudio.Mcp.Tools.Corpus.JsonDiffs;

/// <summary>
/// How the note files that differ between two versions of the corpus differ as parsed JSON, the case of property names ignored, each file compared<br/>
/// by <see cref="JsonComparisonIgnoringTheCaseOfPropertyNames"/>: what <see cref="CorpusTools.DiffTheNoteFilesAsJson"/> reports.
/// </summary>
/// <param name="From">The version compared from: a commit, by its hash.</param>
/// <param name="To">The version compared to: a commit, by its hash, or the working tree, the checkout's files as they are now.</param>
/// <param name="NoteFilesInFrom">How many note files <paramref name="From"/> has: for a rewrite of every file, as many as <paramref name="NoteFilesWhoseTextDiffers"/>.</param>
/// <param name="NoteFilesWhoseTextDiffers">How many note files' texts differ between the versions, those added and deleted included.</param>
/// <param name="NoteFilesTheSameAsJson">How many of the files whose texts differ are the same as parsed JSON, the case of property names ignored.</param>
/// <param name="NoteFilesWithDifferences">How many files both versions have differ as parsed JSON, the case of property names ignored.</param>
/// <param name="DistinctPathsWithDifferences">How many paths, each with a kind of difference, <paramref name="DifferencesByPath"/> would list if it listed all.</param>
/// <param name="DifferencesByPath">
/// Each path in the files where values differ, with array indexes left out, such as <c>Forms[].Text</c>, and each kind of difference there, with how<br/>
/// many files and how many times, and the first file's difference: those in the most files first, at most as many as asked for.
/// </param>
/// <param name="FirstDifferences">The first differences, file by file, at most as many as asked for.</param>
/// <param name="DistinctPropertyNameCaseChanges">How many spellings <paramref name="PropertyNamesWhoseCaseChanged"/> would list if it listed all.</param>
/// <param name="PropertyNamesWhoseCaseChanged">
/// Each property name spelled in another case, as before and after, with how many files and a path it's at: those in the most files first, at most<br/>
/// as many as asked for. Not counted as differences, and listed so that what the case ignored is seen, such as a dictionary key whose case changed.
/// </param>
public partial record NoteFilesJsonDiff(
   string From,
   string To,
   int NoteFilesInFrom,
   int NoteFilesWhoseTextDiffers,
   int NoteFilesTheSameAsJson,
   int NoteFilesWithDifferences,
   NoteFilesListed NoteFilesAdded,
   NoteFilesListed NoteFilesDeleted,
   int DistinctPathsWithDifferences,
   IReadOnlyList<JsonDifferencesAtAPath> DifferencesByPath,
   IReadOnlyList<NoteFileJsonDifference> FirstDifferences,
   int DistinctPropertyNameCaseChanges,
   IReadOnlyList<PropertyNameCaseChangeCount> PropertyNamesWhoseCaseChanged)
{
   /// <summary>Compares each of <paramref name="noteFiles"/> as parsed JSON, one at a time as they're enumerated, listing at most <paramref name="maxListed"/> of each list.</summary>
   public static NoteFilesJsonDiff Of(string from, string to, int noteFilesInFrom, IEnumerable<NoteFileVersions> noteFiles, int maxListed)
   {
      var whoseTextDiffers = 0;
      var theSameAsJson = 0;
      var withDifferences = 0;
      List<string> added = [];
      List<string> deleted = [];
      List<NoteFileJsonDifference> firstDifferences = [];
      Dictionary<(string Path, JsonDifferenceKind Kind), (int Files, int Occurrences, NoteFileJsonDifference Example)> differencesByPath = [];
      Dictionary<(string Before, string After), (int Files, string ExamplePath)> caseChanges = [];

      foreach(var noteFile in noteFiles)
      {
         whoseTextDiffers++;
         if(noteFile.Before == null) added.Add(noteFile.Path);
         else if(noteFile.After == null) deleted.Add(noteFile.Path);
         else Compare(noteFile.Path, noteFile.Before, noteFile.After);
      }

      return new NoteFilesJsonDiff(from,
                                   to,
                                   noteFilesInFrom,
                                   whoseTextDiffers,
                                   theSameAsJson,
                                   withDifferences,
                                   NoteFilesListed.Of(added, maxListed),
                                   NoteFilesListed.Of(deleted, maxListed),
                                   differencesByPath.Count,
                                   [.. differencesByPath.Select(it => new JsonDifferencesAtAPath(it.Key.Path, it.Key.Kind, it.Value.Files, it.Value.Occurrences, it.Value.Example))
                                                        .OrderByDescending(it => it.Files)
                                                        .ThenBy(it => it.Path, StringComparer.Ordinal)
                                                        .Take(maxListed)],
                                   firstDifferences,
                                   caseChanges.Count,
                                   [.. caseChanges.Select(it => new PropertyNameCaseChangeCount(it.Key.Before, it.Key.After, it.Value.Files, it.Value.ExamplePath))
                                                  .OrderByDescending(it => it.Files)
                                                  .ThenBy(it => it.Before, StringComparer.Ordinal)
                                                  .Take(maxListed)]);

      void Compare(string path, string before, string after)
      {
         var comparison = JsonComparisonIgnoringTheCaseOfPropertyNames.Of(before, after);
         if(comparison.Differences.Count == 0) theSameAsJson++;
         else withDifferences++;

         firstDifferences.AddRange(comparison.Differences.Take(maxListed - firstDifferences.Count).Select(it => new NoteFileJsonDifference(path, it)));

         foreach(var group in comparison.Differences.GroupBy(it => (Path: WithoutArrayIndexes(it.Path), it.Kind)))
            differencesByPath[group.Key] = differencesByPath.TryGetValue(group.Key, out var counted)
                                              ? (counted.Files + 1, counted.Occurrences + group.Count(), counted.Example)
                                              : (1, group.Count(), new NoteFileJsonDifference(path, group.First()));

         foreach(var group in comparison.PropertyNameCaseChanges.GroupBy(it => (it.Before, it.After)))
            caseChanges[group.Key] = caseChanges.TryGetValue(group.Key, out var counted)
                                        ? (counted.Files + 1, counted.ExamplePath)
                                        : (1, group.First().Path);
      }
   }

   /// <summary><paramref name="path"/> with its array indexes left out, such as <c>Forms[].Text</c> for <c>Forms[2].Text</c>: where in every file it is.</summary>
   static string WithoutArrayIndexes(string path) => ArrayIndexes().Replace(path, "[]");

   [GeneratedRegex(@"\[\d+\]")]
   private static partial Regex ArrayIndexes();
}
