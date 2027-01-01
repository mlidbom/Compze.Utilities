using System.Runtime.CompilerServices;
using Compze.Must;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync.FailingAFact;

public class When_an_attribute_runs_a_fact_twice : ISharesOneScenario
{
   const string AFactRan = "a fact ran";

   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWhoseFactIsRunTwice)));

   [AttributeUsage(AttributeTargets.Method)]
   sealed class XFRunTwiceAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
      : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
   {
      protected override async ValueTask RunTestAsync(Func<ValueTask> runTest)
      {
         await runTest();
         await runTest();
      }
   }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassWhoseFactIsRunTwice
#pragma warning restore CA1812, xUnit1000
   {
      [XFRunTwice] public void a_fact() => XunitRunOfAClass.Record(AFactRan);
   }

   [XF] public async Task the_fact_runs_once() => (await _run).Recorded.Must().SequenceEqual([AFactRan]);

   [XF] public async Task the_fact_fails_saying_so() =>
      (await _run).FailuresOfTheFacts.Must().HaveCount(1).Actual.Single()
                  .Must().Contain($"{nameof(XFRunTwiceAttribute)}.RunTestAsync ran the test more than once");

   public class and_ignores_that_the_second_run_fails : When_an_attribute_runs_a_fact_twice
   {
      readonly Task<XunitRunOfAClass> _runIgnoringTheFailure = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWhoseFactIsRunTwiceIgnoringTheFailure)));

      [AttributeUsage(AttributeTargets.Method)]
      sealed class XFRunTwiceIgnoringFailureAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
         : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
      {
         protected override async ValueTask RunTestAsync(Func<ValueTask> runTest)
         {
            await runTest();
            _ = runTest().AsTask();
         }
      }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
      internal sealed class AClassWhoseFactIsRunTwiceIgnoringTheFailure
#pragma warning restore CA1812, xUnit1000
      {
         [XFRunTwiceIgnoringFailure] public void a_fact() => XunitRunOfAClass.Record(AFactRan);
      }

      [XF] public async Task the_fact_still_runs_once() => (await _runIgnoringTheFailure).Recorded.Must().SequenceEqual([AFactRan]);

      [XF] public async Task the_fact_still_fails_saying_so() =>
         (await _runIgnoringTheFailure).FailuresOfTheFacts.Must().HaveCount(1).Actual.Single()
                                       .Must().Contain($"{nameof(XFRunTwiceIgnoringFailureAttribute)}.RunTestAsync ran the test more than once");
   }
}
