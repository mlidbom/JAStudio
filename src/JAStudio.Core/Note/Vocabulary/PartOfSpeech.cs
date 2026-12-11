using System;
using System.Collections.Generic;
using System.Linq;
using JAStudio.Core.LanguageServices.JamdictEx;

namespace JAStudio.Core.Note.Vocabulary;

/// <summary>
/// A part of speech a vocab can have, such as <see cref="GodanVerb"/> or <see cref="NaAdjective"/>: one of the closed set <see cref="All"/>,<br/>
/// so a vocab can only have parts of speech JAStudio knows. Most are what the dictionary's parts of speech map to (<see cref="DictionaryPartsOfSpeech"/>),<br/>
/// a few are JAStudio's own, such as <see cref="MasuSuffix"/>.
/// </summary>
/// <remarks>
/// A vocab's parts of speech decide how it's matched in sentences, such as whether it inflects as a godan or an ichidan verb,<br/>
/// and the markers its page shows. The corpus stores each by its <see cref="Name"/>.<br/>
/// Parts of speech are in alphabetical order of their <see cref="Name"/>s (<see cref="AlphabeticalOrder"/>), wherever a list of them is shown or stored.
/// </remarks>
public sealed class PartOfSpeech
{
   /// <summary>Every part of speech, in the order declared. Declared before them, since each adds itself, and static fields are initialized in the order declared.</summary>
   static readonly List<PartOfSpeech> Declared = [];

   public static readonly PartOfSpeech Noun = new("noun");
   public static readonly PartOfSpeech ProperNoun = new("proper noun");
   public static readonly PartOfSpeech Pronoun = new("pronoun");

   /// <summary>A noun that can stand as an adverb with no particle (副詞的名詞), such as 今晩 or その後. The dictionary no longer has a part of speech for it.</summary>
   public static readonly PartOfSpeech AdverbialNoun = new("adverbial noun");

   /// <summary>
   /// A word, mostly a single kanji such as 恋 or 綱, that is used as a noun on its own, as opposed to only in compounds (<see cref="InCompounds"/>). The<br/>
   /// dictionary has no part of speech for it.
   /// </summary>
   public static readonly PartOfSpeech IndependentNoun = new("independent noun");

   /// <summary>A verb whose last kana runs through the five vowels as it conjugates (五段), such as 書く: 書かない, 書きます, 書けば, 書こう.</summary>
   public static readonly PartOfSpeech GodanVerb = new("godan verb");

   /// <summary>A verb that conjugates by replacing the る it ends in (一段), such as 食べる: 食べない, 食べます.</summary>
   public static readonly PartOfSpeech IchidanVerb = new("ichidan verb");

   /// <summary>A noun that becomes a verb with する, such as 勉強, or such a verb with the する, such as 勉強する.</summary>
   public static readonly PartOfSpeech SuruVerb = new("suru verb");

   /// <summary>The irregular verb 来る, and the verbs ending in it, such as 持って来る.</summary>
   public static readonly PartOfSpeech KuruVerb = new("kuru verb");

   /// <summary>A verb ending in -ずる, an ichidan verb in the older form of a verb ending in -じる, such as 信ずる for 信じる.</summary>
   public static readonly PartOfSpeech ZuruVerb = new("zuru verb");

   /// <summary>A verb ending in -ぬ that the dictionary marks as irregular, after its archaic conjugation, such as 死ぬ.</summary>
   public static readonly PartOfSpeech NuVerb = new("nu verb");

   /// <summary>An archaic verb ending in -す, the forerunner of a verb ending in -する, such as 愛す for 愛する.</summary>
   public static readonly PartOfSpeech SuVerb = new("su verb");

   /// <summary>An archaic verb of four conjugation stems, the forerunner of most godan verbs.</summary>
   public static readonly PartOfSpeech YodanVerb = new("yodan verb");

   /// <summary>An archaic verb of two conjugation stems, the forerunner of most ichidan verbs.</summary>
   public static readonly PartOfSpeech NidanVerb = new("nidan verb");

