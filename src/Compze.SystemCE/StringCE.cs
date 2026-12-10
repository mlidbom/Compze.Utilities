namespace Compze.SystemCE;

///<summary>Conveniences on <see cref="string"/>: comparisons that say how they compare, such as<br/>
/// <see cref="extension(string).StartsWithOrdinal(string)"/>, lower case on purpose, and joining a sequence of strings.</summary>
public static partial class StringCE
{
   extension(IEnumerable<string> @this)
   {
      ///<summary>The strings one after another, with nothing between them: what <see cref="string.Concat(IEnumerable{string})"/> returns.</summary>
      public string Join() => string.Concat(@this);

      ///<summary>The strings with <paramref name="separator"/> between each two of them: what<br/>
      /// <see cref="string.Join(string, IEnumerable{string})"/> returns.</summary>
      public string Join(string separator) => string.Join(separator, @this);
   }
}
