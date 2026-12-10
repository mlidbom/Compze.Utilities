using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace Compze.SystemCE;

public static partial class StringCE
{
   ///<summary>What the compiler turns an interpolated string <c>$"…"</c> into where a method takes one formatted by the rules of the<br/>
   /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, as <see cref="Invariant"/> and<br/>
   /// <see cref="TextCE.StringBuilderCE.extension(StringBuilder).AppendInvariant"/> do. Code never names it: it writes the <c>$"…"</c>.</summary>
   ///<remarks>The compiler calls <see cref="AppendLiteral"/> for each piece of literal text and an <c>AppendFormatted</c> for each value,<br/>
   /// in order, which format into a buffer rented from the array pool, with no boxing of values and no<br/>
   /// <see cref="FormattableString"/>: a <see cref="DefaultInterpolatedStringHandler"/> given the invariant culture.</remarks>
   [InterpolatedStringHandler]
   public ref struct InvariantCultureInterpolatedStringHandler
   {
      DefaultInterpolatedStringHandler _text;

      ///<summary>Called by the compiler, with the length of the literal text and the count of values in the interpolated string.</summary>
      public InvariantCultureInterpolatedStringHandler(int literalLength, int formattedCount)
      {
         //review-naming: InvariantCultureInterpolatedStringHandler, chosen without asking (2026-12-10): one handler for Invariant,
         //   AppendInvariant and AppendLineInvariant, named as the BCL's DefaultInterpolatedStringHandler is.
         _text = new DefaultInterpolatedStringHandler(literalLength, formattedCount, CultureInfo.InvariantCulture);
      }

      ///<summary>Called by the compiler for each piece of literal text in the interpolated string.</summary>
      public void AppendLiteral(string value) => _text.AppendLiteral(value);

      ///<summary>Called by the compiler for each value in the interpolated string, such as <c>{seconds,8:0.0}</c>, with the<br/>
      /// <paramref name="alignment"/> and <paramref name="format"/> it has: formats <paramref name="value"/> by the invariant culture's rules.</summary>
      public void AppendFormatted<T>(T value, int alignment = 0, string? format = null) => _text.AppendFormatted(value, alignment, format);

      ///<summary>Called by the compiler for each string in the interpolated string, which no culture changes. A null, such as <c>{null}</c>,<br/>
      /// writes nothing.</summary>
      public void AppendFormatted(string? value, int alignment = 0, string? format = null) => _text.AppendFormatted(value, alignment, format);

      ///<summary>Called by the compiler for each span of chars in the interpolated string, which no culture changes.</summary>
      public void AppendFormatted(ReadOnlySpan<char> value, int alignment = 0, string? format = null) => _text.AppendFormatted(value, alignment, format);

      ///<summary>Called by the compiler for a value whose type it can't infer, such as <c>{(found ? count : "none")}</c>: formats<br/>
      /// <paramref name="value"/> by the invariant culture's rules.</summary>
      public void AppendFormatted(object? value, int alignment = 0, string? format = null) => _text.AppendFormatted(value, alignment, format);

      internal string ToStringAndClear() => _text.ToStringAndClear();

      internal void AppendToAndClear(StringBuilder builder)
      {
         builder.Append(_text.Text);
         _text.Clear();
      }
   }
}
