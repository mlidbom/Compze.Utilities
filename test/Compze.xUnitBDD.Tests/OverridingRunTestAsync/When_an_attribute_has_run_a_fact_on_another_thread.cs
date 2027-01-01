using System.Runtime.CompilerServices;
using Compze.Must;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync;

public abstract class When_an_attribute_has_run_a_fact_on_another_thread : ISharesOneScenario
{
   const string APlainFactRan = "a plain fact ran";
   const string TheSharedScenarioWasDisposed = "the shared scenario was disposed";

   readonly Task<XunitRunOfAClass> _run;

   When_an_attribute_has_run_a_fact_on_another_thread(Func<Task<XunitRunOfAClass>> runClass) => _run = ISharesOneScenario.BuildOnce(runClass);

   [Fact] public async Task a_plain_fact_does_not_run_on_that_thread() => (await _run).Recorded.Must().Contain(OffDedicatedThread(APlainFactRan));
   [Fact] public async Task the_shared_scenario_is_not_disposed_on_that_thread() => (await _run).Recorded.Must().Contain(OffDedicatedThread(TheSharedScenarioWasDisposed));

   // ReSharper disable UnusedMember.Global xUnit runs the facts that these classes inherit, which ReSharper doesn't see.
   public class and_xUnit_runs_facts_one_at_a_time() : When_an_attribute_has_run_a_fact_on_another_thread(
      () => XunitRunOfAClass.Of(typeof(AClassWithFactsOnTwoThreads)));

   public class and_xUnit_runs_facts_in_parallel_with_its_conservative_algorithm() : When_an_attribute_has_run_a_fact_on_another_thread(
      () => XunitRunOfAClass.Of(typeof(AClassWithFactsOnTwoThreads), ParallelMode.All, parallelAlgorithm: ParallelAlgorithm.Conservative));

   public class and_xUnit_runs_facts_in_parallel_with_its_aggressive_algorithm() : When_an_attribute_has_run_a_fact_on_another_thread(
      () => XunitRunOfAClass.Of(typeof(AClassWithFactsOnTwoThreads), ParallelMode.All, parallelAlgorithm: ParallelAlgorithm.Aggressive));
   // ReSharper restore UnusedMember.Global

   public class and_then_throws_on_that_thread() : When_an_attribute_has_run_a_fact_on_another_thread(
      () => XunitRunOfAClass.Of(typeof(AClassWithFactsWhoseAttributeThrowsOnTheDedicatedThread)))
   {
      const string WhyTheAttributeThrows = "The attribute failed.";

      [XF] public async Task the_fact_fails_with_its_exception() => (await _run).FailuresOfTheFacts.Must().SequenceEqual([WhyTheAttributeThrows, WhyTheAttributeThrows]);

      [AttributeUsage(AttributeTargets.Method)]
      sealed class XFThrowingOnDedicatedThreadAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
         : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
      {
         protected override ValueTask RunTestAsync(Func<ValueTask> runTest) => DedicatedThread.Instance.RunAsync(async () =>
         {
            await runTest();
            throw new InvalidOperationException(WhyTheAttributeThrows);
         });
      }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
      internal sealed class AClassWithFactsWhoseAttributeThrowsOnTheDedicatedThread : AClassWithAPlainFactBetweenTwoOnTheDedicatedThread
#pragma warning restore CA1812, xUnit1000
      {
         [XFThrowingOnDedicatedThread] public void a_fact_on_the_dedicated_thread() {}
         [XF] public void a_plain_fact() => RecordWithThread(APlainFactRan);
         [XFThrowingOnDedicatedThread] public void another_fact_on_the_dedicated_thread() {}
      }
   }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassWithFactsOnTwoThreads : AClassWithAPlainFactBetweenTwoOnTheDedicatedThread
#pragma warning restore CA1812, xUnit1000
   {
      [XFOnDedicatedThread] public void a_fact_on_the_dedicated_thread() {}
      [XF] public void a_plain_fact() => RecordWithThread(APlainFactRan);
      [XFOnDedicatedThread] public void another_fact_on_the_dedicated_thread() {}
   }

   /// <summary>
   /// A class whose plain fact is declared between two that run on the <see cref="DedicatedThread"/>. xUnit runs them in that order:<br/>
   /// so a fact on that thread comes just before the plain one, and another just before the disposal of the shared scenario.
   /// </summary>
   [TestMethodOrderer(typeof(UnorderedTestMethodOrderer))]
   internal abstract class AClassWithAPlainFactBetweenTwoOnTheDedicatedThread : ISharesOneScenario
   {
      protected AClassWithAPlainFactBetweenTwoOnTheDedicatedThread() => ISharesOneScenario.BuildOnce(() => new PartThatRecordsItsDisposal());

      sealed class PartThatRecordsItsDisposal : IDisposable
      {
         public void Dispose() => RecordWithThread(TheSharedScenarioWasDisposed);
      }
   }

   static void RecordWithThread(string happening) =>
      XunitRunOfAClass.Record(DedicatedThread.IsCurrent ? $"{happening} on the dedicated thread" : OffDedicatedThread(happening));

   static string OffDedicatedThread(string happening) => $"{happening} off the dedicated thread";
}
