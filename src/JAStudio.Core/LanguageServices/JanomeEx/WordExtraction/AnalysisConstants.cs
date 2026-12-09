using System.Collections.Generic;
using System.Linq;

namespace JAStudio.Core.LanguageServices.JanomeEx.WordExtraction;

static class AnalysisConstants
{
   static readonly HashSet<char> RealQuoteCharacters = ['「', '」', '"'];
   public static readonly HashSet<string> PseudoQuoteCharacters = ["と", "って"];
   public static readonly HashSet<string> AllQuoteCharacters = [.. RealQuoteCharacters.Select(it => it.ToString()), .. PseudoQuoteCharacters];

   public static readonly HashSet<char> SpaceCharacters = [' ', '　', '\t', StringExtensions.InvisibleSpace];

   public static readonly HashSet<char> QuestionMarks = ['？', '?'];
   public static readonly HashSet<char> Periods = ['.', '。', '｡'];
   public static readonly HashSet<char> Commas = [',', '、'];
   public static readonly HashSet<char> Tilde = ['～', '~'];
   public static readonly HashSet<char> Exclamations = ['!']; // TODO: Full-width exclamation mark?

   public static readonly HashSet<char> AllPunctuationCharacters = [.. RealQuoteCharacters, .. QuestionMarks, .. Periods, .. Commas, .. Exclamations, .. Tilde, ':', ';', '/', '|'];
   public static readonly HashSet<char> SentenceStartCharacters = [.. RealQuoteCharacters, .. SpaceCharacters, .. QuestionMarks, .. Periods];

   public static readonly HashSet<string> SentenceEndCharacters =
      [.. AllQuoteCharacters, .. SpaceCharacters.Select(it => it.ToString()), .. QuestionMarks.Select(it => it.ToString()), .. Periods.Select(it => it.ToString())];

   public static readonly HashSet<char> NoiseCharacters = [.. AllPunctuationCharacters, .. SpaceCharacters];

   public static readonly HashSet<string> PassiveVerbEndings = ["あれる", "られる", "される"];
   public static readonly HashSet<string> CausativeVerbEndings = ["あせる", "させる", "あす", "さす"];
}
