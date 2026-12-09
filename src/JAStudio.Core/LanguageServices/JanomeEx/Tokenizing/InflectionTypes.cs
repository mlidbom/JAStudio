#pragma warning disable IDE0051 //unused members

using System.Collections.Generic;
using System.Linq;
using Compze.Internals.Logging;
using Compze.Internals.SystemCE;

// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBeInternal
// ReSharper disable MemberCanBePrivate.Global

namespace JAStudio.Core.LanguageServices.JanomeEx.Tokenizing;

public class InflectionType
{
   /// <summary>The family the type is in, the part of its name before ・, such as 五段 for 五段・ラ行, or its whole name when it has no ・.</summary>
   public string Family { get; }
   public string Name { get; }
   public string Description { get; }

   public InflectionType(string name, string description, string family)
   {
      Name = name;
      Description = description;
      Family = family;
   }

   public override string ToString() => $"{Name} - {Description}";

   public override bool Equals(object? obj)
   {
      if(obj is InflectionType other)
      {
         return Name == other.Name;
      }

      return false;
   }

   public override int GetHashCode() => Name.GetHashcodeOrdinal();
}

public static class InflectionTypes
{
   static InflectionTypes()
   {
      List<InflectionType> unused =
      [
         Godan.Su, Ichidan.Regular, Adjective.IEnding, Sahen.Suru, Kahen.KuruKana, Bungo.Beshi, Yodan.BaEnding,
         Ruhen.RaHen, LowerNidan.LowerDa, UpperNidan.UpperDa, Other.Indeclinable, Special.Masu
      ];
   }

   static readonly Dictionary<string, InflectionType> AllDict = new();

   static InflectionType AddForm(string name, string description)
   {
      var parts = name.Split('・');
      var family = parts[0];
      var form = new InflectionType(name, description, family);
      AllDict[name] = form;
      return form;
   }

   public static InflectionType GetByName(string name) => AllDict[name];

   /// <summary>Whether <paramref name="name"/> is the name of an inflection type the tokenizer gives, such as 五段・ラ行.</summary>
   public static bool IsKnown(string name) => AllDict.ContainsKey(name);

   /// <summary>Whether <paramref name="family"/> is the family of one or more inflection types, the part of their names before ・, such as 五段 for 五段・ラ行.</summary>
   public static bool IsKnownFamily(string family) => AllDict.Values.Any(it => it.Family == family);

   /// <summary>The names of every inflection type the tokenizer gives, and of every family of them, each once: all but <see cref="Unknown"/>'s.</summary>
   internal static IEnumerable<string> NamesOfTheTypesAndTheirFamilies =>
      AllDict.Values.Where(it => !Equals(it, Unknown)).SelectMany(it => new[] { it.Name, it.Family }).Distinct();

   /// <summary>
   /// The English of <paramref name="name"/>, an inflection type or a family of them: a type's <see cref="InflectionType.Description"/>, such as "Godan verb<br/>
   /// with 'ru' ending" for 五段・ラ行, and a family's as "every godan type" for 五段.
   /// </summary>
   public static string EnglishOf(string name) => IsKnown(name) ? GetByName(name).Description : $"every {EnglishNamesOfTheFamilies[name]} type";

   /// <summary>The English names of the families of inflection types that aren't types themselves, as 一段, the ichidan type, is.</summary>
   static readonly Dictionary<string, string> EnglishNamesOfTheFamilies = new()
   {
      [Godan.Family] = "godan",
      [Adjective.Family] = "i-adjective",
      [Sahen.Family] = "suru-verb",
      [Kahen.Family] = "kuru-verb",
      [Bungo.Family] = "classical",
      [Special.Family] = "special",
      [Yodan.Family] = "yodan (classical)",
      [LowerNidan.Family] = "lower bigrade (classical)",
      [UpperNidan.Family] = "upper bigrade (classical)"
   };

