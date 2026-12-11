using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

namespace Compze.SystemCE;

///<summary>Conveniences on every <see cref="IParsable{TSelf}"/> type, such as the numbers, <see cref="DateTime"/> and <see cref="TimeSpan"/>:<br/>
/// reading a value by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, such as <c>long.ParseInvariant(text)</c><br/>
/// and <c>long.TryParseInvariant(text, out var count)</c>, and, for the numbers, by <see cref="NumberStyles"/> too.</summary>
public static class ParsableCE
{
   extension<T>(T) where T : IParsable<T>
   {
      ///<summary>The value <paramref name="text"/> holds, read by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>,<br/>
      /// so the same whatever culture the program runs in, such as <c>double.ParseInvariant("1.5")</c>, which is 1.5 where the current<br/>
      /// culture reads a decimal comma. What <c>T.Parse(text, CultureInfo.InvariantCulture)</c> returns, throwing the<br/>
      /// <see cref="FormatException"/> it throws for text that doesn't hold a <typeparamref name="T"/>.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>Parse</c> reads by. This says it in<br/>
      /// its sname, where <c>Parse(text, CultureInfo.InvariantCulture)</c> says it at each call.</remarks>
#pragma warning disable CA1000 // Do not declare static members on generic types: its reason, that a caller must name the type argument, doesn't hold for a static extension member, whose receiver names it: long.ParseInvariant(text).
      public static T ParseInvariant(string text)
#pragma warning restore CA1000
      {
         //review: the CA1000 suppressions on both ParseInvariant and both TryParseInvariant, proposed to Magnus on topic 6798fa8abbe54a16b672761e7760477a
         //   (2026-12-10): the analyzer takes the extension block for a generic type. Without them, a static ParseInvariant or TryParseInvariant
         //   for every IParsable<T> or INumberBase<T> can't be written warning-free.
         //review-naming: ParsableCE, chosen without asking (2026-12-10), as the conveniences on a BCL type are <the type>CE: IParsable<T> here.
         return T.Parse(text, CultureInfo.InvariantCulture);
      }

      ///<summary>Whether <paramref name="text"/> holds a <typeparamref name="T"/>, read by the rules of the<br/>
      /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, with the value in <paramref name="result"/> when it does, so the same<br/>
      /// whatever culture the program runs in, such as <c>double.TryParseInvariant("1.5", out var value)</c>, which reads 1.5 where the<br/>
      /// current culture reads a decimal comma. What <c>T.TryParse(text, CultureInfo.InvariantCulture, out result)</c> returns: false,<br/>
      /// not an exception, for text that doesn't hold a <typeparamref name="T"/>, null included.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>TryParse</c> reads by. This says it in<br/>
      /// its sname, where <c>TryParse(text, CultureInfo.InvariantCulture, out result)</c> says it at each call.</remarks>
#pragma warning disable CA1000 // Do not declare static members on generic types: its reason, that a caller must name the type argument, doesn't hold for a static extension member, whose receiver names it: long.TryParseInvariant(text, out var count).
      public static bool TryParseInvariant([NotNullWhen(true)] string? text, [MaybeNullWhen(false)] out T result)
#pragma warning restore CA1000
         => T.TryParse(text, CultureInfo.InvariantCulture, out result);
   }

   extension<T>(T) where T : INumberBase<T>
   {
      ///<summary>The value <paramref name="text"/> holds, written in <paramref name="styles"/>, read by the rules of the<br/>
      /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same whatever culture the program runs in, such as<br/>
      /// <c>int.ParseInvariant("ff", NumberStyles.HexNumber)</c>, which is 255, or <c>decimal.ParseInvariant("1,234.5", NumberStyles.Number)</c>,<br/>
      /// which is 1234.5 where the current culture groups digits with a space and reads a decimal comma.<br/>
      /// What <c>T.Parse(text, styles, CultureInfo.InvariantCulture)</c> returns, throwing the <see cref="FormatException"/> it throws<br/>
      /// for text that doesn't hold a <typeparamref name="T"/> in <paramref name="styles"/>.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>Parse</c> reads by. This says it in<br/>
      /// its sname, where <c>Parse(text, styles, CultureInfo.InvariantCulture)</c> says it at each call.</remarks>
#pragma warning disable CA1000 // Do not declare static members on generic types: its reason, that a caller must name the type argument, doesn't hold for a static extension member, whose receiver names it: int.ParseInvariant(text, NumberStyles.HexNumber).
      public static T ParseInvariant(string text, NumberStyles styles)
#pragma warning restore CA1000
         => T.Parse(text, styles, CultureInfo.InvariantCulture);

      ///<summary>Whether <paramref name="text"/> holds a <typeparamref name="T"/> written in <paramref name="styles"/>, read by the rules of the<br/>
      /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, with the value in <paramref name="result"/> when it does, such as<br/>
      /// <c>int.TryParseInvariant("ff", NumberStyles.HexNumber, out var id)</c>, or <c>decimal.TryParseInvariant("1,234.5", NumberStyles.Number, out var amount)</c>,<br/>
      /// which reads 1234.5 where the current culture groups digits with a space and reads a decimal comma.<br/>
      /// What <c>T.TryParse(text, styles, CultureInfo.InvariantCulture, out result)</c> returns: false, not an exception, for text that<br/>
      /// doesn't hold a <typeparamref name="T"/> in <paramref name="styles"/>, null included.</summary>
      ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each <c>TryParse</c> reads by. This says it in<br/>
      /// its sname, where <c>TryParse(text, styles, CultureInfo.InvariantCulture, out result)</c> says it at each call.</remarks>
#pragma warning disable CA1000 // Do not declare static members on generic types: its reason, that a caller must name the type argument, doesn't hold for a static extension member, whose receiver names it: int.TryParseInvariant(text, NumberStyles.HexNumber, out var id).
      public static bool TryParseInvariant([NotNullWhen(true)] string? text, NumberStyles styles, [MaybeNullWhen(false)] out T result)
#pragma warning restore CA1000
         => T.TryParse(text, styles, CultureInfo.InvariantCulture, out result);
   }
}
