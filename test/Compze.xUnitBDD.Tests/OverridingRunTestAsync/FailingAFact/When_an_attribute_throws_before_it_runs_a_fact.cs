using System.Runtime.CompilerServices;
using Compze.Must;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync.FailingAFact;

public class When_an_attribute_throws_before_it_runs_a_fact : ISharesOneScenario
{
   const string WhyTheAttributeThrows = "The attribute failed.";

   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWhoseAttributeThrowsBeforeItsFact)));

   [AttributeUsage(AttributeTargets.Method)]
   sealed class XFThrowingBeforeTestAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
      : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
   {
      protected override ValueTask RunTestAsync(Func<ValueTask> runTest) => throw new InvalidOperationException(WhyTheAttributeThrows);
   }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassWhoseAttributeThrowsBeforeItsFact
#pragma warning restore CA1812, xUnit1000
   {
      [XFThrowingBeforeTest] public void a_fact() => XunitRunOfAClass.Record("a fact ran");
   }

   [XF] public async Task the_fact_fails_with_its_exception() => (await _run).FailuresOfTheFacts.Must().SequenceEqual([WhyTheAttributeThrows]);
   [XF] public async Task the_fact_does_not_run() => (await _run).Recorded.Must().BeEmpty();
}
