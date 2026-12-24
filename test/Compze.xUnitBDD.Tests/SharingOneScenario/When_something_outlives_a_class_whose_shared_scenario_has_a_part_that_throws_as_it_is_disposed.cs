using Compze.Must;

namespace Compze.xUnitBDD.Tests.SharingOneScenario;

public class When_something_outlives_a_class_whose_shared_scenario_has_a_part_that_throws_as_it_is_disposed : ISharesOneScenario
{
   const string ThePartBuiltBefore = "the part built before";
   const string ThePartThatThrows = "the part that throws";
   const string ThePartBuiltAfter = "the part built after";

   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWhosePartThrowsAsItIsDisposed)));

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassWhosePartThrowsAsItIsDisposed : ISharesOneScenario
#pragma warning restore CA1812, xUnit1000
   {
      internal static readonly FollowedObjects Followed = new();
      internal static CapturedExecutionContext? ContextThatOutlivesIt { get; private set; }

      readonly PartOfAScenario _before = ISharesOneScenario.BuildOnce(() => Followed.Follow(ThePartBuiltBefore, new PartOfAScenario(ThePartBuiltBefore)));
      readonly PartOfAScenarioThatFailsToDispose _throws = ISharesOneScenario.BuildOnce(() => Followed.Follow(ThePartThatThrows, new PartOfAScenarioThatFailsToDispose(ThePartThatThrows)));
      readonly PartOfAScenario _after = ISharesOneScenario.BuildOnce(() => Followed.Follow(ThePartBuiltAfter, new PartOfAScenario(ThePartBuiltAfter)));

      public AClassWhosePartThrowsAsItIsDisposed() =>
         ISharesOneScenario.RunOnce(() => ContextThatOutlivesIt = new CapturedExecutionContext());

      [XF] public void a_fact() => XunitRunOfAClass.Record($"a fact looked at {_before}, {_throws} and {_after}");
   }

   [XF] public async Task the_part_that_throws_is_freed() =>
      (await IsFreedOnceTheClassHasFailedToCleanUp(ThePartThatThrows)).Must().BeTrue();

   [XF] public async Task the_part_built_before_it_is_freed() =>
      (await IsFreedOnceTheClassHasFailedToCleanUp(ThePartBuiltBefore)).Must().BeTrue();

   [XF] public async Task the_part_built_after_it_is_freed() =>
      (await IsFreedOnceTheClassHasFailedToCleanUp(ThePartBuiltAfter)).Must().BeTrue();

   async Task<bool> IsFreedOnceTheClassHasFailedToCleanUp(string name)
   {
      (await _run).FailuresToCleanUpTheClass.Must().HaveCount(1);
      return await AClassWhosePartThrowsAsItIsDisposed.Followed.IsFreed(name);
   }
}
