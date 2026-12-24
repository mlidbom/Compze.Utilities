using Compze.Must;

namespace Compze.xUnitBDD.Tests.SharingOneScenario;

public class When_a_part_of_a_shared_scenario_calls_BuildOnce_as_it_is_disposed : ISharesOneScenario
{
   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassWhosePartCallsBuildOnceAsItIsDisposed)));

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassWhosePartCallsBuildOnceAsItIsDisposed : ISharesOneScenario
#pragma warning restore CA1812, xUnit1000
   {
      readonly PartOfAScenario _first = ISharesOneScenario.BuildOnce(() => new PartOfAScenario("first"));
      readonly PartThatCallsBuildOnceAsItIsDisposed _second = ISharesOneScenario.BuildOnce(() => new PartThatCallsBuildOnceAsItIsDisposed());

      [XF] public void a_fact() => XunitRunOfAClass.Record($"a fact looked at {_first} and {_second}");
   }

   sealed class PartThatCallsBuildOnceAsItIsDisposed : IDisposable
   {
      public void Dispose() => ISharesOneScenario.BuildOnce(() => new PartOfAScenario("the part it asks for"));
   }

   [XF] public async Task the_part_it_asks_for_is_not_built() =>
      (await _run).Recorded.Contains("the part it asks for built").Must().BeFalse();

   [XF] public async Task the_call_fails_saying_that_the_scenario_has_ended() =>
      (await _run).FailuresToCleanUpTheClass
                  .Must().Satisfy(it => it.Count == 1 && it[0].Contains($"calls {nameof(ISharesOneScenario)}.{nameof(ISharesOneScenario.BuildOnce)} after its scenario has ended", StringComparison.Ordinal));

   [XF] public async Task the_parts_built_before_it_are_disposed_still() =>
      (await _run).Recorded.Must().Contain("first disposed");
}
