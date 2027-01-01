using Xunit.Internal;
using Xunit.Sdk;
using Xunit.v3;
using Compze.xUnit._internal;

namespace Compze.xUnitBDD._private.ExclusiveFacts;

#pragma warning disable CA1812 // Avoid uninstantiated internal classes : This class is instantiated by xUnit via reflection.
class ExclusiveFactDiscoverer : IXunitTestCaseDiscoverer
{
   public ValueTask<IReadOnlyCollection<IXunitTestCase>> Discover(
      ITestFrameworkDiscoveryOptions discoveryOptions,
      IXunitTestMethod testMethod,
      IFactAttribute factAttribute)
   {
      if(TestThatRunsOnlyInTheClassThatDeclaresIt.TestCasesWhenInherited(discoveryOptions, testMethod, factAttribute, GetAdviceForDerivedClasses(factAttribute)) is {} testCasesWhenInherited)
         return new(testCasesWhenInherited);

      #pragma warning disable CA2000// We are passing this disposable into a constructor of an object we don't own
      return new([new ExclusiveFactTestCase(
                     details: new TestCaseDetails(TestIntrospectionHelper.GetTestCaseDetails(discoveryOptions, testMethod, factAttribute)),
                     traits: testMethod.Traits.ToReadWrite(StringComparer.OrdinalIgnoreCase))]);
      #pragma warning restore CA2000
   }

   static string GetAdviceForDerivedClasses(IFactAttribute factAttribute) =>
      CanBeReplacedByFact(factAttribute)
         ? "make it a [Fact]"
         : "declare it in each of them instead";

   /// <summary>
   /// A [Fact] runs a test just as <see cref="ExclusiveFactAttribute"/> and <see cref="XFAttribute"/> do, but not as an attribute<br/>
   /// derived from <see cref="ExclusiveFactAttribute"/> may, such as one that runs it on a UI thread.
   /// </summary>
   static bool CanBeReplacedByFact(IFactAttribute factAttribute) =>
      factAttribute is XFAttribute || factAttribute.GetType() == typeof(ExclusiveFactAttribute);
}
#pragma warning restore CA1812 // Avoid uninstantiated internal classes : This class is instantiated by xUnit via reflection.
