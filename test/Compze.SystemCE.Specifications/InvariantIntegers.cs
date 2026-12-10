using System.Globalization;

namespace Compze.SystemCE.Specifications;

///<summary><see cref="IntCE.ParseInvariant"/> and <see cref="IntCE.extension(int).ToStringInvariant"/> in a culture that writes a minus<br/>
/// sign of its own, U+2212, where the invariant culture writes the ASCII hyphen-minus.</summary>
public class InvariantIntegers
{
   const char CulturalMinusSign = (char)0x2212;

   [XF] public void ToStringInvariant_writes_the_invariant_cultures_minus_sign_whatever_the_current_culture() =>
      InACultureWithItsOwnMinusSign(() => (-42).ToStringInvariant()).Must().Be("-42");

   [XF] public void ParseInvariant_reads_the_invariant_cultures_minus_sign_whatever_the_current_culture() =>
      InACultureWithItsOwnMinusSign(() => IntCE.ParseInvariant("-42")).Must().Be(-42);

   [XF] public void the_culture_used_for_these_specifications_does_write_its_own_minus_sign() =>
      InACultureWithItsOwnMinusSign(() => (-42).ToString(CultureInfo.CurrentCulture)).Must().Be($"{CulturalMinusSign}42");

   static TResult InACultureWithItsOwnMinusSign<TResult>(Func<TResult> operation)
   {
      var originalCulture = CultureInfo.CurrentCulture;
      var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
      culture.NumberFormat.NegativeSign = CulturalMinusSign.ToString();
      CultureInfo.CurrentCulture = culture;
      try
      {
         return operation();
      }
      finally
      {
         CultureInfo.CurrentCulture = originalCulture;
      }
   }
}
