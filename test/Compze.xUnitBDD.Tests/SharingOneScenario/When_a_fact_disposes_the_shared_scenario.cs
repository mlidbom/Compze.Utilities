using Compze.Must;
using static Compze.Must.MustActions;

namespace Compze.xUnitBDD.Tests.SharingOneScenario;

public class When_a_fact_disposes_the_shared_scenario : ISharesOneScenario
{
   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWhoseFactDisposesTheScenario)));

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassWhoseFactDisposesTheScenario(SharedScenario scenario) : ISharesOneScenario
#pragma warning restore CA1812, xUnit1000
   {
      readonly SharedScenario _scenario = scenario;

      [XF] public async Task a_fact()
      {
         ThePart();
         await _scenario.DisposeAsync();
         XunitRunOfAClass.Record("the scenario is disposed");
         XunitRunOfAClass.Record(WhyItFails(() => ThePart()));
         XunitRunOfAClass.Record(WhyItFails(() => ISharesOneScenario.BuildOnce(() => new PartOfAScenario("a new part"))));
      }

      static PartOfAScenario ThePart() => ISharesOneScenario.BuildOnce(() => new PartOfAScenario("the part"));

      static string WhyItFails(Action usesTheScenario) => Invoking(usesTheScenario).Must().Throw<InvalidOperationException>().Which.Message;
   }

   [XF] public async Task its_part_is_disposed_then_and_not_again_as_the_class_finishes() =>
      (await _run).Recorded.Where(it => !SaysThatTheScenarioHasEnded(it)).Must().SequenceEqual(["the part built", "the part disposed", "the scenario is disposed"]);

   [XF] public async Task each_call_of_BuildOnce_after_that_fails_saying_that_the_scenario_has_ended() =>
      (await _run).Recorded.Where(SaysThatTheScenarioHasEnded).Must().HaveCount(2);

   [XF] public async Task a_new_part_is_not_built_after_that() =>
      (await _run).Recorded.Contains("a new part built").Must().BeFalse();

   [XF] public async Task the_class_passes_and_cleans_up_without_failing()
   {
      (await _run).FailuresOfTheFacts.Must().BeEmpty();
      (await _run).FailuresToCleanUpTheClass.Must().BeEmpty();
   }

   static bool SaysThatTheScenarioHasEnded(string failure) =>
      failure.Contains($"calls {nameof(ISharesOneScenario)}.{nameof(ISharesOneScenario.BuildOnce)} after its scenario has ended", StringComparison.Ordinal);
}
