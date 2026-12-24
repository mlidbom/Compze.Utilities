using Compze.Must;
using static Compze.Must.MustActions;

namespace Compze.xUnitBDD.Tests.SharingOneScenario;

public class When_something_that_outlives_a_shared_scenario_uses_it : ISharesOneScenario
{
   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassThatSomethingOutlives)));

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassThatSomethingOutlives : ISharesOneScenario
#pragma warning restore CA1812, xUnit1000
   {
      readonly PartOfAScenario _part = ThePart();

      internal static CapturedExecutionContext? ContextThatOutlivesIt { get; private set; }

      public AClassThatSomethingOutlives() =>
         ISharesOneScenario.RunOnce(() => ContextThatOutlivesIt = new CapturedExecutionContext());

      [XF] public void a_fact() => XunitRunOfAClass.Record($"a fact looked at {_part}");

      internal static PartOfAScenario ThePart() => ISharesOneScenario.BuildOnce(() => new PartOfAScenario("the part"));
   }

   [XF] public async Task BuildOnce_does_not_give_it_a_part_built_before_the_scenario_ended_but_says_that_it_has_ended() =>
      (await WhyItFailsOnceTheScenarioHasEnded(() => AClassThatSomethingOutlives.ThePart()))
        .Must().Contain($"calls {nameof(ISharesOneScenario)}.{nameof(ISharesOneScenario.BuildOnce)} after its scenario has ended");

   [XF] public async Task BuildOnce_does_not_build_a_new_part_but_says_that_the_scenario_has_ended()
   {
      var isBuilt = false;
      (await WhyItFailsOnceTheScenarioHasEnded(() => ISharesOneScenario.BuildOnce(() => isBuilt = true)))
        .Must().Contain($"calls {nameof(ISharesOneScenario)}.{nameof(ISharesOneScenario.BuildOnce)} after its scenario has ended");
      isBuilt.Must().BeFalse();
   }

   [XF] public async Task RunOnce_does_not_run_the_action_but_says_that_the_scenario_has_ended()
   {
      var hasRun = false;
      (await WhyItFailsOnceTheScenarioHasEnded(() => ISharesOneScenario.RunOnce(() => hasRun = true)))
        .Must().Contain($"calls {nameof(ISharesOneScenario)}.{nameof(ISharesOneScenario.RunOnce)} after its scenario has ended");
      hasRun.Must().BeFalse();
   }

   async Task<string> WhyItFailsOnceTheScenarioHasEnded(Action usesTheScenario)
   {
      (await _run).Summary.Failed.Must().Be(0);
      return Invoking(() => AClassThatSomethingOutlives.ContextThatOutlivesIt!.Run(usesTheScenario)).Must().Throw<InvalidOperationException>().Which.Message;
   }
}
