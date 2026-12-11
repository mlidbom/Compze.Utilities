using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Compze.SystemCE;

///<summary>Conveniences for <see cref="TimeOnly"/>: reading a time of day written in an exact format by the rules of the<br/>
/// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, such as <c>TimeOnly.ParseExactInvariant(text, "h:mm tt")</c>.</summary>
public static class TimeOnlyCE
{
   //review-naming: TimeOnlyCE, chosen without asking (2026-12-11), as the conveniences on a BCL type are <the type>CE: TimeOnly here.
   extension(TimeOnly)
   {
      ///<summary>The time of day <paramref name="text"/> holds, written in exactly <paramref name="format"/>, read by the rules of the<br/>
      /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same whatever culture the program runs in, such as<br/>
      /// <c>TimeOnly.ParseExactInvariant("2:30 PM", "h:mm tt")</c>, which is 14:30 where the current culture writes PM as em.<br/>
      /// What <c>TimeOnly.ParseExact(text, format, CultureInfo.InvariantCulture)</c> returns, throwing the <see cref="FormatException"/><br/>
      /// it throws for text that doesn't hold a time of day in exactly <paramref name="format"/>.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>ParseExact</c> reads by: an exact format<br/>
      /// still reads the AM and PM designators, and the <c>:</c> separator, by a culture. This says it in its sname,<br/>
      /// where <c>ParseExact(text, format, CultureInfo.InvariantCulture)</c> says it at each call.</remarks>
      public static TimeOnly ParseExactInvariant(string text, [StringSyntax(StringSyntaxAttribute.TimeOnlyFormat)] string format)
         => TimeOnly.ParseExact(text, format, CultureInfo.InvariantCulture);

      ///<summary>The time of day <paramref name="text"/> holds, written in exactly <paramref name="format"/> as <paramref name="styles"/> allow, read by<br/>
      /// the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same whatever culture the program runs in, such as<br/>
      /// <c>TimeOnly.ParseExactInvariant(" 2:30 PM ", "h:mm tt", DateTimeStyles.AllowWhiteSpaces)</c>, which is 14:30 where the current culture<br/>
      /// writes PM as em. What <c>TimeOnly.ParseExact(text, format, CultureInfo.InvariantCulture, styles)</c> returns, throwing the<br/>
      /// <see cref="FormatException"/> it throws for text that doesn't hold a time of day in exactly <paramref name="format"/>, and the<br/>
      /// <see cref="ArgumentException"/> it throws for <paramref name="styles"/> other than those that allow white space, the only ones a<br/>
      /// <see cref="TimeOnly"/> takes.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>ParseExact</c> reads by: an exact format<br/>
      /// still reads the AM and PM designators, and the <c>:</c> separator, by a culture. This says it in its sname,<br/>
      /// where <c>ParseExact(text, format, CultureInfo.InvariantCulture, styles)</c> says it at each call.</remarks>
      public static TimeOnly ParseExactInvariant(string text, [StringSyntax(StringSyntaxAttribute.TimeOnlyFormat)] string format, DateTimeStyles styles)
         => TimeOnly.ParseExact(text, format, CultureInfo.InvariantCulture, styles);

      ///<summary>Whether <paramref name="text"/> holds a time of day written in exactly <paramref name="format"/>, read by the rules of the<br/>
      /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, with the value in <paramref name="result"/> when it does, so the same<br/>
      /// whatever culture the program runs in, such as <c>TimeOnly.TryParseExactInvariant("2:30 PM", "h:mm tt", out var start)</c>,<br/>
      /// which reads 14:30 where the current culture writes PM as em.<br/>
      /// What <c>TimeOnly.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result)</c> returns: false,<br/>
      /// not an exception, for text that doesn't hold a time of day in exactly <paramref name="format"/>, null included.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>TryParseExact</c> reads by: an exact format<br/>
      /// still reads the AM and PM designators, and the <c>:</c> separator, by a culture. This says it in its sname,<br/>
      /// where <c>TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result)</c> says it at each call.</remarks>
      public static bool TryParseExactInvariant([NotNullWhen(true)] string? text,
                                                [NotNullWhen(true), StringSyntax(StringSyntaxAttribute.TimeOnlyFormat)] string? format,
                                                out TimeOnly result)
         => TimeOnly.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);

      ///<summary>Whether <paramref name="text"/> holds a time of day written in exactly <paramref name="format"/> as <paramref name="styles"/> allow,<br/>
      /// read by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, with the value in <paramref name="result"/> when it does,<br/>
      /// so the same whatever culture the program runs in, such as<br/>
      /// <c>TimeOnly.TryParseExactInvariant(" 2:30 PM ", "h:mm tt", DateTimeStyles.AllowWhiteSpaces, out var start)</c>,<br/>
      /// which reads 14:30 where the current culture writes PM as em.<br/>
      /// What <c>TimeOnly.TryParseExact(text, format, CultureInfo.InvariantCulture, styles, out result)</c> returns: false, not an exception,<br/>
      /// for text that doesn't hold a time of day in exactly <paramref name="format"/>, null included, and for <paramref name="styles"/> other<br/>
      /// than those that allow white space, the only ones a <see cref="TimeOnly"/> takes.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>TryParseExact</c> reads by: an exact format<br/>
      /// still reads the AM and PM designators, and the <c>:</c> separator, by a culture. This says it in its sname,<br/>
      /// where <c>TryParseExact(text, format, CultureInfo.InvariantCulture, styles, out result)</c> says it at each call.</remarks>
      public static bool TryParseExactInvariant([NotNullWhen(true)] string? text,
                                                [NotNullWhen(true), StringSyntax(StringSyntaxAttribute.TimeOnlyFormat)] string? format,
                                                DateTimeStyles styles,
                                                out TimeOnly result)
         => TimeOnly.TryParseExact(text, format, CultureInfo.InvariantCulture, styles, out result);
   }
}
