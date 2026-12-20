using Compze.Must;
using static Compze.Must.MustActions;

namespace Compze.xUnitBDD.Tests.SharingOneScenario;

public class When_a_class_that_does_not_share_one_scenario_calls_RunOnce
{
   [XF] public void it_reports_the_call_and_the_missing_interface() =>
      Invoking(() => ISharesOneScenario.RunOnce(() => { })).Must().Throw<InvalidOperationException>().Which.Message
        .Must().Contain($"calls {nameof(ISharesOneScenario)}.{nameof(ISharesOneScenario.RunOnce)}, so it must implement {nameof(ISharesOneScenario)}");
}
