using Compze.Must._private.Serialization;

namespace Compze.Must._private;

static class AssertionContextWriter
{
   public static readonly string NoDiffBecauseMustCouldNotSerializeBothValues =
      $"""
       Diff:
       {AssertionContext.Separator}
       None: Must could not serialize both values.
       {AssertionContext.Separator}
       """;

   extension<T>(IAssertionContext<T> @this)
   {
      public string ExpressionValue() => @this.ExpressionValue(@this.Expression, @this.Actual);
   }

   /// <summary>The heading of a failure message: the failing assertion's code as the consumer wrote it, such as <c>order.Must().Be(expected)</c>.</summary>
   public static string FailingAssertionHeadingShowing(string assertionAsWritten) =>
      $"""
       {AssertionContext.Separator}
       Failing assertion:
       {AssertionContext.Separator}
       {assertionAsWritten}
       {AssertionContext.Separator}
       """;

   extension(IAssertionContext @this)
   {
      /// <summary>The code of the assertion <paramref name="method"/> chained on <see cref="MustExtensions.Must{T}(T, string)"/>, such as <c>order.Must().Be(expected)</c>.</summary>
      public string AssertionCode(string method, string? arguments = null) => $"{@this.Expression}.Must().{method}({arguments})";

      /// <summary>The code of the check <see cref="MustExtensions.Must{T}(T, Func{T, bool}, Func{T, string}, string, string)"/> makes, such as <c>items.Must(it => it.Any())</c>.</summary>
      public string AssertionCodeOfMustChecking(string predicate) => $"{@this.Expression}.Must({predicate})";

      public string FailingAssertionHeading(string method, string? predicate = null) => FailingAssertionHeadingShowing(@this.AssertionCode(method, predicate));

      public string FailingAssertionHeading(string callerName, ExpressionValue[]? usedArguments)
      {
         if(string.IsNullOrEmpty(callerName))
            return AssertionContext.RemoveLine;

         var argumentsExpressions = usedArguments != null && usedArguments.Any()
                                       ? usedArguments.Select(it => it.Expression).Join(", ")
                                       : "";

         return FailingAssertionHeadingShowing(@this.AssertionCode(callerName, argumentsExpressions));
      }

      /// <summary>Each of <paramref name="expressionValues"/> as <see cref="ExpressionValue(IAssertionContext, string, object?)"/> shows it, or <see cref="AssertionContext.RemoveLine"/> when there are none.</summary>
      public string ExpressionValues(ExpressionValue[]? expressionValues) =>
         expressionValues == null || !expressionValues.Any()
            ? AssertionContext.RemoveLine
            : expressionValues.Select(it => @this.ExpressionValue(it.Expression, it.Value)).JoinLines();

      /// <summary>The failure message of the assertion <paramref name="callerName"/>, which needs a value to check, made on a <see langword="null"/> one.</summary>
      public string NullValueFailure(string callerName, ExpressionValue[]? expressionValues) =>
         $"""
          {@this.FailingAssertionHeading(callerName, expressionValues)}
          {@this.Expression} was null, so {callerName} had no value to check.
          {AssertionContext.Separator}
          {@this.ExpressionValues(expressionValues)}
          """.RemoveLinesWhere(it => it == AssertionContext.RemoveLine);

      /// <summary><paramref name="value"/>, read once for this, as <see cref="ExpressionValue(IAssertionContext, string, ValueReading)"/> shows it.</summary>
      public string ExpressionValue(string expression, object? value) => @this.ExpressionValue(expression, @this.ReadForAFailureMessage(value));