   public static readonly InflectionType Unknown = AddForm("*", "Unknown");

   public static class Godan
   {
      public const string Family = "五段";
      public static readonly InflectionType Su = AddForm("五段・サ行", "Godan verb with 'su' ending");
      public static readonly InflectionType Mu = AddForm("五段・マ行", "Godan verb with 'mu' ending");
      public static readonly InflectionType Bu = AddForm("五段・バ行", "Godan verb with 'bu' ending");
      public static readonly InflectionType GuEnding = AddForm("五段・ガ行", "Godan verb with 'gu' ending");
      public static readonly InflectionType Tsu = AddForm("五段・タ行", "Godan verb with 'tsu' ending");
      public static readonly InflectionType Nu = AddForm("五段・ナ行", "Godan verb with 'nu' ending");
      public static readonly InflectionType Ru = AddForm("五段・ラ行", "Godan verb with 'ru' ending");

      public static readonly InflectionType RuSpecial =
         AddForm("五段・ラ行特殊", "Godan verb with 'ru' ending - Irregular conjugation");

      public static readonly InflectionType RuEndingAru = AddForm("五段・ラ行アル", "Godan verb 'aru'");

      public static readonly InflectionType UGemination =
         AddForm("五段・ワ行促音便", "Godan verb with 'u' ending and 'っ' consonant assimilation");

      public static readonly InflectionType UUSound = AddForm("五段・ワ行ウ音便",
                                                              "Godan verb with 'u' ending and 'u' sound change");

      public static readonly InflectionType KuGeminationYuku = AddForm("五段・カ行促音便ユク", "Godan verb 'yuku'");

      public static readonly InflectionType KuGemination =
         AddForm("五段・カ行促音便", "Godan verb with 'ku' ending and consonant assimilation");

      public static readonly InflectionType KuISound = AddForm("五段・カ行イ音便",
                                                               "Godan verb with 'ku' ending and 'i' sound change");
   }

   public static class Ichidan
   {
      public const string Family = "一段";
      public static readonly InflectionType Regular = AddForm("一段", "Ichidan verb");
      public static readonly InflectionType Eru = AddForm("一段・得ル", "Ichidan verb 'eru'");
      public static readonly InflectionType Kureru = AddForm("一段・クレル", "Ichidan verb 'kureru'");
   }

   public static class Adjective
   {
      public const string Family = "形容詞";
      public static readonly InflectionType IEnding = AddForm("形容詞・イ段", "I-adjective");
      public static readonly InflectionType AuoEnding = AddForm("形容詞・アウオ段", "Adjective with 'a', 'u', 'o' row");
      public static readonly InflectionType Ii = AddForm("形容詞・イイ", "Adjective 'いい'");
   }

   public static class Sahen
   {
      public const string Family = "サ変";
      public static readonly InflectionType Suru = AddForm("サ変・スル", "Suru verb");
      public static readonly InflectionType SuruCompound = AddForm("サ変・－スル", "Suru compound verb");
      public static readonly InflectionType Zuru = AddForm("サ変・－ズル", "Zuru verb - Classical variation of suru");
   }

   public static class Kahen
   {
      public const string Family = "カ変";
      public static readonly InflectionType KuruKanji = AddForm("カ変・来ル", "Kuru verb in kanji");
      public static readonly InflectionType KuruKana = AddForm("カ変・クル", "Kuru verb in kana");
   }

   public static class Bungo
   {
      public const string Family = "文語";
      public static readonly InflectionType Nari = AddForm("文語・ナリ", "Classical 'nari' - Classical Japanese copula");
      public static readonly InflectionType Ru = AddForm("文語・ル", "Classical 'ru' ending - Classical verb ending");

      public static readonly InflectionType Ki = AddForm("文語・キ",
                                                         "Classical 'ki' ending - Classical past tense marker");

