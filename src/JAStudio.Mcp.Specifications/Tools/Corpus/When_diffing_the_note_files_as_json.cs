using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Storage;
using JAStudio.Mcp.Tools.Corpus.JsonDiffs;

// ReSharper disable InconsistentNaming

namespace JAStudio.Mcp.Specifications.Tools.Corpus;

/// <summary>
/// The corpus repository has a commit with the files of the vocab 行く and 来る and the kanji 行, their property names in camelCase, as JAStudio<br/>
/// wrote them before its move to Compze's serializer. Since then, every file has been written again with its property names in PascalCase, as that<br/>
/// move did: 来る's with nothing else changed, and 行く's with its corpus answer changed, a <c>$type</c> added, and its matching written as a string.<br/>
/// 行's file has been deleted, and the vocab 学校's file added.
/// </summary>
public class When_diffing_the_note_files_as_json : CorpusRepositorySpecification
{
   readonly string _firstCommit;
   readonly NoteFilesJsonDiff _diff;

   public When_diffing_the_note_files_as_json()
   {
      var vocab行く = CreateVocab("行く", "to go", "いく");
      var vocab来る = CreateVocab("来る", "to come", "くる");
      var kanji行 = CreateKanji("行", "go", "コウ", "い");
      WriteInCamelCase(vocab行く, vocab来る, kanji行);
      _firstCommit = CommitEverything();

      WriteInPascalCase(vocab来る, _ => {});
      WriteInPascalCase(vocab行く, it =>
      {
         it["CorpusAnswer"] = "to walk";
         it["$type"] = "VocabDto";
         it["Matching"] = it["Matching"]?.ToJsonString();
      });
      FileOf(kanji行).Delete();
      WriteTheFilesOf(CreateVocab("学校", "school", "がっこう"));

      _diff = ResultOf<NoteFilesJsonDiff>(CallTool("diff_the_note_files_as_json", new Dictionary<string, object?> { ["maxListed"] = 1000 }));
   }

   [XF] public void the_diff_is_from_the_head_commit_by_its_hash() => _diff.From.Must().Be(_firstCommit);
   [XF] public void the_diff_is_to_the_working_tree() => _diff.To.Must().Be("the working tree");
   [XF] public void the_three_note_files_of_the_commit_are_counted() => _diff.NoteFilesInFrom.Must().Be(3);
   [XF] public void the_four_note_files_rewritten_deleted_and_added_differ_in_their_text() => _diff.NoteFilesWhoseTextDiffers.Must().Be(4);
   [XF] public void the_file_of_来る_is_the_same_as_json() => _diff.NoteFilesTheSameAsJson.Must().Be(1);
   [XF] public void the_file_of_行く_has_differences() => _diff.NoteFilesWithDifferences.Must().Be(1);
   [XF] public void the_file_of_学校_is_added() => _diff.NoteFilesAdded.Count.Must().Be(1);
   [XF] public void the_file_of_行_is_deleted() => _diff.NoteFilesDeleted.Count.Must().Be(1);

   [XF] public void the_three_differences_of_行く_are_listed_by_their_paths_and_kinds() =>
      _diff.DifferencesByPath.Select(it => (it.Path, it.Kind)).Order().Must().SequenceEqual([
         ("$type", JsonDifferenceKind.OnlyAfter),
         ("corpusAnswer", JsonDifferenceKind.ValueChanged),
         ("matching", JsonDifferenceKind.KindChanged)
      ]);

   [XF] public void the_changed_corpus_answer_shows_both_values() =>
      _diff.FirstDifferences.Single(it => it.Difference.Path == "corpusAnswer").Difference.Must().Be(new JsonDifference("corpusAnswer", JsonDifferenceKind.ValueChanged, "\"to go\"", "\"to walk\""));

   [XF] public void the_corpus_answer_spelled_in_another_case_is_tallied_in_the_two_files_written_again() =>
      _diff.PropertyNamesWhoseCaseChanged.Single(it => it.Before == "corpusAnswer").Must().Be(new PropertyNameCaseChangeCount("corpusAnswer", "CorpusAnswer", 2, "corpusAnswer"));

   [XF] public void a_property_nested_in_an_object_has_its_path_from_the_root() =>
      _diff.PropertyNamesWhoseCaseChanged.Single(it => it.Before == "text").ExamplePath.Must().Be("question.text");

   /// <summary>Writes the file of each of <paramref name="notes"/> with its property names in camelCase, as JAStudio wrote the notes' files before.</summary>
   void WriteInCamelCase(params JPNote[] notes)
   {
      foreach(var note in notes)
      {
         var asStored = JsonNode.Parse(GetService<NoteSerializer>().Serialize(note))?.AsObject() ?? throw new JsonException($"{note.Id} was written as null");
         Write(FileOf(note), WithTheFirstLetterOfEachName(asStored, char.ToLowerInvariant).ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
      }
   }

   /// <summary>Writes the file of <paramref name="note"/> again with its property names in PascalCase, after <paramref name="change"/> has changed its root object.</summary>
   void WriteInPascalCase(JPNote note, Action<JsonObject> change)
   {
      var file = FileOf(note);
      var inPascalCase = WithTheFirstLetterOfEachName(JsonNode.Parse(File.ReadAllText(file.FullName))?.AsObject() ?? throw new JsonException($"{file.FullName} holds null"),
                                                      char.ToUpperInvariant);
      change(inPascalCase);
      Write(file, inPascalCase.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
   }

   static JsonObject WithTheFirstLetterOfEachName(JsonObject json, Func<char, char> changed) =>
      new(json.Select(it => KeyValuePair.Create(changed(it.Key[0]) + it.Key[1..], WithTheFirstLetterOfEachName(it.Value, changed))));

   static JsonNode? WithTheFirstLetterOfEachName(JsonNode? node, Func<char, char> changed) => node switch
   {
      null => null,
      JsonObject json => WithTheFirstLetterOfEachName(json, changed),
      JsonArray array => new JsonArray([.. array.Select(it => WithTheFirstLetterOfEachName(it, changed))]),
      _ => node.DeepClone()
   };
}