   /// <summary>The archaic irregular verb whose plain form ends in -り, such as あり, the forerunner of ある.</summary>
   public static readonly PartOfSpeech RiVerb = new("ri verb");

   /// <summary>A verb the dictionary doesn't say the kind of.</summary>
   public static readonly PartOfSpeech Verb = new("verb");

   /// <summary>A verb that takes a direct object, marked by を, such as 調べる.</summary>
   public static readonly PartOfSpeech Transitive = new("transitive");

   /// <summary>A verb that takes no direct object, such as 落ちる.</summary>
   public static readonly PartOfSpeech Intransitive = new("intransitive");

   /// <summary>A verb of a special class, conjugated irregularly in places, such as 行く, 来る or くれる.</summary>
   public static readonly PartOfSpeech SpecialClass = new("special-class");

   /// <summary>A godan verb of the -aru special class, such as いらっしゃる, whose masu-stem ends in -い rather than -り.</summary>
   public static readonly PartOfSpeech SpecialClassAru = new("special-class-aru");

   /// <summary>A godan verb conjugated irregularly, as the dictionary marks ある, whose negative is ない rather than あらない.</summary>
   public static readonly PartOfSpeech Irregular = new("irregular");

   /// <summary>An adjective ending in -い that conjugates (形容詞), such as 高い: 高くない, 高かった.</summary>
   // ReSharper disable once InconsistentNaming -- approved by Magnus 2026-11-09: "i-adjective" is the domain term, which the naming rule mistakes for an interface prefix
   public static readonly PartOfSpeech IAdjective = new("i-adjective");

   /// <summary>A noun-like adjective that takes な before the noun it describes (形容動詞), such as 静か: 静かな部屋.</summary>
   public static readonly PartOfSpeech NaAdjective = new("na-adjective");

   /// <summary>A noun that can take の before another noun to describe it, such as 普通: 普通の人.</summary>
   public static readonly PartOfSpeech NoAdjective = new("no-adjective");

   /// <summary>An adjective that takes たる before the noun it describes, and と as an adverb, such as 堂々: 堂々たる態度, 堂々と.</summary>
   public static readonly PartOfSpeech TaruAdjective = new("taru-adjective");

   /// <summary>An archaic adjective whose plain form ends in -く, the forerunner of most i-adjectives.</summary>
   public static readonly PartOfSpeech KuAdjective = new("ku-adjective");

   /// <summary>An archaic adjective whose plain form ends in -し, the forerunner of i-adjectives ending in -しい.</summary>
   public static readonly PartOfSpeech ShikuAdjective = new("shiku-adjective");

   /// <summary>The archaic, or formal, form of a na-adjective, taking なり or たる.</summary>
   public static readonly PartOfSpeech NariAdjective = new("nari-adjective");

   /// <summary>
   /// A word of the class 連体詞 (rentaishi), such as あの, 大きな, 単なる or 我が: it only ever stands before a noun, to describe it, and never<br/>
   /// conjugates. A word class of its own, unlike <see cref="NounOrVerbActingPrenominally"/>, an ordinary word in a form that stands before a noun.
   /// </summary>
   public static readonly PartOfSpeech PreNounAdjectival = new("pre-noun-adjectival");

   /// <summary>
   /// A noun or verb in a form that stands before a noun to describe it, as the dictionary marks 古き, 荒れた or 変わらぬ: an ordinary word doing what<br/>
   /// a <see cref="PreNounAdjectival"/> does, not a word of that class.
   /// </summary>
   /// <remarks>review-naming: "noun or verb acting prenominally", the dictionary's own words, in place of "prenominal", which read as a second name for<br/>
   /// "pre-noun-adjectival" (Claude, 2026-12-11).</remarks>
   public static readonly PartOfSpeech NounOrVerbActingPrenominally = new("noun or verb acting prenominally");

   public static readonly PartOfSpeech Adverb = new("adverb");

   /// <summary>An adverb that can take と, such as しっくり: しっくりと.</summary>
   public static readonly PartOfSpeech ToAdverb = new("to-adverb");

   /// <summary>A phrase or clause learnt as a whole, such as ごちそうさまでした.</summary>
   public static readonly PartOfSpeech Expression = new("expression");

