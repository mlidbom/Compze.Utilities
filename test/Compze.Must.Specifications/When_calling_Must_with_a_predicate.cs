using Compze.Utilities.Tests.Infrastructure.Compilation;

namespace Compze.Must.Specifications;

/// <summary>
/// <c>subject.Must(predicate)</c> is the check <c>subject.Must().Satisfy(predicate)</c> makes, in the form that starts a chain.<br/>
/// Its failure shows the code as written, not a <c>Satisfy</c> call the code doesn't have.
/// </summary>
public class When_calling_Must_with_a_predicate : UniversalTestBase
{
   static string MessageOf(Action failingAssertion) => Invoking(failingAssertion).Must().Throw<AssertionFailedException>().Which.Message;

   readonly int[] _numbers = [1, 2, 3];

   public class that_the_value_satisfies : When_calling_Must_with_a_predicate
   {
      [XF] public void it_does_not_throw() => _numbers.Must(it => it.Contains(2));
      [XF] public void it_returns_a_context_holding_the_value() => _numbers.Must(it => it.Contains(2)).Actual.Must().ReferenceEqual(_numbers);
      [XF] public void an_assertion_chained_after_it_that_passes_does_not_throw() => _numbers.Must(it => it.Contains(2)).HaveCount(3).Contain(1);

      [XF] public void an_assertion_chained_after_it_that_fails_throws_AssertionFailedException() =>
         Invoking(() => _numbers.Must(it => it.Contains(2)).HaveCount(2)).Must().Throw<AssertionFailedException>();
   }

   public class that_the_value_does_not_satisfy : When_calling_Must_with_a_predicate
   {
      [XF] public void the_failure_message_shows_the_code_as_written_and_the_value() => MessageOf(() => _numbers.Must(it => !it.Contains(2))).Must().Be(
         """

         --------------------------------------------------
         Failing assertion:
         --------------------------------------------------
         _numbers.Must(it => !it.Contains(2))
         --------------------------------------------------
         _numbers was a System.Int32[] with:
         --------------------------------------------------
         JSON:
         --------------------------------------------------
         {
           "$type": "System.Int32[], System.Private.CoreLib",
           "$values": [
             1,
             2,
             3
           ]
         }
         --------------------------------------------------
         """.ReplaceLineEndings());

      [XF] public void with_a_failureMessage_the_exception_message_shows_it_between_the_code_and_the_value() =>
         MessageOf(() => _numbers.Must(it => it.Length == 2, failureMessage: it => $"It held {it.Length} numbers")).Must().Be(
            """

            --------------------------------------------------
            Failing assertion:
            --------------------------------------------------
            _numbers.Must(it => it.Length == 2)
            --------------------------------------------------
            It held 3 numbers
            --------------------------------------------------
            _numbers was a System.Int32[] with:
            --------------------------------------------------
            JSON:
            --------------------------------------------------
            {
              "$type": "System.Int32[], System.Private.CoreLib",
              "$values": [
                1,
                2,
                3
              ]
            }
            --------------------------------------------------
            """.ReplaceLineEndings());
   }

   /// <summary>
   /// <see cref="MustExtensions"/> has a <c>Must</c> that takes a lambda returning serialization rules, and one that takes a lambda returning<br/>
   /// a bool. A consumer's compiler tells the two apart by what the lambda returns, with or without the parameter's name.
   /// </summary>
   public class compiled_by_a_consumer : When_calling_Must_with_a_predicate
   {
      static ConsumerCode Compiling(string statements) => CompzeMust.Consumer.Compiling("List<string> items, string item, double number", statements);

      [XF] public void with_a_lambda_that_returns_a_bool_compiles_without_warnings() => Compiling("items.Must(it => !it.Contains(item)).HaveCount(1);").WarningsAndErrors.Must().BeEmpty();

      [XF] public void with_a_lambda_that_returns_a_bool_and_a_failure_message_compiles_without_warnings() =>
         Compiling("items.Must(it => !it.Contains(item), failureMessage: it => $\"It held {it.Count} items\");").WarningsAndErrors.Must().BeEmpty();

      [XF] public void with_a_method_group_that_returns_a_bool_compiles_without_warnings() => Compiling("number.Must(double.IsNaN);").WarningsAndErrors.Must().BeEmpty();

      [XF] public void the_overload_that_takes_serialization_rules_by_the_parameter_s_name_still_compiles_without_warnings() =>
         Compiling("items.Must(serialization: it => it.WithoutTypeNames()).HaveCount(1);").WarningsAndErrors.Must().BeEmpty();

      [XF] public void the_overload_that_takes_serialization_rules_without_the_parameter_s_name_still_compiles_without_warnings() =>
         Compiling("items.Must(it => it.WithoutTypeNames()).HaveCount(1);").WarningsAndErrors.Must().BeEmpty();
   }
}
