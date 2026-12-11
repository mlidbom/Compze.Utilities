using Compze.xUnitMatrix.Tests._2Components;
using Xunit.v3;

namespace Compze.xUnitMatrix.Tests;

// A matrix theory runs only in the class that declares it. xUnit never runs an abstract class, so one declared there would run
// nowhere: it is one failing test of each class derived from the abstract class instead, whose message says why. It used to run
// nowhere, and nothing said so.
public class WhenAClassInheritsAMatrixTheory
{
   public abstract class AnAbstractClass
   {
      [TwoComponentMatrix] public void DeclaredInAnAbstractClass() => throw new InvalidOperationException("A matrix theory declared in an abstract class must never run.");
   }

#pragma warning disable CA1812 // Never instantiated: internal so that xUnit's own discovery skips them, and only these specifications discover them.
   internal sealed class OneClassDerivedFromTheAbstractClass : AnAbstractClass;

   internal sealed class AnotherClassDerivedFromTheAbstractClass : AnAbstractClass;
#pragma warning restore CA1812

   [Fact] public async Task From_a_class_that_is_not_abstract_it_is_no_test_of_the_derived_class() =>
      (await MatrixDiscovery.DiscoverTestCases(typeof(WhenSomethingHappens.AndSomethingElseHappens), nameof(WhenSomethingHappens.ThisIsTheCase)))
        .Must().BeEmpty();

   [Theory]
   [InlineData(typeof(OneClassDerivedFromTheAbstractClass))]
   [InlineData(typeof(AnotherClassDerivedFromTheAbstractClass))]
   public async Task From_an_abstract_class_it_is_one_test_of_each_derived_class_that_fails_saying_why(Type derivedClass)
   {
      var testCases = await MatrixDiscovery.DiscoverTestCases(derivedClass, nameof(AnAbstractClass.DeclaredInAnAbstractClass));

      testCases.Must().HaveCount(1).Actual.Single().Must().BeExactType<ExecutionErrorTestCase>().Actual.ErrorMessage
               .Must().Be($"[TwoComponentMatrix] runs a test only in the class that declares it, and {typeof(AnAbstractClass)}, which declares {nameof(AnAbstractClass.DeclaredInAnAbstractClass)}, is abstract. " +
                          $"xUnit never runs an abstract class, so the test would run nowhere. To run it in each class derived from {typeof(AnAbstractClass)}, declare it in each of them instead.");
   }
}
