using Compze.Must;
using Compze.Utilities.Tests.Infrastructure.Compilation;
using Compze.xUnitBDD;

#pragma warning disable CA1052

namespace Compze.Internals.Contracts.Specifications.AssertionMethods.Assert;

/// <summary>
/// Which messages a consumer's compiler accepts in an <c>Assert</c>: a message compiles only where it is the exception's message, and<br/>
/// costs nothing when the assertion holds. One that could take the place of a condition's text, which the compiler fills in, doesn't compile.
/// </summary>
/// <remarks>
/// Each error stands beside a call that differs only in its message and compiles, so that it is the message the compiler refuses.<br/>
/// <c>CS9205</c> says that an interpolated string was expected, <c>CS1620</c> that the argument must be passed with <c>ref</c>, which only the<br/>
/// compiler does, for an interpolated string, and <c>CS1503</c> that the argument is of the wrong type.
/// </remarks>
public class When_a_consumer_compiles_an_Assert
{
   static ConsumerCode Compiling(string statement) =>
      CompzeInternalsContracts.Consumer.Compiling("bool condition, int id, string text", statement);

   public class with_one_condition : When_a_consumer_compiles_an_Assert
   {
      [XF] public void and_no_message_it_compiles_without_warnings() => Compiling("State.Assert(condition);").WarningsAndErrors.Must().BeEmpty();
      [XF] public void and_a_lambda_it_compiles_without_warnings() => Compiling("""State.Assert(condition, () => "No such user");""").WarningsAndErrors.Must().BeEmpty();
      [XF] public void and_an_interpolated_string_it_compiles_without_warnings() => Compiling("""State.Assert(condition, $"No user {id}");""").WarningsAndErrors.Must().BeEmpty();
      [XF] public void and_an_interpolated_string_with_no_values_it_compiles_without_warnings() => Compiling("""State.Assert(condition, $"No such user");""").WarningsAndErrors.Must().BeEmpty();
      [XF] public void and_interpolated_strings_joined_with_plus_it_compiles_without_warnings() => Compiling("""State.Assert(condition, $"No user {id}. " + $"Create user {id} first.");""").WarningsAndErrors.Must().BeEmpty();

      [XF] public void and_a_plain_string_it_does_not_compile() => Compiling("""State.Assert(condition, "No such user");""").WarningAndErrorIds.Must().SequenceEqual(["CS9205"]);
      [XF] public void and_a_string_variable_it_does_not_compile() => Compiling("State.Assert(condition, text);").WarningAndErrorIds.Must().SequenceEqual(["CS1620"]);
      [XF] public void and_an_interpolated_string_joined_with_a_plain_one_it_does_not_compile() => Compiling("""State.Assert(condition, $"No user {id}. " + "Create it first.");""").WarningAndErrorIds.Must().SequenceEqual(["CS1620"]);
   }

   public class with_two_to_nine_conditions : When_a_consumer_compiles_an_Assert
   {
      [XF] public void and_no_message_it_compiles_without_warnings() => DistinctIdsPerNumberOfConditions(message: null).Must().SequenceEqual(EachNumberOfConditionsGives("nothing"));

      [XF] public void and_a_plain_string_it_does_not_compile() => DistinctIdsPerNumberOfConditions(message: "\"No such user\"").Must().SequenceEqual(EachNumberOfConditionsGives("CS1503"));
      [XF] public void and_a_string_variable_it_does_not_compile() => DistinctIdsPerNumberOfConditions(message: "text").Must().SequenceEqual(EachNumberOfConditionsGives("CS1503"));
      [XF] public void and_an_interpolated_string_it_does_not_compile() => DistinctIdsPerNumberOfConditions(message: "$\"No user {id}\"").Must().SequenceEqual(EachNumberOfConditionsGives("CS1503"));

      static IReadOnlyList<string> EachNumberOfConditionsGives(string ids) => [.. Enumerable.Range(2, 8).Select(it => $"{it} conditions: {ids}")];

      static IReadOnlyList<string> DistinctIdsPerNumberOfConditions(string? message) =>
         [.. Enumerable.Range(2, 8).Select(it => $"{it} conditions: {DistinctIdsOf(Compiling($"State.Assert({string.Join(", ", ArgumentsOf(it, message))});"))}")];

      static IEnumerable<string> ArgumentsOf(int numberOfConditions, string? message) =>
         message is null ? Enumerable.Repeat("condition", numberOfConditions) : Enumerable.Repeat("condition", numberOfConditions).Append(message);

      static string DistinctIdsOf(ConsumerCode code) => code.WarningAndErrorIds.Count == 0 ? "nothing" : string.Join(", ", code.WarningAndErrorIds.Distinct());
   }
}
