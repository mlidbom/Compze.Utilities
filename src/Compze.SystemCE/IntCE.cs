using System.Globalization;

namespace Compze.SystemCE;

///<summary>Conveniences on <see cref="int"/>: parsing and formatting by the invariant culture, and sequences of integers that say<br/>
/// their bounds, such as <c>1.Through(5)</c>.</summary>
public static partial class IntCE
{
   ///<summary>The integer <paramref name="intAsString"/> holds, read by the rules of the<br/>
   /// <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same whatever culture the program runs in:<br/>
   /// what <c>int.Parse(intAsString, CultureInfo.InvariantCulture)</c> returns.</summary>
   public static int ParseInvariant(string intAsString) => int.Parse(intAsString, CultureInfo.InvariantCulture);

   extension(int @this)
   {
      ///<summary>The integer written by the rules of the <see cref="CultureInfo.InvariantCulture">invariant culture</see>, so the same<br/>
      /// whatever culture the program runs in: what <c>ToString(CultureInfo.InvariantCulture)</c> returns.</summary>
      public string ToStringInvariant() => @this.ToString(CultureInfo.InvariantCulture);
   }
}
