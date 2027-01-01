using System.Runtime.CompilerServices;
using Compze.Must;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync;

public class When_an_attribute_has_run_a_fact_on_another_thread : ISharesOneScenario
{
   const string APlainFactRan = "a plain fact ran";
   const string TheSharedScenarioWasDisposed = "the shared scenario was disposed";

   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWithFactsOnTwoThreads)));

   [XF] public async Task a_plain_fact_after_it_does_not_run_on_that_thread() => (await _run).Recorded.Must().Contain(OffTheDedicatedThread(APlainFactRan));
   [XF] public async Task the_shared_scenario_is_not_disposed_on_that_thread() => (await _run).Recorded.Must().Contain(OffTheDedicatedThread(TheSharedScenarioWasDisposed));

   public class and_xUnit_runs_facts_in_parallel_with_its_conservative_algorithm : When_an_attribute_has_run_a_fact_on_another_thread
   {
      readonly Task<XunitRunOfAClass> _parallelRun = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWithFactsOnTwoThreads), ParallelMode.All, parallelAlgorithm: ParallelAlgorithm.Conservative));

      [XF] public async Task a_plain_fact_does_not_run_on_that_thread() => (await _parallelRun).Recorded.Must().Contain(OffTheDedicatedThread(APlainFactRan));
      [XF] public async Task the_shared_scenario_is_not_disposed_on_that_thread_either() => (await _parallelRun).Recorded.Must().Contain(OffTheDedicatedThread(TheSharedScenarioWasDisposed));
   }

   public class and_xUnit_runs_facts_in_parallel_with_its_aggressive_algorithm : When_an_attribute_has_run_a_fact_on_another_thread
   {
      readonly Task<XunitRunOfAClass> _parallelRun = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWithFactsOnTwoThreads), ParallelMode.All, parallelAlgorithm: ParallelAlgorithm.Aggressive));

      [XF] public async Task a_plain_fact_does_not_run_on_that_thread() => (await _parallelRun).Recorded.Must().Contain(OffTheDedicatedThread(APlainFactRan));
      [XF] public async Task the_shared_scenario_is_not_disposed_on_that_thread_either() => (await _parallelRun).Recorded.Must().Contain(OffTheDedicatedThread(TheSharedScenarioWasDisposed));
   }

   public class and_then_throws_on_that_thread : When_an_attribute_has_run_a_fact_on_another_thread
   {
      const string WhyTheAttributeThrows = "The attribute failed.";

      readonly Task<XunitRunOfAClass> _runWithAnAttributeThatThrows = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWithFactsWhoseAttributeThrowsOnTheDedicatedThread)));

      [XF] public async Task the_fact_fails_with_its_exception() => (await _runWithAnAttributeThatThrows).FailuresOfTheFacts.Must().SequenceEqual([WhyTheAttributeThrows, WhyTheAttributeThrows]);
      [XF] public async Task a_plain_fact_after_it_does_not_run_on_that_thread_either() => (await _runWithAnAttributeThatThrows).Recorded.Must().Contain(OffTheDedicatedThread(APlainFactRan));
      [XF] public async Task the_shared_scenario_is_not_disposed_on_that_thread_either() => (await _runWithAnAttributeThatThrows).Recorded.Must().Contain(OffTheDedicatedThread(TheSharedScenarioWasDisposed));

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
      [TestMethodOrderer(typeof(UnorderedTestMethodOrderer))]
      internal sealed class AClassWithFactsWhoseAttributeThrowsOnTheDedicatedThread : ASharedScenarioThatRecordsWhereItIsDisposed
#pragma warning restore CA1812, xUnit1000
      {
         [XFThrowingOnDedicatedThread] public void a_fact_on_the_dedicated_thread() {}
         [XF] public void a_plain_fact() => RecordWhere(APlainFactRan);
         [XFThrowingOnDedicatedThread] public void another_fact_on_the_dedicated_thread() {}
      }
   }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   [TestMethodOrderer(typeof(UnorderedTestMethodOrderer))]
   internal sealed class AClassWithFactsOnTwoThreads : ASharedScenarioThatRecordsWhereItIsDisposed
#pragma warning restore CA1812, xUnit1000
   {
      [XFOnDedicatedThread] public void a_fact_on_the_dedicated_thread() {}
      [XF] public void a_plain_fact() => RecordWhere(APlainFactRan);
      [XFOnDedicatedThread] public void another_fact_on_the_dedicated_thread() {}
   }

   /// <summary>
   /// The scenario of a class whose plain fact is between two that run on the <see cref="DedicatedThread"/>, in the order that xUnit<br/>
   /// runs them: so a fact on that thread comes just before the plain one, and another just before the disposal of the scenario.
   /// </summary>
   internal abstract class ASharedScenarioThatRecordsWhereItIsDisposed : ISharesOneScenario
   {
      protected ASharedScenarioThatRecordsWhereItIsDisposed() => ISharesOneScenario.BuildOnce(() => new Part());

      sealed class Part : IDisposable
      {
         public void Dispose() => RecordWhere(TheSharedScenarioWasDisposed);
      }
   }

   static void RecordWhere(string happening) =>
      XunitRunOfAClass.Record(DedicatedThread.CurrentThreadName == DedicatedThread.Name ? $"{happening} on the dedicated thread" : OffTheDedicatedThread(happening));

   static string OffTheDedicatedThread(string happening) => $"{happening} off the dedicated thread";
}
