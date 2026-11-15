using System.Runtime.CompilerServices;

// The EditMode tests set up exact situations (a body right here, a clock about to run out),
// which needs the simulation's internals.
[assembly: InternalsVisibleTo("IncrementalGalaxy.Tests.EditMode")]
