using Compze.Must;

using Compze.xUnitBDD;

namespace Compze.Internals.Contracts.Specifications.AssertionMethods.Assert;

public class called_with_1_bool_argument : AssertionMethodsTest
{
   [XF] public void does_not_throw_if_it_is_true() =>
      Asserter.Assert(true).Must().Be(Asserter);

   [XF] public void throws_with_the_call_as_written_as_the_whole_message_if_it_is_false()
   {
      const bool myCondition = false;
      MustThrowWithTheMessage(() => Asserter.Assert(myCondition), "Test.Assert(myCondition)");
   }
}
