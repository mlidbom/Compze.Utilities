using Xunit.Sdk;
using Xunit.v3;

namespace Compze.xUnitBDD._private.ExclusiveFacts;

/// <summary>xUnit's <see cref="XunitTestRunner"/>, except that the test's <see cref="ExclusiveFactAttribute"/> runs the test.</summary>
/// <remarks>
/// xUnit's runner schedules a test that runs in parallel with others inside <see cref="RunTest"/>. With xUnit's aggressive<br/>
/// algorithm, that replaces the <see cref="SynchronizationContext"/> of the thread it is called on, and runs the test on one of<br/>
/// the algorithm's threads. So this runner schedules the test before its attribute runs it, and then has xUnit's runner run it as a test that<br/>
/// doesn't run in parallel: the test stays on the thread that the attribute runs it on.
/// </remarks>
sealed class ExclusiveFactTestRunner : XunitTestRunner
{
   readonly ExclusiveFactAttribute _attribute;
   readonly bool _canRunInParallel;

   ExclusiveFactTestRunner(ExclusiveFactAttribute attribute, bool canRunInParallel)
   {
      _attribute = attribute;
      _canRunInParallel = canRunInParallel;
   }

   internal static ValueTask<RunSummary> RunAsync(XunitTestCaseRunnerContext testCase, IXunitTest test)
   {
      var runner = new ExclusiveFactTestRunner(attribute: test.TestMethod.FactAttributes.OfType<ExclusiveFactAttribute>().Single(),
                                               canRunInParallel: testCase.ParallelMode == ParallelMode.All && !test.DisableParallelization);
      return runner.Run(test,
                        testCase.MessageBus,
                        testCase.ConstructorArguments,
                        testCase.ExplicitOption,
                        testCase.Aggregator.Clone(),
                        testCase.CancellationTokenSource,
                        ParallelMode.None,
                        testCase.Scheduler,
                        testCase.BeforeAfterTestAttributes,
                        testCase.CaseFixtureMappings);
   }

   protected override ValueTask<TimeSpan> RunTest(XunitTestRunnerContext ctxt)
   {
      return _canRunInParallel
                ? ctxt.Scheduler.RunParallelTask(RunTestWithAttributeAsync, ctxt.CancellationTokenSource.Token)
                : RunTestWithAttributeAsync();

      ValueTask<TimeSpan> RunTestWithAttributeAsync() => new ExclusiveFactTestRun(_attribute, () => base.RunTest(ctxt)).RunAsync();
   }
}
