using System.Globalization;
using System.Runtime.CompilerServices;

namespace Compze.SystemCE;

public static partial class StringCE
{
   ///<summary>The interpolated string <paramref name="text"/>, with each value in it formatted by the rules of the<br/>
   /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same whatever culture the program runs in:<br/>
   /// <c>Invariant($"Waited {seconds:0.0} s")</c> is <c>"Waited 1.5 s"</c> on every machine.<br/>
   /// Use it for text that programs read or that must not change with the machine, such as file names, keys and log lines.</summary>
   ///<remarks>A plain <c>$"…"</c> formats numbers and dates by the current culture's rules: a decimal comma in Sweden, the day before<br/>
   /// the month in Britain. <see cref="FormattableString.Invariant"/> reads as well, but allocates a <see cref="FormattableString"/> and<br/>
   /// boxes each value; <c>string.Create(CultureInfo.InvariantCulture, $"…")</c> allocates neither, and reads poorly. This allocates<br/>
   /// only the string it returns, and takes a <c>+</c> of several interpolated strings as one.</remarks>
   public static string Invariant(ref InvariantCultureInterpolatedStringHandler text)
   {
      //review-naming: Invariant and InCurrentCulture, the snames of Magnus's go on the wish (2026-12-10), on StringCE rather than a class
      //   of their own, as they make strings: called as Invariant($"…") with using static Compze.SystemCE.StringCE.
      return text.ToStringAndClear();
   }

   ///<summary>The interpolated string <paramref name="text"/>, with each value in it formatted by the rules of the<br/>
   /// <see cref="CultureInfo.CurrentCulture">current culture</see>: what a plain <c>$"…"</c> gives, saying so at the call.<br/>
   /// Use it for text that people read, such as a message shown to the user.</summary>
   ///<remarks>The .NET analyzers' rule CA1305, "Specify IFormatProvider", asks which culture each formatting call uses. A call of<br/>
   /// this method or of <see cref="Invariant"/> answers it, where a plain <c>$"…"</c> leaves the reader guessing whether the culture<br/>
   /// was chosen or forgotten.</remarks>
   public static string InCurrentCulture(ref DefaultInterpolatedStringHandler text) => text.ToStringAndClear();
}
