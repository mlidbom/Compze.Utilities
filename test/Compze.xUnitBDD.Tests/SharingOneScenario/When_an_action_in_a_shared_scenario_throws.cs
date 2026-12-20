using Compze.Must;
using static Compze.Must.MustActions;

namespace Compze.xUnitBDD.Tests.SharingOneScenario;

public class When_an_action_in_a_shared_scenario_throws : ISharesOneScenario
{
   [XF] public void calling_RunOnce_again_rethrows_the_original_exception_without_running_the_action_again()
   {
      var attempts = 0;
      var firstFailure = Invoking(RunStep).Must().Throw<InvalidOperationException>().Which;
      Invoking(RunStep).Must().Throw<InvalidOperationException>().Which.Must().ReferenceEqual(firstFailure);
      attempts.Must().Be(1);

      void RunStep() => ISharesOneScenario.RunOnce(FailingAction);
      void FailingAction() => throw new InvalidOperationException($"Failed on attempt {++attempts}.");
   }
}
