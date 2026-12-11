using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Compze.SystemCE;

///<summary>Conveniences for <see cref="DateOnly"/>: reading a date written in an exact format by the rules of the<br/>
/// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, such as <c>DateOnly.ParseExactInvariant(text, "dd MMM yyyy")</c>.</summary>
public static class DateOnlyCE
{
   //review-naming: DateOnlyCE, chosen without asking (2026-12-11), as the conveniences on a BCL type are <the type>CE: DateOnly here.
   extension(DateOnly)
   {
      ///<summary>The date <paramref name="text"/> holds, written in exactly <paramref name="format"/>, read by the rules of the<br/>
      /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same whatever culture the program runs in, such as<br/>
      /// <c>DateOnly.ParseExactInvariant("10 Dec 2026", "dd MMM yyyy")</c>, which is the 10th of December 2026 where the current culture<br/>
      /// abbreviates December as Dez. What <c>DateOnly.ParseExact(text, format, CultureInfo.InvariantCulture)</c> returns, throwing the<br/>
      /// <see cref="FormatException"/> it throws for text that doesn't hold a date in exactly <paramref name="format"/>.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>ParseExact</c> reads by: an exact format<br/>
      /// still reads the names of months and days, and the <c>/</c> separator, by a culture. This says it in its sname,<br/>
      /// where <c>ParseExact(text, format, CultureInfo.InvariantCulture)</c> says it at each call.</remarks>
      public static DateOnly ParseExactInvariant(string text, [StringSyntax(StringSyntaxAttribute.DateOnlyFormat)] string format)
         => DateOnly.ParseExact(text, format, CultureInfo.InvariantCulture);

      ///<summary>The date <paramref name="text"/> holds, written in exactly <paramref name="format"/> as <paramref name="styles"/> allow, read by the<br/>
      /// rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same whatever culture the program runs in, such as<br/>
      /// <c>DateOnly.ParseExactInvariant(" 10 Dec 2026 ", "dd MMM yyyy", DateTimeStyles.AllowWhiteSpaces)</c>, which is the 10th of December 2026<br/>
      /// where the current culture abbreviates December as Dez.<br/>
      /// What <c>DateOnly.ParseExact(text, format, CultureInfo.InvariantCulture, styles)</c> returns, throwing the <see cref="FormatException"/><br/>
      /// it throws for text that doesn't hold a date in exactly <paramref name="format"/>, and the <see cref="ArgumentException"/> it throws<br/>
      /// for <paramref name="styles"/> other than those that allow white space, the only ones a <see cref="DateOnly"/> takes.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>ParseExact</c> reads by: an exact format<br/>
      /// still reads the names of months and days, and the <c>/</c> separator, by a culture. This says it in its sname,<br/>
      /// where <c>ParseExact(text, format, CultureInfo.InvariantCulture, styles)</c> says it at each call.</remarks>
      public static DateOnly ParseExactInvariant(string text, [StringSyntax(StringSyntaxAttribute.DateOnlyFormat)] string format, DateTimeStyles styles)
         => DateOnly.ParseExact(text, format, CultureInfo.InvariantCulture, styles);

      ///<summary>Whether <paramref name="text"/> holds a date written in exactly <paramref name="format"/>, read by the rules of the<br/>
      /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, with the value in <paramref name="result"/> when it does, so the same<br/>
      /// whatever culture the program runs in, such as <c>DateOnly.TryParseExactInvariant("10 Dec 2026", "dd MMM yyyy", out var day)</c>,<br/>
      /// which reads the 10th of December 2026 where the current culture abbreviates December as Dez.<br/>
      /// What <c>DateOnly.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result)</c> returns: false,<br/>
      /// not an exception, for text that doesn't hold a date in exactly <paramref name="format"/>, null included.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>TryParseExact</c> reads by: an exact format<br/>
      /// still reads the names of months and days, and the <c>/</c> separator, by a culture. This says it in its sname,<br/>
      /// where <c>TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result)</c> says it at each call.</remarks>
      public static bool TryParseExactInvariant([NotNullWhen(true)] string? text,
                                                [NotNullWhen(true), StringSyntax(StringSyntaxAttribute.DateOnlyFormat)] string? format,
                                                out DateOnly result)
         => DateOnly.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);

      ///<summary>Whether <paramref name="text"/> holds a date written in exactly <paramref name="format"/> as <paramref name="styles"/> allow, read by<br/>
      /// the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, with the value in <paramref name="result"/> when it does,<br/>
      /// so the same whatever culture the program runs in, such as<br/>
      /// <c>DateOnly.TryParseExactInvariant(" 10 Dec 2026 ", "dd MMM yyyy", DateTimeStyles.AllowWhiteSpaces, out var day)</c>,<br/>
      /// which reads the 10th of December 2026 where the current culture abbreviates December as Dez.<br/>
      /// What <c>DateOnly.TryParseExact(text, format, CultureInfo.InvariantCulture, styles, out result)</c> returns: false, not an exception,<br/>
      /// for text that doesn't hold a date in exactly <paramref name="format"/>, null included, and for <paramref name="styles"/> other than<br/>
      /// those that allow white space, the only ones a <see cref="DateOnly"/> takes.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>TryParseExact</c> reads by: an exact format<br/>
      /// still reads the names of months and days, and the <c>/</c> separator, by a culture. This says it in its sname,<br/>
      /// where <c>TryParseExact(text, format, CultureInfo.InvariantCulture, styles, out result)</c> says it at each call.</remarks>
      public static bool TryParseExactInvariant([NotNullWhen(true)] string? text,
                                                [NotNullWhen(true), StringSyntax(StringSyntaxAttribute.DateOnlyFormat)] string? format,
                                                DateTimeStyles styles,
                                                out DateOnly result)
         => DateOnly.TryParseExact(text, format, CultureInfo.InvariantCulture, styles, out result);
   }
}
