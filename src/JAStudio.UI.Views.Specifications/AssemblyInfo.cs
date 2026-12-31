using JAStudio.Core.Specifications.Fixtures;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

// The specifications run one at a time: they share one desktop, with one mouse and one keyboard, and the windows of one would cover those of another.
// The dictionary is shut down once every specification has run.
[assembly: Parallelization(Mode = ParallelMode.None)]
[assembly: AssemblyFixture(typeof(TheDictionaryShutDownOnceEverySpecificationHasRun))]
[assembly: AssemblyFixture(typeof(TheDictionaryLoadedBeforeAnySpecification))]
