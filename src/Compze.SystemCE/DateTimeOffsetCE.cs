using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Compze.SystemCE;

///<summary>Conveniences for <see cref="DateTimeOffset"/>: reading a date and time with its offset from UTC, written in an exact format by the rules of the<br/>
/// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, such as <c>DateTimeOffset.ParseExactInvariant(text, "dd MMM yyyy HH:mm zzz")</c>.</summary>
public static class DateTimeOffsetCE
{
   //review-naming: DateTimeOffsetCE, chosen without asking (2026-12-11), as the conveniences on a BCL type are <the type>CE: DateTimeOffset here.
   extension(DateTimeOffset)
   {
      ///<summary>The date and time with its offset from UTC that <paramref name="text"/> holds, written in exactly <paramref name="format"/>,<br/>
      /// read by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same whatever culture the program runs in,<br/>
      /// such as <c>DateTimeOffset.ParseExactInvariant("10 Dec 2026 14:30 +01:00", "dd MMM yyyy HH:mm zzz")</c>, which is the 10th of December 2026<br/>
      /// at 14:30, an hour ahead of UTC, where the current culture abbreviates December as Dez.<br/>
      /// What <c>DateTimeOffset.ParseExact(text, format, CultureInfo.InvariantCulture)</c> returns, throwing the <see cref="FormatException"/><br/>
      /// it throws for text that doesn't hold a date and time in exactly <paramref name="format"/>.</summary>
      ///<remarks>An exact format still reads by a culture: the names of months and days, the AM and PM designators, and the <c>/</c> and <c>:</c><br/>
      /// separators. So each call names one, and the invariant culture is almost always the one meant. This says it in its sname,<br/>
      /// where <c>ParseExact(text, format, CultureInfo.InvariantCulture)</c> says it at each call.</remarks>
      public static DateTimeOffset ParseExactInvariant(string text, [StringSyntax(StringSyntaxAttribute.DateTimeFormat)] string format)
         => DateTimeOffset.ParseExact(text, format, CultureInfo.InvariantCulture);

      ///<summary>The date and time with its offset from UTC that <paramref name="text"/> holds, written in exactly <paramref name="format"/> as<br/>
      /// <paramref name="styles"/> allow, read by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same whatever<br/>
      /// culture the program runs in, such as <c>DateTimeOffset.ParseExactInvariant("10 Dec 2026 14:30", "dd MMM yyyy HH:mm", DateTimeStyles.AssumeUniversal)</c>,<br/>
      /// which is the 10th of December 2026 at 14:30 UTC where the current culture abbreviates December as Dez.<br/>
      /// What <c>DateTimeOffset.ParseExact(text, format, CultureInfo.InvariantCulture, styles)</c> returns, throwing the <see cref="FormatException"/><br/>
      /// it throws for text that doesn't hold a date and time in exactly <paramref name="format"/>.</summary>
      ///<remarks>An exact format still reads by a culture: the names of months and days, the AM and PM designators, and the <c>/</c> and <c>:</c><br/>
      /// separators. So each call names one, and the invariant culture is almost always the one meant. This says it in its sname,<br/>
      /// where <c>ParseExact(text, format, CultureInfo.InvariantCulture, styles)</c> says it at each call.</remarks>
      public static DateTimeOffset ParseExactInvariant(string text, [StringSyntax(StringSyntaxAttribute.DateTimeFormat)] string format, DateTimeStyles styles)
         => DateTimeOffset.ParseExact(text, format, CultureInfo.InvariantCulture, styles);

      ///<summary>Whether <paramref name="text"/> holds a date and time with its offset from UTC, written in exactly <paramref name="format"/>,<br/>
      /// read by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, with the value in <paramref name="result"/> when it does,<br/>
      /// so the same whatever culture the program runs in, such as<br/>
      /// <c>DateTimeOffset.TryParseExactInvariant("10 Dec 2026 14:30 +01:00", "dd MMM yyyy HH:mm zzz", out var start)</c>, which reads the 10th of<br/>
      /// December 2026 at 14:30, an hour ahead of UTC, where the current culture abbreviates December as Dez.<br/>
      /// What <c>DateTimeOffset.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result)</c> returns: false,<br/>
      /// not an exception, for text that doesn't hold a date and time in exactly <paramref name="format"/>, null included.</summary>
      ///<remarks>An exact format still reads by a culture: the names of months and days, the AM and PM designators, and the <c>/</c> and <c>:</c><br/>
      /// separators. So each call names one, and the invariant culture is almost always the one meant. This says it in its sname,<br/>
      /// where <c>TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result)</c> says it at each call.</remarks>
      public static bool TryParseExactInvariant([NotNullWhen(true)] string? text,
                                                [NotNullWhen(true), StringSyntax(StringSyntaxAttribute.DateTimeFormat)] string? format,
                                                out DateTimeOffset result)
         => DateTimeOffset.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);

      ///<summary>Whether <paramref name="text"/> holds a date and time with its offset from UTC, written in exactly <paramref name="format"/> as<br/>
      /// <paramref name="styles"/> allow, read by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, with the value in<br/>
      /// <paramref name="result"/> when it does, so the same whatever culture the program runs in, such as<br/>
      /// <c>DateTimeOffset.TryParseExactInvariant("10 Dec 2026 14:30", "dd MMM yyyy HH:mm", DateTimeStyles.AssumeUniversal, out var start)</c>,<br/>
      /// which reads the 10th of December 2026 at 14:30 UTC where the current culture abbreviates December as Dez.<br/>
      /// What <c>DateTimeOffset.TryParseExact(text, format, CultureInfo.InvariantCulture, styles, out result)</c> returns: false, not an exception,<br/>
      /// for text that doesn't hold a date and time in exactly <paramref name="format"/>, null included.</summary>
      ///<remarks>An exact format still reads by a culture: the names of months and days, the AM and PM designators, and the <c>/</c> and <c>:</c><br/>
      /// separators. So each call names one, and the invariant culture is almost always the one meant. This says it in its sname,<br/>
      /// where <c>TryParseExact(text, format, CultureInfo.InvariantCulture, styles, out result)</c> says it at each call.</remarks>
      public static bool TryParseExactInvariant([NotNullWhen(true)] string? text,
                                                [NotNullWhen(true), StringSyntax(StringSyntaxAttribute.DateTimeFormat)] string? format,
                                                DateTimeStyles styles,
                                                out DateTimeOffset result)
         => DateTimeOffset.TryParseExact(text, format, CultureInfo.InvariantCulture, styles, out result);
   }
}
