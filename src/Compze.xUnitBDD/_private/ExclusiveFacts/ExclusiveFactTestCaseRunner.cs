using Xunit.v3;

namespace Compze.xUnitBDD._private.ExclusiveFacts;

/// <summary>xUnit's <see cref="XunitTestCaseRunner"/>, except that an <see cref="ExclusiveFactTestRunner"/> runs the test.</summary>
sealed class ExclusiveFactTestCaseRunner : XunitTestCaseRunner
{
   internal new static ExclusiveFactTestCaseRunner Instance { get; } = new();

   protected override ValueTask<RunSummary> RunTest(XunitTestCaseRunnerContext ctxt, IXunitTest test) => ExclusiveFactTestRunner.RunAsync(ctxt, test);
}
