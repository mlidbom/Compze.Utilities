using Compze.Must;
using Xunit;
using Xunit.Sdk;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync;

public class When_an_attribute_runs_a_fact_on_another_thread : ISharesOneScenario
{
   readonly string? _threadOfTheConstructor = DedicatedThread.NameOfTheThreadThatRunsNow;
   readonly string _partOfTheScenario = ISharesOneScenario.BuildOnce(() => "the part");

   [XFOnDedicatedThread] public void the_constructor_runs_on_that_thread() => _threadOfTheConstructor.Must().Be(DedicatedThread.Name);
   [XFOnDedicatedThread] public void the_fact_runs_on_that_thread() => DedicatedThread.NameOfTheThreadThatRunsNow.Must().Be(DedicatedThread.Name);

   [XFOnDedicatedThread] public async Task the_fact_continues_on_that_thread_after_an_await()
   {
      await Task.Delay(1, TestContext.Current.CancellationToken);
      DedicatedThread.NameOfTheThreadThatRunsNow.Must().Be(DedicatedThread.Name);
   }

   [XFOnDedicatedThread(Timeout = 60_000)] public async Task a_fact_with_a_timeout_and_its_constructor_run_on_that_thread()
   {
      var threadOfTheFact = DedicatedThread.NameOfTheThreadThatRunsNow;
      await Task.Delay(1, TestContext.Current.CancellationToken);
      new[] { _threadOfTheConstructor, threadOfTheFact, DedicatedThread.NameOfTheThreadThatRunsNow }
        .Must().SequenceEqual([DedicatedThread.Name, DedicatedThread.Name, DedicatedThread.Name]);
   }

   [XF] public async Task a_fact_that_takes_longer_than_its_timeout_fails() =>
      (await XunitRunOfAClass.Of(typeof(AClassWhoseFactTakesLongerThanItsTimeout))).FailuresOfTheFacts
     .Must().HaveCount(1).Satisfy(it => it.Single().Contains("timed out", StringComparison.Ordinal));

   [XFOnDedicatedThread] public void xUnits_context_of_the_test_is_there() =>
      TestContext.Current.TestMethod!.MethodName.Must().Be(nameof(xUnits_context_of_the_test_is_there));

   [XFOnDedicatedThread] public void the_fact_can_share_a_scenario() => _partOfTheScenario.Must().Be("the part");

   [XF] public async Task the_instance_of_the_class_is_disposed_on_that_thread() =>
      (await XunitRunOfAClass.Of(typeof(AClassThatRecordsItsThreads))).Recorded.Must().SequenceEqual(EveryStepOnTheDedicatedThread);

   [XF] public async Task all_of_it_stays_on_that_thread_when_xUnit_runs_facts_in_parallel_with_its_conservative_algorithm() =>
      (await XunitRunOfAClass.Of(typeof(AClassThatRecordsItsThreads), ParallelMode.All, parallelAlgorithm: ParallelAlgorithm.Conservative))
     .Recorded.Must().SequenceEqual(EveryStepOnTheDedicatedThread);

   //This algorithm replaces the SynchronizationContext of the thread that it schedules a test on.
   [XF] public async Task all_of_it_stays_on_that_thread_when_xUnit_runs_facts_in_parallel_with_its_aggressive_algorithm() =>
      (await XunitRunOfAClass.Of(typeof(AClassThatRecordsItsThreads), ParallelMode.All, parallelAlgorithm: ParallelAlgorithm.Aggressive))
     .Recorded.Must().SequenceEqual(EveryStepOnTheDedicatedThread);

   static IReadOnlyList<string> EveryStepOnTheDedicatedThread =>
   [
      $"constructed on {DedicatedThread.Name}",
      $"ran on {DedicatedThread.Name}",
      $"disposed on {DedicatedThread.Name}"
   ];

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips them: only XunitRunOfAClass has xUnit run them, for these specifications.
   internal sealed class AClassWhoseFactTakesLongerThanItsTimeout
   {
      [XFOnDedicatedThread(Timeout = 50)] public async Task a_fact() => await Task.Delay(Timeout.InfiniteTimeSpan, TestContext.Current.CancellationToken);
   }

   internal sealed class AClassThatRecordsItsThreads : IDisposable
   {
      public AClassThatRecordsItsThreads() => RecordThatItWas("constructed");
      public void Dispose() => RecordThatItWas("disposed");

      [XFOnDedicatedThread] public void a_fact() => RecordThatItWas("ran");

      static void RecordThatItWas(string what) => XunitRunOfAClass.Record($"{what} on {DedicatedThread.NameOfTheThreadThatRunsNow}");
   }
#pragma warning restore CA1812, xUnit1000
}
