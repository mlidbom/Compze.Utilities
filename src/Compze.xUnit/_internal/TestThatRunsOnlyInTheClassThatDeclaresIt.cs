using Xunit.Sdk;
using Xunit.v3;

namespace Compze.xUnit._internal;

/// <summary>
/// The rule that a test runs only in the class that declares it, not in the classes derived from that class, as an [XF] and
/// a matrix theory do.<br/>
/// Their discoverers apply it when xUnit discovers such a test in a class that inherits it.
/// </summary>
/// <remarks>
/// Inherited from a class that xUnit runs, the test is no test of the derived class: the class that declares it runs it.<br/>
/// xUnit never runs an abstract class, though, so a test declared in one would run nowhere, and nothing would say so.<br/>
/// Instead it is one failing test of each class derived from the abstract class, whose message says why.
/// </remarks>
static class TestThatRunsOnlyInTheClassThatDeclaresIt
{
   /// <summary>
   /// The test cases of <paramref name="testMethod"/> when the class xUnit discovers it in inherits it, or
   /// <see langword="null"/> when that class declares it, and its discoverer discovers it as usual.<br/>
   /// None when the class that declares it isn't abstract, and one failing test when it is, whose message ends saying,
   /// to run it in each derived class, to <paramref name="howToRunItInEachDerivedClass"/>.
   /// </summary>
   public static IReadOnlyCollection<IXunitTestCase>? TestCasesWhenInherited(
      ITestFrameworkDiscoveryOptions discoveryOptions,
      IXunitTestMethod testMethod,
      IFactAttribute testAttribute,
      string howToRunItInEachDerivedClass)
   {
      var declaringClass = testMethod.Method.DeclaringType!;

      if(declaringClass == testMethod.TestClass.Class) return null;
      if(!declaringClass.IsAbstract) return [];
      return [FailingTestCase.InPlaceOf(testMethod, testAttribute, discoveryOptions, saying: WhyItWouldRunNowhere())];

      string WhyItWouldRunNowhere() =>
         $"{AsWritten(testAttribute)} runs a test only in the class that declares it, and {declaringClass}, which declares {testMethod.Method.Name}, is abstract. " +
         $"xUnit never runs an abstract class, so the test would run nowhere. To run it in each class derived from {declaringClass}, {howToRunItInEachDerivedClass}.";
   }

   /// <summary>
   /// <paramref name="testAttribute"/> as a test's author writes it, such as <c>[XF]</c> for an <c>XFAttribute</c>.
   /// </summary>
   static string AsWritten(IFactAttribute testAttribute)
   {
      const string attributeSuffix = "Attribute";
      var typeName = testAttribute.GetType().Name;
      var nameAsWritten = typeName.EndsWith(attributeSuffix, StringComparison.Ordinal) ? typeName[..^attributeSuffix.Length] : typeName;
      return $"[{nameAsWritten}]";
   }
}
