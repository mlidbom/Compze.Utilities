using Compze.Must;
using Xunit.v3;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync;

public class When_xUnit_discovers_a_fact_that_an_overriding_attribute_runs
{
   public abstract class AnAbstractClass
   {
      [XFOnDedicatedThread] public void a_fact_declared_on_an_abstract_class() => throw new InvalidOperationException("It must never run.");
   }

#pragma warning disable CA1812, xUnit1000 // Internal, so that xUnit's own discovery skips them: only these specifications discover them.
   internal sealed class DerivedFromAnAbstractClass : AnAbstractClass;

   internal class AClass
   {
      [XFOnDedicatedThread] public void a_fact() {}
   }

   internal sealed class ADerivedClass : AClass;
#pragma warning restore CA1812, xUnit1000

   [XF] public async Task declared_in_the_class_it_is_one_test_of_the_class() =>
      (await XunitDiscovery.TestCases(typeof(AClass), nameof(AClass.a_fact)))
        .Must().HaveCount(1)
        .Satisfy(it => it.Single() is not ExecutionErrorTestCase);

   [XF] public async Task inherited_from_a_class_that_is_not_abstract_it_is_no_test_of_the_derived_class() =>
      (await XunitDiscovery.TestCases(typeof(ADerivedClass), nameof(AClass.a_fact)))
        .Must().BeEmpty();

   /// <summary>
   /// A [Fact] would not run as the attribute has it run, so the advice that an <see cref="XFAttribute">[XF]</see> gives would<br/>
   /// be wrong.
   /// </summary>
   [XF] public async Task inherited_from_an_abstract_class_it_is_a_test_that_fails_saying_to_declare_it_in_each_derived_class()
   {
      var testCases = await XunitDiscovery.TestCases(typeof(DerivedFromAnAbstractClass), nameof(AnAbstractClass.a_fact_declared_on_an_abstract_class));

      testCases.Must().HaveCount(1).Actual.Single().Must().BeExactType<ExecutionErrorTestCase>().Actual.ErrorMessage
               .Must().Contain("[XFOnDedicatedThread]")
               .Contain("declare it in each of them instead");
   }
}
