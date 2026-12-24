using Compze.Must;
using Compze.xUnitBDD;

namespace Compze.Internals.Contracts.Specifications.Performance;

public class An_Assert_with_an_interpolated_message_that_passes
{
   [XF] public void allocates_nothing_though_the_message_holds_values()
   {
      var userName = "Ada";
      var user = new object();
      Assert(0, userName, user);

      Enumerable.Range(0, 5)
                .Select(_ => BytesAllocatedByAThousandAsserts(userName, user))
                .Min()
                .Must().Be(0L);
   }

   static long BytesAllocatedByAThousandAsserts(string userName, object user)
   {
      var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
      for(var iteration = 0; iteration < 1_000; iteration++)
         Assert(iteration, userName, user);

      return GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
   }

   static void Assert(int iteration, string userName, object user) =>
      Contract.State.Assert(iteration >= 0, $"Iteration {iteration} for the user {userName}, {user}, was negative");
}