      public static readonly InflectionType Gotoshi = AddForm("文語・ゴトシ",
                                                              "Classical 'gotoshi' - Classical expression meaning 'like/as if'");

      public static readonly InflectionType Keri = AddForm("文語・ケリ",
                                                           "Classical 'keri' - Classical perfect aspect marker");

      public static readonly InflectionType Ri = AddForm("文語・リ", "Classical 'ri' - Classical verb ending");

      public static readonly InflectionType Beshi = AddForm("文語・ベシ",
                                                            "Classical 'beshi' - Classical expression of obligation/probability");

      public static readonly InflectionType Maji = AddForm("文語・マジ", "Classical 'maji' - Classical negative conjecture, 'surely not'");
   }

   public static class Special
   {
      public const string Family = "特殊";
      public static readonly InflectionType Masu = AddForm("特殊・マス", "Special 'masu'");
      public static readonly InflectionType Ya = AddForm("特殊・ヤ", "Special 'ya' - Dialectal copula/question marker");
      public static readonly InflectionType Ja = AddForm("特殊・ジャ", "Special 'ja' - Dialectal copula");
      public static readonly InflectionType Ta = AddForm("特殊・タ", "Special 'ta' - Past tense marker");
      public static readonly InflectionType Nai = AddForm("特殊・ナイ", "Special 'nai' - Negative form");
      public static readonly InflectionType Nu = AddForm("特殊・ヌ", "Special 'nu' - Classical negative");
      public static readonly InflectionType Da = AddForm("特殊・ダ", "Special 'da' - Copula (is/am/are)");
      public static readonly InflectionType Tai = AddForm("特殊・タイ", "Special 'tai' - Desire form (-want to do)");
      public static readonly InflectionType Desu = AddForm("特殊・デス", "Special 'desu' - Polite copula");
   }

   public static class Yodan
   {
      public const string Family = "四段";
      public static readonly InflectionType HaEnding = AddForm("四段・ハ行", "Classical yodan verb with 'ha' ending");
      public static readonly InflectionType BaEnding = AddForm("四段・バ行", "Classical yodan verb with 'ba' ending");
      public static readonly InflectionType SaEnding = AddForm("四段・サ行", "Classical yodan verb with 'sa' ending");
      public static readonly InflectionType TaEnding = AddForm("四段・タ行", "Classical yodan verb with 'ta' ending");
   }

   public static class Ruhen
   {
      public const string Family = "ラ変";
      public static readonly InflectionType RaHen = AddForm("ラ変", "Classical ra-hen irregular verb");
   }

   public static class LowerNidan
   {
      public const string Family = "下二";
      public static readonly InflectionType LowerDa = AddForm("下二・ダ行", "Lower bigrade with 'da' ending");
      public static readonly InflectionType LowerTa = AddForm("下二・タ行", "Lower bigrade with 'ta' ending");
      public static readonly InflectionType LowerKa = AddForm("下二・カ行", "Lower bigrade with 'ka' ending");
      public static readonly InflectionType LowerGa = AddForm("下二・ガ行", "Lower bigrade with 'ga' ending");
      public static readonly InflectionType LowerHa = AddForm("下二・ハ行", "Lower bigrade with 'ha' ending");
      public static readonly InflectionType LowerMa = AddForm("下二・マ行", "Lower bigrade with 'ma' ending");
      public static readonly InflectionType LowerU = AddForm("下二・得", "Lower bigrade 得 (u), the classical 得る");
   }

   public static class UpperNidan
   {
      public const string Family = "上二";
      public static readonly InflectionType UpperDa = AddForm("上二・ダ行", "Upper bigrade with 'da' ending");
      public static readonly InflectionType UpperHa = AddForm("上二・ハ行", "Upper bigrade with 'ha' ending");
   }

   public static class Other
   {
      public static readonly InflectionType Indeclinable =
         AddForm("不変化型", "Indeclinable type - Words that don't conjugate");
   }
}
