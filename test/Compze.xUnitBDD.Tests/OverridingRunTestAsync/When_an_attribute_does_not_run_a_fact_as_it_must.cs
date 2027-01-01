using System.Runtime.CompilerServices;
using Compze.Must;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync;

public class When_an_attribute_does_not_run_a_fact_as_it_must
{
   const string AFactRan = "a fact ran";
   const string WhyTheAttributeThrows = "The attribute failed.";

   static readonly TaskCompletionSource<Func<ValueTask>> RunTestOfTheAttributeThatIsDone = new();

   enum Mistake
   {
      NeverRunsIt,
      DoesNotAwaitIt,
      RunsItTwice,
      RunsItTwiceAndIgnoresWhyThatFails,
      ThrowsBeforeIt,
      ThrowsAfterIt
   }

   [AttributeUsage(AttributeTargets.Method)]
   sealed class XFWithMistakeAttribute(Mistake mistake, [CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
      : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
   {
      readonly Mistake _mistake = mistake;

      protected override async ValueTask RunTestAsync(Func<ValueTask> runTest)
      {
         switch(_mistake)
         {
            case Mistake.NeverRunsIt:
               RunTestOfTheAttributeThatIsDone.SetResult(runTest);
               break;
            case Mistake.DoesNotAwaitIt:
               _ = runTest().AsTask();
               break;
            case Mistake.RunsItTwice:
               await runTest();
               await runTest();
               break;
            case Mistake.RunsItTwiceAndIgnoresWhyThatFails:
               await runTest();
               _ = runTest().AsTask();
               break;
            case Mistake.ThrowsBeforeIt:
               throw new InvalidOperationException(WhyTheAttributeThrows);
            case Mistake.ThrowsAfterIt:
               await runTest();
               throw new InvalidOperationException(WhyTheAttributeThrows);
            default:
               throw new InvalidOperationException($"There is no mistake {_mistake}.");
         }
      }
   }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassWithAFactForEachMistake
#pragma warning restore CA1812, xUnit1000
   {
      [XFWithMistake(Mistake.NeverRunsIt)] public void never_run() => XunitRunOfAClass.Record(AFactRan);
      [XFWithMistake(Mistake.RunsItTwice)] public void run_twice() => XunitRunOfAClass.Record(AFactRan);
      [XFWithMistake(Mistake.RunsItTwiceAndIgnoresWhyThatFails)] public void run_twice_ignoring_why_that_fails() => XunitRunOfAClass.Record(AFactRan);
      [XFWithMistake(Mistake.ThrowsBeforeIt)] public void whose_attribute_throws_before_it() => XunitRunOfAClass.Record(AFactRan);
      [XFWithMistake(Mistake.ThrowsAfterIt)] public void whose_attribute_throws_after_it() => XunitRunOfAClass.Record(AFactRan);

      [XFWithMistake(Mistake.DoesNotAwaitIt)] public async Task not_awaited()
      {
         XunitRunOfAClass.Record(AFactRan);
         await new TaskCompletionSource().Task;
      }
   }

   static Task<XunitRunOfAClass> RunOf(string fact) => XunitRunOfAClass.Of(typeof(AClassWithAFactForEachMistake), factsAFilterPicked: [fact]);

   [XF] public async Task a_fact_that_it_never_runs_fails_saying_so_and_can_not_be_run_afterwards()
   {
      var run = await RunOf(nameof(AClassWithAFactForEachMistake.never_run));
      var runTest = await RunTestOfTheAttributeThatIsDone.Task;

      run.FailuresOfTheFacts.Must().HaveCount(1).Satisfy(it => it.Single().Contains($"{nameof(XFWithMistakeAttribute)}.RunTestAsync never ran the test", StringComparison.Ordinal));
      (await MustActions.InvokingAsync(async () => await runTest()).Must().ThrowAsync<InvalidOperationException>()).Which.Message.Must().Contain("ran the test after it was done itself");
      run.Recorded.Must().BeEmpty();
   }

   [XF] public async Task a_fact_that_still_runs_when_it_is_done_fails_saying_so() =>
      (await RunOf(nameof(AClassWithAFactForEachMistake.not_awaited)))
     .FailuresOfTheFacts.Must().HaveCount(1).Satisfy(it => it.Single().Contains($"{nameof(XFWithMistakeAttribute)}.RunTestAsync was done before the test was", StringComparison.Ordinal));

   [XF] public async Task a_fact_that_it_runs_twice_runs_once_and_fails_saying_so() =>
      MustHaveRunOnceAndFailedSaying(await RunOf(nameof(AClassWithAFactForEachMistake.run_twice)), $"{nameof(XFWithMistakeAttribute)}.RunTestAsync ran the test more than once");

   [XF] public async Task a_fact_that_it_runs_twice_fails_saying_so_even_when_it_ignores_why_the_second_run_failed() =>
      MustHaveRunOnceAndFailedSaying(await RunOf(nameof(AClassWithAFactForEachMistake.run_twice_ignoring_why_that_fails)), $"{nameof(XFWithMistakeAttribute)}.RunTestAsync ran the test more than once");

   [XF] public async Task a_fact_that_passed_fails_with_its_exception_when_it_throws_after_it() =>
      MustHaveRunOnceAndFailedSaying(await RunOf(nameof(AClassWithAFactForEachMistake.whose_attribute_throws_after_it)), WhyTheAttributeThrows);

   [XF] public async Task a_fact_fails_with_its_exception_and_does_not_run_when_it_throws_before_it()
   {
      var run = await RunOf(nameof(AClassWithAFactForEachMistake.whose_attribute_throws_before_it));
      run.FailuresOfTheFacts.Must().SequenceEqual([WhyTheAttributeThrows]);
      run.Recorded.Must().BeEmpty();
   }

   static void MustHaveRunOnceAndFailedSaying(XunitRunOfAClass run, string why)
   {
      run.Recorded.Must().SequenceEqual([AFactRan]);
      run.FailuresOfTheFacts.Must().HaveCount(1).Satisfy(it => it.Single().Contains(why, StringComparison.Ordinal));
   }
}
