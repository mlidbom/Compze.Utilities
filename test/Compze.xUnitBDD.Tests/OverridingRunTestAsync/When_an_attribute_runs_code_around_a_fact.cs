using System.Globalization;
using System.Runtime.CompilerServices;
using Compze.Must;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync;

public class When_an_attribute_runs_code_around_a_fact : ISharesOneScenario
{
   const string CultureOfTheAttribute = "ja-JP";

   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWhoseFactPasses)));

   [AttributeUsage(AttributeTargets.Method)]
   sealed class XFWithCodeAroundItAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
      : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
   {
      protected override async ValueTask RunTestAsync(Func<ValueTask> runTest)
      {
         XunitRunOfAClass.Record("before");
         CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(CultureOfTheAttribute);
         await runTest();
         XunitRunOfAClass.Record("after");
      }
   }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassWhoseFactPasses : IDisposable
#pragma warning restore CA1812, xUnit1000
   {
      public AClassWhoseFactPasses() => XunitRunOfAClass.Record("constructed");
      public void Dispose() => XunitRunOfAClass.Record("disposed");

      [XFWithCodeAroundIt] public void a_fact() => XunitRunOfAClass.Record($"ran with the culture {CultureInfo.CurrentCulture.Name}");
   }

   [XF] public async Task it_runs_before_the_constructor_and_after_the_disposal_and_what_it_sets_flows_to_the_fact() =>
      (await _run).Recorded.Must().SequenceEqual(["before", "constructed", $"ran with the culture {CultureOfTheAttribute}", "disposed", "after"]);

   [XF] public async Task the_fact_passes() => (await _run).Summary.Must().Satisfy(it => it is { Total: 1, Failed: 0 });

   public class and_the_fact_fails : When_an_attribute_runs_code_around_a_fact
   {
      const string WhyTheFactFails = "The fact failed.";

      readonly Task<XunitRunOfAClass> _runOfAFactThatFails = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWhoseFactFails)));

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
      internal sealed class AClassWhoseFactFails
#pragma warning restore CA1812, xUnit1000
      {
         [XFWithCodeAroundIt] public void a_fact() => throw new InvalidOperationException(WhyTheFactFails);
      }

      [XF] public async Task the_fact_is_reported_failed_with_its_own_exception() => (await _runOfAFactThatFails).FailuresOfTheFacts.Must().SequenceEqual([WhyTheFactFails]);
      [XF] public async Task the_code_after_it_runs_too() => (await _runOfAFactThatFails).Recorded.Must().SequenceEqual(["before", "after"]);
   }

   public class and_the_fact_is_skipped : When_an_attribute_runs_code_around_a_fact
   {
      readonly Task<XunitRunOfAClass> _runOfASkippedFact = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWhoseFactIsSkipped)));

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
      internal sealed class AClassWhoseFactIsSkipped
#pragma warning restore CA1812, xUnit1000
      {
         [XFWithCodeAroundIt(Skip = "It is skipped.")] public void a_fact() => XunitRunOfAClass.Record("ran");
      }

      [XF] public async Task neither_the_code_nor_the_fact_runs() => (await _runOfASkippedFact).Recorded.Must().BeEmpty();
      [XF] public async Task the_fact_is_reported_skipped() => (await _runOfASkippedFact).Summary.Must().Satisfy(it => it is { Skipped: 1, Failed: 0 });
   }
}
