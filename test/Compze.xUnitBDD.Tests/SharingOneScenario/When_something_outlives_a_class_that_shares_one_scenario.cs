using Compze.Must;

namespace Compze.xUnitBDD.Tests.SharingOneScenario;

public class When_something_outlives_a_class_that_shares_one_scenario : ISharesOneScenario
{
   const string TheScenario = "the scenario";
   const string ThePartThatIsNotDisposable = "the part that isn't disposable";
   const string TheDisposablePart = "the disposable part";
   const string WhatTheTaskCompletedWith = "what the task completed with";

   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassThatSomethingOutlives)));

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassThatSomethingOutlives : ISharesOneScenario
#pragma warning restore CA1812, xUnit1000
   {
      internal static readonly FollowedObjects Followed = new();
      internal static CapturedExecutionContext? ContextThatOutlivesIt { get; private set; }

      readonly object _notDisposable = ISharesOneScenario.BuildOnce(() => Followed.Follow(ThePartThatIsNotDisposable, new object()));
      readonly PartOfAScenario _disposable = ISharesOneScenario.BuildOnce(() => Followed.Follow(TheDisposablePart, new PartOfAScenario(TheDisposablePart)));
      readonly Task<PartOfAScenario> _task = ISharesOneScenario.BuildOnce(BuiltAsynchronously);

      public AClassThatSomethingOutlives(SharedScenario scenario)
      {
         Followed.Follow(TheScenario, scenario);
         ISharesOneScenario.RunOnce(() => ContextThatOutlivesIt = new CapturedExecutionContext());
      }

      [XF] public async Task a_fact() => XunitRunOfAClass.Record($"a fact looked at {_notDisposable}, {_disposable} and {await _task}");

      static async Task<PartOfAScenario> BuiltAsynchronously()
      {
         await Task.Yield();
         var part = new PartOfAScenario(WhatTheTaskCompletedWith);
         Followed.Follow(WhatTheTaskCompletedWith, part);
         return part;
      }
   }

   [XF] public async Task it_references_the_scenario_still()
   {
      await _run;
      AClassThatSomethingOutlives.Followed.IsInMemory(TheScenario).Must().BeTrue();
   }

   [XF] public async Task a_part_that_is_not_disposable_is_freed() =>
      (await IsFreedOnceTheClassHasFinished(ThePartThatIsNotDisposable)).Must().BeTrue();

   [XF] public async Task a_disposable_part_is_freed() =>
      (await IsFreedOnceTheClassHasFinished(TheDisposablePart)).Must().BeTrue();

   [XF] public async Task what_a_part_that_is_a_task_completed_with_is_freed() =>
      (await IsFreedOnceTheClassHasFinished(WhatTheTaskCompletedWith)).Must().BeTrue();

   async Task<bool> IsFreedOnceTheClassHasFinished(string name)
   {
      (await _run).Summary.Failed.Must().Be(0);
      return await AClassThatSomethingOutlives.Followed.IsFreed(name);
   }
}
