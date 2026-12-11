using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Compze.SystemCE;

///<summary>Conveniences for <see cref="DateTime"/>: reading a date and time written in an exact format by the rules of the<br/>
/// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, such as <c>DateTime.ParseExactInvariant(text, "dd MMM yyyy HH:mm")</c>.</summary>
public static class DateTimeCE
{
   //review-naming: DateTimeCE, chosen without asking (2026-12-11), as the conveniences on a BCL type are <the type>CE: DateTime here.
   extension(DateTime)
   {
      ///<summary>The date and time <paramref name="text"/> holds, written in exactly <paramref name="format"/>, read by the rules of the<br/>
      /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same whatever culture the program runs in, such as<br/>
      /// <c>DateTime.ParseExactInvariant("10 Dec 2026 14:30", "dd MMM yyyy HH:mm")</c>, which is the 10th of December 2026 at 14:30<br/>
      /// where the current culture abbreviates December as Dez. What <c>DateTime.ParseExact(text, format, CultureInfo.InvariantCulture)</c><br/>
      /// returns, throwing the <see cref="FormatException"/> it throws for text that doesn't hold a date and time in exactly <paramref name="format"/>.</summary>
      ///<remarks>An exact format still reads by a culture: the names of months and days, the AM and PM designators, and the <c>/</c> and <c>:</c><br/>
      /// separators. So each call names one, and the invariant culture is almost always the one meant. This says it in its sname,<br/>
      /// where <c>ParseExact(text, format, CultureInfo.InvariantCulture)</c> says it at each call.</remarks>
      public static DateTime ParseExactInvariant(string text, [StringSyntax(StringSyntaxAttribute.DateTimeFormat)] string format)
         => DateTime.ParseExact(text, format, CultureInfo.InvariantCulture);

      ///<summary>The date and time <paramref name="text"/> holds, written in exactly <paramref name="format"/> as <paramref name="styles"/> allow,<br/>
      /// read by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same whatever culture the program runs in,<br/>
      /// such as <c>DateTime.ParseExactInvariant("10 Dec 2026 15:30 +01:00", "dd MMM yyyy HH:mm zzz", DateTimeStyles.AdjustToUniversal)</c>,<br/>
      /// which is the 10th of December 2026 at 14:30 UTC where the current culture abbreviates December as Dez.<br/>
      /// What <c>DateTime.ParseExact(text, format, CultureInfo.InvariantCulture, styles)</c> returns, throwing the <see cref="FormatException"/><br/>
      /// it throws for text that doesn't hold a date and time in exactly <paramref name="format"/>.</summary>
      ///<remarks>An exact format still reads by a culture: the names of months and days, the AM and PM designators, and the <c>/</c> and <c>:</c><br/>
      /// separators. So each call names one, and the invariant culture is almost always the one meant. This says it in its sname,<br/>
      /// where <c>ParseExact(text, format, CultureInfo.InvariantCulture, styles)</c> says it at each call.</remarks>
      public static DateTime ParseExactInvariant(string text, [StringSyntax(StringSyntaxAttribute.DateTimeFormat)] string format, DateTimeStyles styles)
         => DateTime.ParseExact(text, format, CultureInfo.InvariantCulture, styles);

      ///<summary>Whether <paramref name="text"/> holds a date and time written in exactly <paramref name="format"/>, read by the rules of the<br/>
      /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, with the value in <paramref name="result"/> when it does, so the same<br/>
      /// whatever culture the program runs in, such as <c>DateTime.TryParseExactInvariant("10 Dec 2026 14:30", "dd MMM yyyy HH:mm", out var start)</c>,<br/>
      /// which reads the 10th of December 2026 at 14:30 where the current culture abbreviates December as Dez.<br/>
      /// What <c>DateTime.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result)</c> returns: false,<br/>
      /// not an exception, for text that doesn't hold a date and time in exactly <paramref name="format"/>, null included.</summary>
      ///<remarks>An exact format still reads by a culture: the names of months and days, the AM and PM designators, and the <c>/</c> and <c>:</c><br/>
      /// separators. So each call names one, and the invariant culture is almost always the one meant. This says it in its sname,<br/>
      /// where <c>TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result)</c> says it at each call.</remarks>
      public static bool TryParseExactInvariant([NotNullWhen(true)] string? text,
                                                [NotNullWhen(true), StringSyntax(StringSyntaxAttribute.DateTimeFormat)] string? format,
                                                out DateTime result)
         => DateTime.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);

      ///<summary>Whether <paramref name="text"/> holds a date and time written in exactly <paramref name="format"/> as <paramref name="styles"/> allow,<br/>
      /// read by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, with the value in <paramref name="result"/> when it does,<br/>
      /// so the same whatever culture the program runs in, such as<br/>
      /// <c>DateTime.TryParseExactInvariant("10 Dec 2026 15:30 +01:00", "dd MMM yyyy HH:mm zzz", DateTimeStyles.AdjustToUniversal, out var start)</c>,<br/>
      /// which reads the 10th of December 2026 at 14:30 UTC where the current culture abbreviates December as Dez.<br/>
      /// What <c>DateTime.TryParseExact(text, format, CultureInfo.InvariantCulture, styles, out result)</c> returns: false, not an exception,<br/>
      /// for text that doesn't hold a date and time in exactly <paramref name="format"/>, null included.</summary>
      ///<remarks>An exact format still reads by a culture: the names of months and days, the AM and PM designators, and the <c>/</c> and <c>:</c><br/>
      /// separators. So each call names one, and the invariant culture is almost always the one meant. This says it in its sname,<br/>
      /// where <c>TryParseExact(text, format, CultureInfo.InvariantCulture, styles, out result)</c> says it at each call.</remarks>
      public static bool TryParseExactInvariant([NotNullWhen(true)] string? text,
                                                [NotNullWhen(true), StringSyntax(StringSyntaxAttribute.DateTimeFormat)] string? format,
                                                DateTimeStyles styles,
                                                out DateTime result)
         => DateTime.TryParseExact(text, format, CultureInfo.InvariantCulture, styles, out result);
   }
}
