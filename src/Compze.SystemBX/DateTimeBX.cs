using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Compze.Internals.Contracts;

namespace Compze.SystemBX;

///<summary>Conveniences for <see cref="DateTime"/>: reading a date and time written in an exact format by the rules of the<br/>
/// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, such as <c>DateTime.ParseExactInvariant(text, "dd MMM yyyy HH:mm")</c>,<br/>
/// and converting a date and time to UTC only when it says whether it is local or UTC: <c>written.ToUniversalTimeRequiringKind()</c>.</summary>
public static class DateTimeBX
{
   //review-naming: DateTimeBX, chosen without asking (2026-12-11), as the conveniences on a BCL type are <the type>BX: DateTime here.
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

   extension(DateTime @this)
   {
      ///<summary>This date and time in UTC, as <see cref="DateTime.ToUniversalTime"/> converts it, except that it throws an<br/>
      /// <see cref="ArgumentException"/> when its <see cref="DateTime.Kind"/> is <see cref="DateTimeKind.Unspecified"/>.<br/>
      /// A UTC time comes back as it is, and a local time as the same instant in UTC.</summary>
      ///<remarks><see cref="DateTime.ToUniversalTime"/> takes a time of <see cref="DateTimeKind.Unspecified"/> kind to be local. A time read<br/>
      /// without its kind, such as one from a file or a database, is then silently shifted by the machine's offset from UTC,<br/>
      /// differently on machines in different time zones. Use this before storing or sending a time, so that such a time fails loudly instead.</remarks>
      public DateTime ToUniversalTimeRequiringKind() => @this.AssertHasKind().ToUniversalTime();

      DateTime AssertHasKind()
      {
         Argument.Assert(@this.Kind != DateTimeKind.Unspecified,
                         () => """
                               This DateTime instance does not have a Kind specified.
                               This means that it is impossible to accurately persist and restore, or serialize between systems, because it is impossible to know if it refers to the current TimeZone or to UTC timezone.
                               Please make sure that all DateTime instances passed to methods which will result in them being persisted or serialized contains a Kind
                               """);
         return @this;
      }
   }
}
