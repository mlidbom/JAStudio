// ReSharper disable MemberCanBeInternal todo: review
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Compze.Internals.Contracts;

#pragma warning disable CA1724 // A type may share its sname with a namespace, even another library's: a word already in use is no collision (Magnus, 2026-12-09).

namespace JAStudio.Core.Note.Tagging;

public static class Tags
{
   const string FRoot = "-::";
   const string FSentence = FRoot + "sentence::";
   const string FKanji = FRoot + "kanji::";
   const string FSentenceUses = FSentence + "uses::";
   const string FVocab = FRoot + "vocab::";
   const string FVocabMatching = FVocab + "matching::";
   const string FVocabMatchingUses = FVocabMatching + "uses::";
   const string FSource = "source::";

   public static class Sentence
   {
      public static class Uses
      {
         public static readonly Tag IncorrectMatches = Tag.FromName(FSentenceUses + "incorrect-matches");
         public static readonly Tag HiddenMatches = Tag.FromName(FSentenceUses + "hidden-matches");
      }
   }

   public static class Kanji
   {
      public static readonly Tag IsRadical = Tag.FromName(FKanji + "is-radical");
      public static readonly Tag IsRadicalPurely = Tag.FromName(FKanji + "is-radical-purely");
      public static readonly Tag IsRadicalSilent = Tag.FromName(FKanji + "is-radical-silent");
      public static readonly Tag InVocabMainForm = Tag.FromName(FKanji + "in-vocab-main-form");
      public static readonly Tag InAnyVocabForm = Tag.FromName(FKanji + "in-any-vocab-form");

      public static readonly Tag WithSingleKanjiVocab = Tag.FromName(FKanji + "single-kanji-vocab");
      public static readonly Tag WithSingleKanjiVocabWithDifferentReading = Tag.FromName(FKanji + "single-kanji-vocab-with-different-reading");
      public static readonly Tag WithNoPrimaryOnReadings = Tag.FromName(FKanji + "no-primary-on-readings");
      public static readonly Tag WithNoPrimaryReadings = Tag.FromName(FKanji + "no-primary-readings");
      public static readonly Tag WithVocabWithPrimaryOnReading = Tag.FromName(FKanji + "has-vocab-with-primary-on-reading");

      public static readonly Tag HasNonPrimaryOnReadingVocab = Tag.FromName(FKanji + "has-non-primary-on-reading-vocab");
   }

   public static class Vocab
   {
      public const string Root = FVocab; // Keep as string for startswith() checks

      public static readonly Tag IsIchidanHidingGodanPotential = Tag.FromName(FVocab + "is-ichidan-hiding-godan-potential");

      public static class Matching
      {
         public static class Uses
         {
            public static readonly Tag PrefixIsNot = Tag.FromName(FVocabMatchingUses + "prefix-is-not");
            public static readonly Tag SuffixIsNot = Tag.FromName(FVocabMatchingUses + "suffix-is-not");
            public static readonly Tag RequiredPrefix = Tag.FromName(FVocabMatchingUses + "required-prefix");
            public static readonly Tag SurfaceIsNot = Tag.FromName(FVocabMatchingUses + "surface-is-not");
         }
      }
   }

   /// <summary>
   /// The anki branch, <c>anki::…</c>: a note's Anki tags (<see cref="AnkiTags"/>), the tags its study-note has in Anki, each below <c>anki::</c>,<br/>
   /// such as <c>anki::marked</c>. They're the student's, stored only in Anki: read from Anki as the collection loads and whenever Anki may have<br/>
   /// changed them, and changed in Anki when a person changes them in JAStudio (<see cref="AnkiTagChanges"/>). So no tag of a note's own can be in<br/>
   /// the branch, no tag moves into or out of it, and the branch itself is never renamed or deleted, nor a tag. See <c>dev_docs/tags.md</c>.
   /// </summary>
   public static class Anki
   {
      public const string Folder = "anki::"; // Keep as string for startswith() checks

      /// <summary>The anki branch as a whole, <c>anki</c>.</summary>
      public static TagBranch Branch => new("anki");

      /// <summary>The tag a note shows for the tag <paramref name="nameInAnki"/> of its study-note in Anki: <c>anki::marked</c> for <c>marked</c>.</summary>
      public static Tag For(string nameInAnki) => Tag.FromName(Folder + nameInAnki);

      /// <summary>The name Anki has for <paramref name="path"/>, a tag or a tag path below <c>anki::</c>: <c>marked</c> for <c>anki::marked</c>. The reverse of <see cref="For"/>.</summary>
      public static string NameInAnkiOf(string path)
      {
         Contract.Argument.Assert(new TagBranch(path) is { IsInTheAnkiBranch: true, IsTheAnkiBranch: false }, () => $"{path} isn't below {Folder}.");
         return path[Folder.Length..];
      }

      /// <summary>Why the anki branch itself, <c>anki</c>, is never renamed or deleted, nor a tag.</summary>
      public const string WhyTheBranchItselfIsNeverChanged = "anki holds the notes' tags in Anki, so it's never renamed or deleted, nor a tag itself.";

      /// <summary>Why no tag is renamed into the anki branch, or out of it.</summary>
      public const string WhyNoTagMovesIntoOrOutOfIt = "The tags below anki:: are the notes' tags in Anki, kept apart from the notes' own tags, so no tag moves between the two.";
   }

