using System;
using System.Collections.Generic;
using System.IO;
using MeCab;

namespace JAStudio.Core.LanguageServices.MeCab;

/// <summary>
/// A dictionary the tokenizer, MeCab, reads with: the words it knows, with their parts of speech, inflections and base forms, and the costs by<br/>
/// which it picks the likeliest way to cut a text into words. Not JMdict, the dictionary JAStudio looks words up in for their meanings.
/// </summary>
/// <remarks>
/// JAStudio's tokenizer reads with UniDic (<see cref="UniDic"/>), from Japan's national language institute (NINJAL), the one maintained today.<br/>
/// It used to read with IPADIC, which MeCab.DotNet's package comes with (<see cref="TheBundledIpadic"/>), and which hasn't changed since 2007.<br/>
/// See <c>dev_docs/todo/switching-to-unidic.md</c>.
/// </remarks>
#pragma warning disable CA1711 // "Dictionary" is the domain's word here: a dictionary MeCab reads with, not a .NET dictionary, as Magnus decided for JAStudio's collections of notes (2026-12-09).
public sealed class TokenizerDictionary
#pragma warning restore CA1711
{
   readonly MeCabTaggerPool _taggers;

   TokenizerDictionary(string name, DirectoryInfo folder)
   {
      Name = name;
      Folder = folder;
      Format = TokenizerDictionaryFormat.Of(folder);
      _taggers = new MeCabTaggerPool(folder);
   }

   /// <summary>IPADIC, as MeCab.DotNet's package copies it into <c>dic</c> next to this assembly.</summary>
   public static TokenizerDictionary TheBundledIpadic { get; } =
      new("bundled IPADIC", new DirectoryInfo(Path.Combine(JAStudiosAssemblies.Folder.FullName, "dic")));

   static readonly Lazy<TokenizerDictionary> TheUniDic = new(() => In(UniDicRelease.ContemporarySpokenJapanese202512.DownloadedInto(JAStudiosLocalDataFolder)));

   /// <summary>
   /// UniDic for contemporary spoken Japanese, release 2025.12 (<see cref="UniDicRelease.ContemporarySpokenJapanese202512"/>), which JAStudio's<br/>
   /// tokenizer reads with: in JAStudio's folder of the user's local application data, beside JMdict's database, downloaded there from NINJAL the<br/>
   /// first time it's used on this machine. Opened when first used.
   /// </summary>
   public static TokenizerDictionary UniDic => TheUniDic.Value;

   static DirectoryInfo JAStudiosLocalDataFolder => new(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "JAStudio"));

   /// <summary>The tokenizer dictionary in <paramref name="folder"/>, named by the folder's name, such as <c>unidic-cwj-202512</c>.</summary>
   public static TokenizerDictionary In(DirectoryInfo folder) => new(folder.Name, folder);

   /// <summary>What the dictionary is called in a report, such as <c>bundled IPADIC</c> or <c>unidic-cwj-202512</c>.</summary>
   public string Name { get; }

   /// <summary>The folder of the dictionary's files, which MeCab maps into memory.</summary>
   public DirectoryInfo Folder { get; }

   /// <summary>How the dictionary describes a token in the features MeCab gives it: IPADIC's way or UniDic's.</summary>
   public TokenizerDictionaryFormat Format { get; }

   /// <summary>The tokens MeCab cuts <paramref name="text"/> into, reading with this dictionary.</summary>
   public IReadOnlyList<RawMeCabToken> Tokenize(string text) => LendATaggerTo(tagger => RawMeCabToken.EachOf(text, tagger.ParseToNodes(text), Format));

   /// <summary>
   /// Lends <paramref name="parse"/> a tagger that reads with this dictionary, which no other parse uses until <paramref name="parse"/> returns<br/>
   /// (<see cref="MeCabTaggerPool"/>).
   /// </summary>
   internal TResult LendATaggerTo<TResult>(Func<MeCabTagger, TResult> parse) => _taggers.LendATaggerTo(parse);

   public override string ToString() => $"{Name} ({Folder.FullName})";
}
