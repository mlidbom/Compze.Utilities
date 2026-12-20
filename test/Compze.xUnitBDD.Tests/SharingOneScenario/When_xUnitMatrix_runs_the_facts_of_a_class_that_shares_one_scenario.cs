using Compze.Must;

namespace Compze.xUnitBDD.Tests.SharingOneScenario;

public class When_xUnitMatrix_runs_the_facts_of_a_class_that_shares_one_scenario : ISharesOneScenario
{
   const string AFactUnder = "a fact under";

   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassThatSharesOneScenarioUnderEachCombination)));

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassThatSharesOneScenarioUnderEachCombination : ISharesOneScenario
#pragma warning restore CA1812, xUnit1000
   {
      readonly PartOfAScenario _part = ISharesOneScenario.BuildOnce(() => new PartOfAScenario($"animations {AnimationsMatrixAttribute.Animations}"));

      public AClassThatSharesOneScenarioUnderEachCombination()
      {
         ISharesOneScenario.RunOnce(FirstStep); ISharesOneScenario.RunOnce(SecondStep);
         ISharesOneScenario.RunOnce(FirstStep);
      }

      static void FirstStep() => XunitRunOfAClass.Record($"first step under {AnimationsMatrixAttribute.Animations}");
      static void SecondStep() => XunitRunOfAClass.Record($"second step under {AnimationsMatrixAttribute.Animations}");

      [AnimationsMatrix] public void a_fact() => LookAtThePart();
      [AnimationsMatrix] public void another_fact() => LookAtThePart();

      void LookAtThePart() => XunitRunOfAClass.Record($"{AFactUnder} {AnimationsMatrixAttribute.Animations} looked at {_part}");
   }

   [XF] public async Task its_two_facts_pass_under_each_of_the_two_combinations() =>
      (await _run).Summary.Must().Satisfy(it => it is { Total: 4, Failed: 0 });

   [XF] public async Task the_scenario_is_built_once_for_each_combination() =>
      (await _run).Recorded.Where(it => it.EndsWith(" built", StringComparison.Ordinal)).Order(StringComparer.Ordinal)
                  .Must().SequenceEqual(["animations Off built", "animations On built"]);

   [XF] public async Task each_action_at_each_call_site_runs_once_for_all_facts_under_each_combination() =>
      (await _run).Recorded.Where(it => it.Contains("step under", StringComparison.Ordinal)).Order(StringComparer.Ordinal)
                  .Must().SequenceEqual(["first step under Off", "first step under Off", "first step under On", "first step under On",
                                         "second step under Off", "second step under On"]);

   [XF] public async Task each_fact_looks_at_the_scenario_built_under_its_own_combination() =>
      LooksOfTheFacts(await _run).Must().Satisfy(it => it.All(look => look.StartsWith($"{AFactUnder} On looked at animations On #", StringComparison.Ordinal)
                                                                   || look.StartsWith($"{AFactUnder} Off looked at animations Off #", StringComparison.Ordinal)));

   [XF] public async Task the_facts_under_one_combination_look_at_the_same_scenario() =>
      LooksOfTheFacts(await _run).Distinct().Must().HaveCount(2);

   [XF] public async Task no_scenario_ends_until_the_facts_under_both_combinations_are_done() =>
      (await _run).Recorded.TakeWhile(it => !it.EndsWith(" disposed", StringComparison.Ordinal))
                  .Where(it => it.StartsWith(AFactUnder, StringComparison.Ordinal))
                  .Must().HaveCount(4);

   [XF] public async Task each_scenario_ends_as_the_class_finishes() =>
      (await _run).Recorded.Where(it => it.EndsWith(" disposed", StringComparison.Ordinal)).Order(StringComparer.Ordinal)
                  .Must().SequenceEqual(["animations Off disposed", "animations On disposed"]);

   static IReadOnlyList<string> LooksOfTheFacts(XunitRunOfAClass run) =>
      [.. run.Recorded.Where(it => it.StartsWith(AFactUnder, StringComparison.Ordinal))];
}