      /// <summary>What <paramref name="expression"/> was, as <paramref name="reading"/> read it: its type, with its JSON, and its <c>ToString()</c> where that tells more.</summary>
      public string ExpressionValue(string expression, ValueReading reading)
      {
         expression = @this.NormalizeExpressionIndentation(expression);
         if(reading.Value is not {} value)
         {
            return $"""
                    {expression} was null:
                    {AssertionContext.Separator}
                    """;
         } else
         {
            var serialized = reading.Serialized;
            //review: A ToString() that throws still replaces the assertion's message, as a failing serialization did. Guarding it takes a
            //   catch of every exception, which the ban on defensive coding allows only on evidence that it happens; there is none yet.
            //   Say if it should be guarded anyway, as serialization is. (Claude, 2026-11-12)
            var toString = reading.ToStringResult;
            if(serialized.Failure is {} failure)
            {
               return $"""
                       {expression} was a {value.GetType().GetFullNameCompilable()} that Must could not serialize:
                       {AssertionContext.Separator}
                       {failure.Describe()}
                       {AssertionContext.Separator}
                       ToString():
                       {AssertionContext.Separator}
                       {toString.ShownInAMessage(expression, "ToString.txt")}
                       {AssertionContext.Separator}
                       """;
            }

            var json = serialized.Json;
            if(toString == json) //A simple type for which Newtonsoft just outputs ToString()
            {
               if(expression.ReplaceOrdinal("\"", "") == toString) //an inline constant
               {
                  return $"""
                          {expression} was a {value.GetType().GetFullNameCompilable()}
                          {AssertionContext.Separator}
                          """;
               } else
               {
                  return $"""
                          {expression} was a {value.GetType().GetFullNameCompilable()} with the value: {toString}
                          {AssertionContext.Separator}
                          """;
               }
            } else if(value is string aString)
            {
               return $"""
                       {expression} was a string with the value:
                       {AssertionContext.Separator}
                       {aString.ShownInAMessage(expression, "txt")}
                       {AssertionContext.Separator}
                       """;
            } else // A complex type
            {
               if(!value.GetType().HasMeaningfulToStringOverride())
               {
                  return $"""
                          {expression} was a {value.GetType().GetFullNameCompilable()} with:
                          {AssertionContext.Separator}
                          JSON:
                          {AssertionContext.Separator}
                          {json.ShownInAMessage(expression, "json")}
                          {AssertionContext.Separator}
                          """;
               } else
               {
                  return $"""
                          {expression} was a {value.GetType().GetFullNameCompilable()} with:
                          {AssertionContext.Separator}
                          ToString():
                          {AssertionContext.Separator}
                          {toString.ShownInAMessage(expression, "ToString.txt")}
                          {AssertionContext.Separator}
                          JSON:
                          {AssertionContext.Separator}
                          {json.ShownInAMessage(expression, "json")}
                          {AssertionContext.Separator}
                          """;
               }
            }
         }
      }

      /// <summary>A diff of the JSON of <paramref name="expected"/> and <paramref name="actual"/>, or, when Must could not serialize both, a section that says so.</summary>
      public string Diff(ValueReading expected, ValueReading actual, string? oldFileName = null, string? newFileName = null) =>
         expected.Serialized.Succeeded && actual.Serialized.Succeeded
            ? @this.Diff(expected.Serialized.Json, actual.Serialized.Json, oldFileName, newFileName)
            : NoDiffBecauseMustCouldNotSerializeBothValues;

      public string Diff(string expected, string actual, string? oldFileName = null, string? newFileName = null) =>
         $"""
          Diff:
          {AssertionContext.Separator}
          {DiffGenerator.CreateDiff(expected: expected, actual: actual, oldFileName: oldFileName, newFileName: newFileName).ShownInAMessage($"{@this.Expression}-diff", "diff")}
          {AssertionContext.Separator}
          """;

      /// <summary>What <paramref name="serialized"/>'s failure was, or <see cref="AssertionContext.RemoveLine"/> when it has none.</summary>
      public string WhyItCouldNotBeSerialized(string expression, SerializedValue serialized) =>
         serialized.Failure is {} failure
            ? $"""
               {@this.NormalizeExpressionIndentation(expression)} could not be serialized:
               {AssertionContext.Separator}
               {failure.Describe()}
               {AssertionContext.Separator}
               """
            : AssertionContext.RemoveLine;

      /// <summary>
      /// <paramref name="value"/> read as failure messages show values: every member, by this assertion chain's serialization rules.<br/>
      /// A message that shows a value in several parts, such as a diff and its JSON, shows each part from this one reading.
      /// </summary>
      public ValueReading ReadForAFailureMessage(object? value) =>
         ValueReading.ForAFailureMessage(value, @this.SerializationRules);

      public string NormalizeExpressionIndentation(string expression)
      {
         var lines = expression.ReplaceLineEndings().Split(Environment.NewLine);
         if(lines.Length == 1) return expression;

         var minimumIndent = lines.Skip(1)
                                  .Where(it => !string.IsNullOrWhiteSpace(it))
                                  .Min(it => it.TakeWhile(char.IsWhiteSpace).Count());

         return string.Join(Environment.NewLine,
                            lines.Select((line, i) =>
                                            i == 0 ? line : line.Length > minimumIndent ? line[minimumIndent..] : line));
      }
   }
}
