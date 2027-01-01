using System.Runtime.CompilerServices;
using Compze.Must;
using static Compze.Must.MustActions;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync.FailingAFact;

public class When_an_attribute_never_runs_a_fact : ISharesOneScenario
{
   static readonly TaskCompletionSource<Func<ValueTask>> RunTestOfTheAttribute = new();

   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWhoseFactNeverRuns)));

   [AttributeUsage(AttributeTargets.Method)]
   sealed class XFNeverRunAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
      : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
   {
      protected override ValueTask RunTestAsync(Func<ValueTask> runTest)
      {
         RunTestOfTheAttribute.SetResult(runTest);
         return ValueTask.CompletedTask;
      }
   }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassWhoseFactNeverRuns
#pragma warning restore CA1812, xUnit1000
   {
      [XFNeverRun] public void a_fact() => XunitRunOfAClass.Record("a fact ran");
   }

   [XF] public async Task the_fact_fails_saying_so() =>
      (await _run).FailuresOfTheFacts.Must().HaveCount(1).Actual.Single()
                  .Must().Contain($"{nameof(XFNeverRunAttribute)}.RunTestAsync never ran the test");

   [XF] public async Task the_fact_does_not_run() => (await _run).Recorded.Must().BeEmpty();

   [XF] public async Task running_the_fact_once_the_attribute_is_done_throws_an_exception_saying_so()
   {
      await _run;
      var runTest = await RunTestOfTheAttribute.Task;
      (await InvokingAsync(async () => await runTest()).Must().ThrowAsync<InvalidOperationException>())
        .Which.Message.Must().Contain($"{nameof(XFNeverRunAttribute)}.RunTestAsync ran the test after it was done itself");
   }
}
