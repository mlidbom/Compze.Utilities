using Xunit.Internal;
using Xunit.Sdk;
using Xunit.v3;
using Compze.xUnit._internal;

namespace Compze.xUnitBDD._private;

#pragma warning disable CA1812 // Avoid uninstantiated internal classes : This class is instantiated by xUnit via reflection.
class ExclusiveFactDiscoverer : IXunitTestCaseDiscoverer
{
   public ValueTask<IReadOnlyCollection<IXunitTestCase>> Discover(
      ITestFrameworkDiscoveryOptions discoveryOptions,
      IXunitTestMethod testMethod,
      IFactAttribute factAttribute)
   {
      if(TestThatRunsOnlyInTheClassThatDeclaresIt.TestCasesWhenInherited(discoveryOptions, testMethod, factAttribute, howToRunItInEachDerivedClass: "make it a [Fact]") is {} testCasesWhenInherited)
         return new(testCasesWhenInherited);

      #pragma warning disable CA2000// We are passing this disposable into a constructor of an object we don't own
      return new([new ExclusiveFactTestCase(
                     details: new TestCaseDetails(TestIntrospectionHelper.GetTestCaseDetails(discoveryOptions, testMethod, factAttribute)),
                     traits: testMethod.Traits.ToReadWrite(StringComparer.OrdinalIgnoreCase))]);
      #pragma warning restore CA2000
   }
}
#pragma warning restore CA1812 // Avoid uninstantiated internal classes : This class is instantiated by xUnit via reflection.
