using System.Runtime.CompilerServices;
using Compze.Must;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync.FailingAFact;

public class When_an_attribute_throws_after_it_has_run_a_fact : ISharesOneScenario
{
   const string AFactRan = "a fact ran";
   const string WhyTheAttributeThrows = "The attribute failed.";

   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWhoseAttributeThrowsAfterItsFact)));

   [AttributeUsage(AttributeTargets.Method)]
   sealed class XFThrowingAfterTestAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
      : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
   {
      protected override async ValueTask RunTestAsync(Func<ValueTask> runTest)
      {
         await runTest();
         throw new InvalidOperationException(WhyTheAttributeThrows);
      }
   }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassWhoseAttributeThrowsAfterItsFact
#pragma warning restore CA1812, xUnit1000
   {
      [XFThrowingAfterTest] public void a_fact_that_passes() => XunitRunOfAClass.Record(AFactRan);
   }

   [XF] public async Task a_fact_that_passed_fails_with_its_exception() => (await _run).FailuresOfTheFacts.Must().SequenceEqual([WhyTheAttributeThrows]);
   [XF] public async Task the_fact_runs_once() => (await _run).Recorded.Must().SequenceEqual([AFactRan]);
}
