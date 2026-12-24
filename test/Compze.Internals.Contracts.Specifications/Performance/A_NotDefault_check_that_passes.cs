using Compze.Must;
using Compze.xUnitBDD;

namespace Compze.Internals.Contracts.Specifications.Performance;

public class A_NotDefault_check_that_passes
{
   [XF] public void allocates_nothing()
   {
      const int one = 1;
      Contract.Argument.NotDefault(one);

      var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
      for(var iteration = 0; iteration < 10_000; iteration++)
         Contract.Argument.NotDefault(one);

      (GC.GetAllocatedBytesForCurrentThread() - allocatedBefore).Must().Be(0L);
   }
}
