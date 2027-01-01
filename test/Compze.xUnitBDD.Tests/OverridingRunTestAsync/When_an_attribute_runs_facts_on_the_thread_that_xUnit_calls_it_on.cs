using System.Runtime.CompilerServices;
using Compze.Must;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync;

public class When_an_attribute_runs_facts_on_the_thread_that_xUnit_calls_it_on
{
   [XF] public async Task xUnit_runs_all_the_facts_of_the_class_on_that_thread() =>
      (await RunOnAThreadOutsideTheThreadPool(typeof(AClassThatRecordsItsThreads))).Recorded.Must().HaveCount(4).Satisfy(it => it.Distinct().Count() == 1);

   /// <summary>Outside the thread pool, since a switch to the pool from one of its own threads may continue on that same thread, and so go unnoticed.</summary>
   static Task<XunitRunOfAClass> RunOnAThreadOutsideTheThreadPool(Type testClass) =>
      Task.Factory.StartNew(() => XunitRunOfAClass.Of(testClass), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default).Unwrap();

   [AttributeUsage(AttributeTargets.Method)]
   sealed class XFAwaitingItsFactAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
      : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
   {
      protected override async ValueTask RunTestAsync(Func<ValueTask> runTest) => await runTest();
   }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassThatRecordsItsThreads
#pragma warning restore CA1812, xUnit1000
   {
      [XF] public void a_plain_fact() => RecordTheThread();
      [XF] public void another_plain_fact() => RecordTheThread();
      [XFAwaitingItsFact] public void a_fact_with_an_overriding_attribute() => RecordTheThread();
      [XFAwaitingItsFact] public void another_fact_with_an_overriding_attribute() => RecordTheThread();

      static void RecordTheThread() => XunitRunOfAClass.Record($"ran on thread {Environment.CurrentManagedThreadId}");
   }
}
