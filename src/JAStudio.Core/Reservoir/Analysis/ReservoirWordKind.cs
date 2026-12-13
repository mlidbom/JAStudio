namespace JAStudio.Core.Reservoir.Analysis;

/// <summary>What a word in a reservoir sentence's analysis matched, as the match kinds of the sentence breakdown.</summary>
#pragma warning disable CA1028 // MemoryPack stores the kind as its underlying type, and the reservoir's kept analyses, since version 1, store it as one byte (When_a_reservoir_sentences_analysis_is_kept): the compatibility the rule's own condition for suppressing it names.
public enum ReservoirWordKind : byte
#pragma warning restore CA1028
{
   /// <summary>A vocab: the word is one of JAStudio's vocab notes.</summary>
   Vocab,

   /// <summary>A dictionary entry, with no vocab for the word.</summary>
   Dictionary,

   /// <summary>Nothing: neither a vocab nor the dictionary has the word, as the tokenizer gave it.</summary>
   Missing
}
