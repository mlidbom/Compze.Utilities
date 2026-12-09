namespace Compze.Must._private;

/// <summary>
/// How the elements of an actual collection differ from those of an expected one, order aside: what the expected collection<br/>
/// holds that the actual one lacks, and what the actual one holds that the expected one lacks, each element counted as often as it occurs.
/// </summary>
/// <remarks>
/// Elements are compared by <see cref="EqualityComparer{T}.Default"/>, as <see cref="Enumerable.SequenceEqual{TSource}(IEnumerable{TSource}, IEnumerable{TSource})"/><br/>
/// compares them, so only their <see cref="object.Equals(object)"/> decides, never their hash codes.<br/>
/// Each element of the actual collection is matched against those of the expected one that are still unmatched, so the comparison<br/>
/// takes time in proportion to the product of the two collections' lengths.
/// </remarks>
sealed class DifferenceInElements<TElement>
{
   DifferenceInElements(TElement[] missing, TElement[] extra)
   {
      Missing = missing;
      Extra = extra;
   }

   /// <summary>What the expected collection holds that the actual one lacks, in the expected collection's order.</summary>
   public IReadOnlyList<TElement> Missing { get; }

   /// <summary>What the actual collection holds that the expected one lacks, in the actual collection's order.</summary>
   public IReadOnlyList<TElement> Extra { get; }

   /// <summary>Whether both collections hold the same elements, each as many times.</summary>
   public bool IsNone => Missing.Count == 0 && Extra.Count == 0;

   public static DifferenceInElements<TElement> Between(IEnumerable<TElement> actual, IEnumerable<TElement> expected)
   {
      var unmatchedExpected = expected.ToList();
      var extra = new List<TElement>();
      foreach(var element in actual)
      {
         var matchIndex = unmatchedExpected.FindIndex(expectedElement => EqualityComparer<TElement>.Default.Equals(element, expectedElement));
         if(matchIndex >= 0)
            unmatchedExpected.RemoveAt(matchIndex);
         else
            extra.Add(element);
      }

      return new DifferenceInElements<TElement>(missing: [..unmatchedExpected], extra: [..extra]);
   }
}
