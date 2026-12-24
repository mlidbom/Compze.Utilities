using Compze.Internals.Contracts.Exceptions;
using static Compze.Must.MustActions;

namespace Compze.SystemBX.Specifications.IntSequences;

public class By_
{
   [XF] public void a_step_of_zero_is_refused_since_its_sequence_would_never_end() =>
      Invoking(() => 0.By(0)).Must().Throw<ArgumentAssertionFailedException>();

   [XF] public void the_same_start_and_step_are_equal() => (0.By(2) == 0.By(2)).Must().BeTrue();

   [XF] public void another_step_is_not_equal() => (0.By(2) == 0.By(3)).Must().BeFalse();
}
