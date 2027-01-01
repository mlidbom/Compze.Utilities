using System.Runtime.CompilerServices;
using Compze.Must;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync.FailingAFact;

public class When_an_attribute_does_not_await_a_fact : ISharesOneScenario
{
   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWhoseFactIsNotAwaited)));

   [AttributeUsage(AttributeTargets.Method)]
   sealed class XFNotAwaitedAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
      : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
   {
      protected override ValueTask RunTestAsync(Func<ValueTask> runTest)
      {
         _ = runTest().AsTask();
         return ValueTask.CompletedTask;
      }
   }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassWhoseFactIsNotAwaited
#pragma warning restore CA1812, xUnit1000
   {
      [XFNotAwaited] public async Task a_fact_that_never_finishes() => await new TaskCompletionSource().Task;
   }

   [XF] public async Task a_fact_that_still_runs_when_the_attribute_is_done_fails_saying_so() =>
      (await _run).FailuresOfTheFacts.Must().HaveCount(1).Actual.Single()
                  .Must().Contain($"{nameof(XFNotAwaitedAttribute)}.RunTestAsync was done before the test was");
}
