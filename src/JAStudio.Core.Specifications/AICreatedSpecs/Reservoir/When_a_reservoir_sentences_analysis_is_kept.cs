using System;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Reservoir;
using JAStudio.Core.Reservoir.Analysis;
using MemoryPack;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs.Reservoir;

/// <summary>
/// A reservoir sentence's analysis (<see cref="ReservoirSentenceAnalysis"/>) as the reservoir keeps it: the bytes MemoryPack makes of it, which<br/>
/// the reservoir's file (<see cref="ReservoirFile"/>) stores for each sentence. The analysis is of 行くけど: a vocab's word, 行く, a word only the<br/>
/// dictionary has, けど, and a vocab whose match two failure reasons rejected.
/// </summary>
/// <remarks>
/// The bytes are those of the analyses the reservoir's file keeps since version 1. A change to them must raise that version<br/>
/// (<see cref="ReservoirFile"/>'s <c>AnalysesVersion</c>), so that the analyses kept in the old one are made anew rather than read as if they were of the new one.
/// </remarks>
public class When_a_reservoir_sentences_analysis_is_kept : IAIGeneratedSpec
{
   const string TheBytesSinceVersion1 = "0202000000060000F9FFFFFF02000000E8A18CE3818F00030000000101060200F9FFFFFF02000000E38191E381A9010000000001010100000003000005000000020000000100000002000000";

   readonly ReservoirSentenceAnalysis _analysis = new([new ReservoirWord(0, "行く", ReservoirWordKind.Vocab, VocabNumber: 3, IsDisplayed: true, IsValid: true),
                                                       new ReservoirWord(2, "けど", ReservoirWordKind.Dictionary, ReservoirWord.NoVocabNumber, IsDisplayed: true, IsValid: true)],
                                                      [new RejectedVocabMatch(StartIndex: 0, VocabNumber: 5, ReasonNumbers: [1, 2])]);

   [XF] public void its_bytes_are_those_kept_since_version_1() => Convert.ToHexString(MemoryPackSerializer.Serialize(_analysis)).Must().Be(TheBytesSinceVersion1);

   [XF] public void the_bytes_kept_since_version_1_read_back_as_the_analysis_they_were_made_of() =>
      Convert.ToHexString(MemoryPackSerializer.Serialize(MemoryPackSerializer.Deserialize<ReservoirSentenceAnalysis>(Convert.FromHexString(TheBytesSinceVersion1)))).Must().Be(TheBytesSinceVersion1);
}
