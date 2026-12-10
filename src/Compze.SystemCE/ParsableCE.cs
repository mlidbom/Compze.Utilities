using System.Globalization;

namespace Compze.SystemCE;

///<summary>Conveniences on every <see cref="IParsable{TSelf}"/> type, such as the numbers and <see cref="DateTime"/>:<br/>
/// reading a value by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, such as <c>long.ParseInvariant(text)</c>.</summary>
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
         //review: the CA1000 suppression above, proposed to Magnus on topic 6798fa8abbe54a16b672761e7760477a (2026-12-10): the analyzer takes the
         //   extension block for a generic type. Without it, a static ParseInvariant for every IParsable<T> can't be written warning-free.
         //review-naming: ParsableCE, chosen without asking (2026-12-10), as the conveniences on a BCL type are <the type>CE: IParsable<T> here.
         return T.Parse(text, CultureInfo.InvariantCulture);
      }
   }
}