   /// <summary>The priority tags, which order a vocab's sentences (<see cref="JPNote.PriorityTagValue"/>): the student's, set in Anki, so they're Anki tags.</summary>
   public const string PriorityFolder = Anki.Folder + FRoot + "priority::"; // Keep as string for startswith() checks

   /// <summary>The branch of the priority tags (<see cref="PriorityFolder"/>), <c>anki::-::priority</c>, whose name JAStudio finds them by, so it isn't renamed by hand.</summary>
   public static TagBranch PriorityBranch => new(PriorityFolder[..^Tag.LevelSeparator.Length]);

   /// <summary>
   /// The source branch, <c>source::…</c>: where each note's content comes from, such as <c>source::wani::level::19</c> or <c>source::anime::natsume::s4::11</c>.<br/>
   /// It's the record of where the corpus's content comes from, for licensing, so changing a note's source tags warns, and the branch itself,<br/>
   /// <see cref="Branch"/>, is never renamed or deleted. See <c>dev_docs/tags.md</c>.
   /// </summary>
   /// <remarks>
   /// The source tags JAStudio sets when it creates a note, such as <see cref="Jamdict"/>, are added and removed by hand as any other:<br/>
   /// nothing sets them again afterwards. Only their names stay as they are (<see cref="IsDefinedByJAStudio"/>), since JAStudio creates notes with them.
   /// </remarks>
   public static class Source
   {
      public const string Folder = FSource; // Keep as string for startswith() checks

      /// <summary>The source branch as a whole, <c>source</c>, never renamed or deleted (<see cref="TagBranch.WhyItCannotBeRenamedByHand"/>).</summary>
      public static TagBranch Branch => new("source");

      /// <summary>A vocab JAStudio created from the dictionary, JMdict, which gave it its answer and readings.</summary>
      public static readonly Tag Jamdict = Tag.FromName(FSource + "jamdict");

      /// <summary>
      /// Our own content, made by Magnus or Claude: a vocab JAStudio creates when the dictionary has no entry for it, or derives from<br/>
      /// another vocab, such as its suffix version, and a kanji created by hand, such as a radical or component.
      /// </summary>
      public static readonly Tag Jastudio = Tag.FromName(FSource + "jastudio");
   }

   /// <summary>
   /// Whether the tag named <paramref name="tagName"/>, ignoring case, is a jastudio-defined-tag: one of the tags defined here,<br/>
   /// in <see cref="Tags"/> and its nested classes, whose names JAStudio's code uses. So they, and the branches holding them, aren't renamed by hand:<br/>
   /// JAStudio would go on using the old name. Most of them JAStudio also maintains (<see cref="IsMaintainedByJAStudio"/>).
   /// </summary>
   public static bool IsDefinedByJAStudio(string tagName) => NamesOfTheTagsDefinedByJAStudio.Value.Contains(tagName);

   /// <summary>
   /// Whether the tag named <paramref name="tagName"/>, ignoring case, is a jastudio-maintained-tag: a jastudio-defined-tag JAStudio keeps up to date<br/>
   /// itself, by every full rebuild, such as <see cref="Kanji.InAnyVocabForm"/>. So they aren't added to or removed from notes by hand, nor deleted:<br/>
   /// a hand edit would be overwritten.<br/>
   /// The source tags JAStudio sets when it creates a note (<see cref="Source"/>) aren't maintained: nothing sets them again.
   /// </summary>
   public static bool IsMaintainedByJAStudio(string tagName) => NamesOfTheTagsMaintainedByJAStudio.Value.Contains(tagName);

   /// <summary>
   /// Why <paramref name="tagName"/> can't be a tag a person adds to or removes from notes, or null when it can: it's not a valid tag name<br/>
   /// (<see cref="Tag.WhyItCannotBeTheNameOfATag"/>), or it's a tag JAStudio maintains (<see cref="IsMaintainedByJAStudio"/>).
   /// </summary>
   public static string? WhyItCannotBeATagAPersonManages(string tagName) =>
      Tag.WhyItCannotBeTheNameOfATag(tagName)
      ?? (IsMaintainedByJAStudio(tagName) ? $"{tagName} is maintained by JAStudio, which generates it." : null);

   /// <summary>Read on first use, by when every tag field here has its value.</summary>
   static readonly Lazy<HashSet<string>> NamesOfTheTagsDefinedByJAStudio = new(() => new HashSet<string>(NamesOfTheTagsDeclaredIn(typeof(Tags)), StringComparer.OrdinalIgnoreCase));

   /// <summary>Read on first use, by when every tag field here has its value.</summary>
   static readonly Lazy<HashSet<string>> NamesOfTheTagsMaintainedByJAStudio =
      new(() => new HashSet<string>(NamesOfTheTagsDefinedByJAStudio.Value.Except(NamesOfTheTagsDeclaredIn(typeof(Source)), StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase));

   static IEnumerable<string> NamesOfTheTagsDeclaredIn(Type type) =>
   [
      ..type.GetFields(BindingFlags.Public | BindingFlags.Static).Select(it => it.GetValue(null)).OfType<Tag>().Select(it => it.Name),
      ..type.GetNestedTypes().SelectMany(NamesOfTheTagsDeclaredIn)
   ];
}