   /// <summary>A word that follows another to add to its meaning, such as the auxiliary verbs ます and させる.</summary>
   public static readonly PartOfSpeech Auxiliary = new("auxiliary");

   /// <summary>A word that says what its subject is, such as だ, です or である.</summary>
   public static readonly PartOfSpeech Copula = new("copula");

   public static readonly PartOfSpeech Conjunction = new("conjunction");
   public static readonly PartOfSpeech Interjection = new("interjection");
   public static readonly PartOfSpeech Particle = new("particle");
   public static readonly PartOfSpeech Prefix = new("prefix");
   public static readonly PartOfSpeech Suffix = new("suffix");

   /// <summary>A word put after a number to count things of a kind (助数詞), such as 枚 or 匹.</summary>
   public static readonly PartOfSpeech Counter = new("counter");

   /// <summary>A number (数詞), such as 一つ, 四 or 五百万. The dictionary calls it "numeric".</summary>
   /// <remarks>review-naming: "numeral", the name of the word class, in place of the dictionary's "numeric", which was a second name for it until<br/>
   /// 2026-12-11 (Claude).</remarks>
   public static readonly PartOfSpeech Numeral = new("numeral");

   public static readonly PartOfSpeech Abbreviation = new("abbreviation");

   /// <summary>A mimetic word (giongo or gitaigo), such as キラキラ, which imitates a sound or depicts a state. The dictionary has no part of speech for it.</summary>
   public static readonly PartOfSpeech Mimetic = new("mimetic");

   /// <summary>A word mostly used as part of compounds rather than on its own, such as 泡. The dictionary has no part of speech for it.</summary>
   public static readonly PartOfSpeech InCompounds = new("in compounds");

   /// <summary>JAStudio's own: a word that follows the masu-stem (連用形) of a verb.</summary>
   public static readonly PartOfSpeech MasuSuffix = new("masu-suffix");

   /// <summary>The kinds of verb, as opposed to what a verb may also be, such as <see cref="Transitive"/>.</summary>
   static readonly HashSet<PartOfSpeech> KindsOfVerb = [GodanVerb, IchidanVerb, SuruVerb, KuruVerb, ZuruVerb, NuVerb, SuVerb, YodanVerb, NidanVerb, RiVerb, Verb];

   PartOfSpeech(string name)
   {
      Name = name;
      Declared.Add(this);
   }

   /// <summary>
   /// Orders parts of speech alphabetically by their <see cref="Name"/>s, ordinally. Declared before <see cref="All"/>, which is ordered by it, since static<br/>
   /// fields are initialized in the order declared.
   /// </summary>
   /// <remarks>review-naming: AlphabeticalOrder is Claude's (2026-12-09), in place of IComparable, so that CA1036 could be on.</remarks>
   public static IComparer<PartOfSpeech> AlphabeticalOrder { get; } = Comparer<PartOfSpeech>.Create(static (one, other) => string.CompareOrdinal(one.Name, other.Name));

   /// <summary>Every part of speech there is, in alphabetical order of <see cref="Name"/>.</summary>
   public static IReadOnlyList<PartOfSpeech> All { get; } = [.. Declared.Order(AlphabeticalOrder)];

   /// <summary>The part of speech's name, as the corpus stores it and the vocab's editor shows it, such as "godan verb".</summary>
   public string Name { get; }

   /// <summary>Whether it's one of the kinds of verb, such as <see cref="GodanVerb"/>, rather than something a verb may also be, such as <see cref="Transitive"/>.</summary>
   public bool IsAKindOfVerb => KindsOfVerb.Contains(this);

   /// <summary>The part of speech named <paramref name="name"/>, which must be one of <see cref="All"/>.</summary>
   public static PartOfSpeech Named(string name) =>
      All.SingleOrDefault(it => it.Name == name) ?? throw new ArgumentException($"There is no part of speech named '{name}'.", nameof(name));

   /// <summary>Whether there is a part of speech named <paramref name="name"/>.</summary>
   public static bool Exists(string name) => All.Any(it => it.Name == name);

   public override string ToString() => Name;
}
