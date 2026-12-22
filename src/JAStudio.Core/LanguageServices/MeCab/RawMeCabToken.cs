using System.Collections.Generic;
using System.Linq;
using JAStudio.Core.LanguageServices.Parsing.Tokenizing;
using MeCab;

namespace JAStudio.Core.LanguageServices.MeCab;

/// <summary>
/// A token MeCab cuts from a text, described as its <see cref="TokenizerDictionary"/> describes it, in what IPADIC and UniDic both tell: its<br/>
/// part of speech, inflection, base form, reading and pronunciation, and UniDic's lemma. JAStudio's parsing reads each as a <see cref="MeCabToken"/>.
/// </summary>
/// <param name="Surface">The token's text, as it is in the text.</param>
/// <param name="PartOfSpeech">The part of speech, its four levels separated by commas, <see cref="Nothing"/> for a level not used, such as <c>名詞,一般,*,*</c>.</param>
/// <param name="InflectionType">The inflection type, such as IPADIC's <c>五段・ラ行</c> or UniDic's <c>五段-ラ行</c>, or <see cref="Nothing"/>.</param>
/// <param name="InflectionForm">The inflection form, such as IPADIC's <c>連用タ接続</c> or UniDic's <c>連用形-促音便</c>, or <see cref="Nothing"/>.</param>
/// <param name="BaseForm">The base form, as spelled in the text: 知ら's is 知る.</param>
/// <param name="Lemma">UniDic's lemma, its word for the token, uniting its spellings; <c>null</c> for IPADIC, which has none.</param>
/// <param name="Reading">The token's reading, in katakana, as it's written: は's is ハ.</param>
/// <param name="Pronunciation">The token's pronunciation, in katakana: は's is ワ.</param>
public sealed record RawMeCabToken(
   string Surface,
   string PartOfSpeech,
   string InflectionType,
   string InflectionForm,
   string BaseForm,
   string? Lemma,
   string Reading,
   string Pronunciation)
{
   /// <summary>MeCab's "nothing", for a field with no value.</summary>
   public const string Nothing = "*";

   /// <summary>The tokens of <paramref name="nodes"/>, the nodes MeCab parsed a text into, without the nodes that mark where the text begins and ends.</summary>
   internal static IReadOnlyList<RawMeCabToken> EachOf(IEnumerable<MeCabNode> nodes, TokenizerDictionaryFormat format) =>
      [.. nodes.Where(it => it.Stat is not (MeCabNodeStat.Bos or MeCabNodeStat.Eos)).Select(format.TokenOf)];
}
