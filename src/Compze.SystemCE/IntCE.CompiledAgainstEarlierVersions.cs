using System.ComponentModel;

namespace Compze.SystemCE;

public static partial class IntCE
{
   ///<summary>The integer written by the rules of the invariant culture: kept only so that packages compiled against Compze.SystemCE 0.1.0-beta,<br/>
   /// which called it as <c>count.ToStringInvariant()</c>, still run. Code compiled now calls<br/>
   /// <see cref="FormattableCE.extension{T}(T).ToStringInvariant"/> with the same <c>count.ToStringInvariant()</c>.</summary>
   [Obsolete("Call ToStringInvariant() on the int, which every IFormattable has with using Compze.SystemCE;.")]
   [EditorBrowsable(EditorBrowsableState.Never)]
   // ReSharper disable once UnusedMember.Global Called by packages compiled against 0.1.0-beta, such as Compze.Sql.PostgreSql 0.12.5-alpha, which no inspection sees.
   public static string ToStringInvariant(int value)
   {
      //todo: remove once Compze has released its packages against Compze.SystemCE 0.2.0-beta, as a breaking change to an API Compze's
      //   packages use ships in two releases (the repository's rule on who depends on these packages; 2026-12-10): the published
      //   Compze.Sql.PostgreSql 0.12.5-alpha calls it, and the release's binding check refuses a Compze.SystemCE without it.
      return value.ToStringInvariant();
   }
}
