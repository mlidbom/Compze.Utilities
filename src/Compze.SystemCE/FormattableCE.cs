using System.Globalization;

namespace Compze.SystemCE;

///<summary>Conveniences on every <see cref="IFormattable"/> type, such as the numbers, <see cref="DateTime"/> and <see cref="TimeSpan"/>:<br/>
/// writing a value by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, such as <c>count.ToStringInvariant()</c>.</summary>
public static class FormattableCE
{
   extension<T>(T @this) where T : IFormattable
   {
      ///<summary>The value written by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, in the<br/>
      /// <paramref name="format"/> given, or the type's general format when none is: so the same whatever culture the program runs in,<br/>
      /// such as <c>1.5.ToStringInvariant()</c>, which is <c>"1.5"</c> where the current culture writes <c>"1,5"</c>, and<br/>
      /// <c>255.ToStringInvariant("X4")</c>, which is <c>"00FF"</c>. What <c>ToString(format, CultureInfo.InvariantCulture)</c> returns.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>ToString</c> formats by. This says it in<br/>
      /// its sname, where <c>ToString(CultureInfo.InvariantCulture)</c> says it at each call. It is generic, so a value of a struct, such as an<br/>
      /// <see cref="int"/>, isn't boxed.</remarks>
      public string ToStringInvariant(string? format = null)
      {
         //review-naming: FormattableCE, chosen without asking (2026-12-10), as the conveniences on a BCL type are <the type>CE: IFormattable here.
         return @this.ToString(format, CultureInfo.InvariantCulture);
      }
   }
}
