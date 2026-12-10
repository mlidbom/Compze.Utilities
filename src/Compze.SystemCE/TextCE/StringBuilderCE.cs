using System.Globalization;
using System.Text;

namespace Compze.SystemCE.TextCE;

///<summary>Conveniences on <see cref="StringBuilder"/>: appending an interpolated string formatted by the rules of the<br/>
/// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, such as <c>report.AppendLineInvariant($"{name}: {milliseconds:F2} ms")</c>.</summary>
public static class StringBuilderCE
{
   extension(StringBuilder @this)
   {
      ///<summary>Appends the interpolated string <paramref name="text"/>, with each value in it formatted by the rules of the<br/>
      /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same whatever culture the program runs in:<br/>
      /// what <c>Append(CultureInfo.InvariantCulture, $"…")</c> appends. Returns the builder, for the next call.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>Append</c> of an interpolated string<br/>
      /// formats by. This says it in its sname, where <c>Append(CultureInfo.InvariantCulture, $"…")</c> says it at each call.</remarks>
      public StringBuilder AppendInvariant(ref StringCE.InvariantCultureInterpolatedStringHandler text)
      {
         text.AppendToAndClear(@this);
         return @this;
      }

      ///<summary>Appends the interpolated string <paramref name="text"/>, with each value in it formatted by the rules of the<br/>
      /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, then a line terminator, <see cref="Environment.NewLine"/>:<br/>
      /// what <c>AppendLine(CultureInfo.InvariantCulture, $"…")</c> appends. Returns the builder, for the next call.</summary>
      public StringBuilder AppendLineInvariant(ref StringCE.InvariantCultureInterpolatedStringHandler text)
      {
         text.AppendToAndClear(@this);
         return @this.AppendLine();
      }
   }
}
