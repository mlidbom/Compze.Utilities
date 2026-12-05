namespace Compze.Must._private;

/// <summary>
/// The conveniences on strings that Must's messages are written with. Taken from Compze.Internals.SystemCE, Compze's own
/// conveniences, which stay in Compze, so that this package doesn't depend on it.
/// </summary>
static class StringCE
{
   extension(string @this)
   {
      internal bool ContainsOrdinal(string value) => @this.Contains(value, StringComparison.Ordinal);
      internal bool StartsWithOrdinal(string start) => @this.StartsWith(start, StringComparison.Ordinal);
      internal bool EndsWithOrdinal(string ending) => @this.EndsWith(ending, StringComparison.Ordinal);
      internal string ReplaceOrdinal(string oldValue, string newValue) => @this.Replace(oldValue, newValue, StringComparison.Ordinal);

      /// <summary>Each line of the string indented by three spaces, its lines ending in <see cref="Environment.NewLine"/>.</summary>
      internal string Indent() => @this.ReplaceLineEndings().Split(Environment.NewLine).Select(line => $"   {line}").JoinLines();

      /// <summary>
      /// The string without the lines that <paramref name="predicate"/> matches, its lines ending in <see cref="Environment.NewLine"/>.<br/>
      /// A line ends at any line ending, whichever the string has: text from a raw string literal holds the line endings of the<br/>
      /// source file it was compiled from, which needn't be the line endings of the operating system it runs on.
      /// </summary>
      internal string RemoveLinesWhere(Func<string, bool> predicate) => @this.ReplaceLineEndings()
                                                                            .Split(Environment.NewLine)
                                                                            .Where(it => !predicate(it))
                                                                            .JoinLines();
   }

   extension(IEnumerable<string> @this)
   {
      internal string Join(string separator) => string.Join(separator, @this);
      internal string JoinLines() => string.Join(Environment.NewLine, @this);
   }
}
