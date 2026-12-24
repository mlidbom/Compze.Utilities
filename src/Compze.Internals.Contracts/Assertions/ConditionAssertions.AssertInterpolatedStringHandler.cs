using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace Compze.Internals.Contracts;

public static partial class ConditionAssertions
{
   ///<summary>What the compiler turns the interpolated string <c>$"…"</c> into where an <c>Assert</c> takes one as its failure message,<br/>
   /// as <see cref="ConditionAssertions.extension(ContractAsserter).Assert(bool, ref AssertInterpolatedStringHandler)"/> does: it formats the message only<br/>
   /// when the assertion fails. Code never names it: it writes the <c>$"…"</c>.</summary>
   ///<remarks>A message written as a lambda, <c>() => $"…{value}"</c>, costs a closure and a delegate on every call that captures<br/>
   /// anything, also when the assertion holds. Here the compiler passes the condition to the constructor first, which tells it to skip<br/>
   /// formatting the message when the condition holds: a passing assertion allocates nothing.</remarks>
   ///<remarks>The compiler calls <see cref="AppendLiteral"/> for each piece of literal text and an <c>AppendFormatted</c> for each value,<br/>
   /// in order, only when the condition is false. Values are formatted as an interpolated string formats them by default: by the rules<br/>
   /// of the current culture, with their alignment and format.</remarks>
   [InterpolatedStringHandler]
   public readonly ref struct AssertInterpolatedStringHandler
   {
      readonly StringBuilder? _message;

      ///<summary>Called by the compiler, with the length of the literal text and the count of values in the interpolated string, and the<br/>
      /// <paramref name="condition"/> asserted: sets <paramref name="shouldAppend"/> to format the message only if the condition is false.</summary>
      public AssertInterpolatedStringHandler(int literalLength, int formattedCount, bool condition, out bool shouldAppend)
      {
         //review-naming: AssertInterpolatedStringHandler, chosen without asking (2026-12-11): named as the BCL's
         //   Debug.AssertInterpolatedStringHandler, which does the same for Debug.Assert.
         shouldAppend = !condition;
         _message = condition ? null : new StringBuilder(literalLength + formattedCount * EstimatedLengthOfAFormattedValue);
      }

      ///<summary>How many characters the message's buffer starts with room for, for each value: the BCL's <c>DefaultInterpolatedStringHandler</c><br/>
      /// guesses the same.</summary>
      const int EstimatedLengthOfAFormattedValue = 11;

      ///<summary>Called by the compiler for each piece of literal text in the interpolated string.</summary>
      public void AppendLiteral(string value) => _message!.Append(value);

      ///<summary>Called by the compiler for each value in the interpolated string, such as <c>{seconds,8:0.0}</c>, with the<br/>
      /// <paramref name="alignment"/> and <paramref name="format"/> it has: formats <paramref name="value"/> by the current culture's rules.<br/>
      /// A null writes nothing.</summary>
      public void AppendFormatted<T>(T value, int alignment = 0, string? format = null) =>
         AppendAligned(value is IFormattable formattable ? formattable.ToString(format, CultureInfo.CurrentCulture) : value?.ToString(), alignment);

      ///<summary>Called by the compiler for a value whose type it can't infer, such as <c>{(found ? count : "none")}</c> or <c>{null}</c>:<br/>
      /// formats <paramref name="value"/> by the current culture's rules.</summary>
      public void AppendFormatted(object? value, int alignment = 0, string? format = null) => AppendFormatted<object?>(value, alignment, format);

      internal string FormattedMessage() => _message!.ToString();

      void AppendAligned(string? formatted, int alignment)
      {
         var padding = Math.Abs(alignment) - (formatted?.Length ?? 0);
         if(padding > 0 && alignment > 0) _message!.Append(' ', padding);
         _message!.Append(formatted);
         if(padding > 0 && alignment < 0) _message.Append(' ', padding);
      }
   }
}
