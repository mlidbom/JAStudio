using Compze.Tessaging.TessageTypes;

namespace JAStudio.Core.Configuration;

/// <summary>A value of JAStudio's configuration (<see cref="JapaneseConfig"/>), or its readings mappings, changed, and the change is written to its file.</summary>
//todo:compze: CA1040 flags every tevent interface without members since Compze 0.108.0-alpha, where ITevent lost its only member. Once
//   Compze.Tessaging.Abstractions' analyzers suppress it for tevent interfaces, as they do CA1715 and CA1034, delete the suppression.
#pragma warning disable CA1040 // Subscribers pick the tevents they are told of by this type, at compile time: the rule's own condition for suppressing it.
public interface IConfigurationChanged : ITevent;
#pragma warning restore CA1040
