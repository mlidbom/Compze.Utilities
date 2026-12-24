using Compze.Must;

namespace Compze.xUnitBDD.Tests.SharingOneScenario;

public class When_a_part_of_a_shared_scenario_is_still_being_built_as_the_class_finishes : ISharesOneScenario
{
   readonly Task<XunitRunOfAClass> _run = ISharesOneScenario.BuildOnce(() => XunitRunOfAClass.Of(typeof(AClassThatFinishesWhileAPartIsBeingBuilt)));

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips it: only XunitRunOfAClass has xUnit run it, for these specifications.
   internal sealed class AClassThatFinishesWhileAPartIsBeingBuilt : ISharesOneScenario
#pragma warning restore CA1812, xUnit1000
   {
      readonly PartOfAScenario _first = ISharesOneScenario.BuildOnce(() => new PartOfAScenario("first"));

      [XF] public async Task a_fact_that_starts_to_build_a_part_and_does_not_wait_for_it()
      {
         var buildHasStarted = new TaskCompletionSource();
         _ = Task.Run(() => ISharesOneScenario.BuildOnce(() =>
         {
            buildHasStarted.SetResult();
            Thread.Sleep(TimeSpan.FromMilliseconds(300));
            return new PartOfAScenario("second", builtOn: _first);
         }));
         await buildHasStarted.Task;
         XunitRunOfAClass.Record("the fact is done");
      }
   }

   [XF] public async Task it_is_built_after_the_fact_is_done_and_disposed_before_the_part_built_before_it() =>
      (await _run).Recorded.Must().SequenceEqual(["first built", "the fact is done", "second built", "second disposed", "first disposed"]);

   [XF] public async Task the_class_cleans_up_without_failing() =>
      (await _run).FailuresToCleanUpTheClass.Must().BeEmpty();
}
