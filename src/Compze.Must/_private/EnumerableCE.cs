using JetBrains.Annotations;

namespace Compze.Must._private;

/// <summary>
/// Fixing the elements of a sequence before an assertion reads it, so that what the assertion checks, what its failure message<br/>
/// shows, and what the assertions chained after it check are the same elements, enumerated once.
/// </summary>
/// <remarks>
/// A lazy sequence, such as a LINQ query or an iterator method's sequence, makes its elements each time it is enumerated: they may<br/>
/// differ from one enumeration to the next, as those of a query over something that changes do, and each enumeration repeats<br/>
/// whatever side effects making them has.
/// </remarks>
static class EnumerableCE
{
   extension<TElement>(IEnumerable<TElement> @this)
   {
      /// <summary>
      /// The sequence with its elements fixed: the sequence itself when it holds its elements, as a collection or a string does,<br/>
      /// and otherwise its elements, enumerated once, in an array.
      /// </summary>
      internal IEnumerable<TElement> Materialized() => HoldsItsElements(@this) ? @this : ElementsInAnArray(@this);
   }

   /// <summary>Whether <paramref name="sequence"/> holds its elements, so that enumerating it again gives the same ones: a collection or a string.</summary>
   static bool HoldsItsElements<TElement>([NoEnumeration] IEnumerable<TElement> sequence) =>
      sequence is ICollection<TElement> or IReadOnlyCollection<TElement> or string;

   /// <summary><paramref name="sequence"/> enumerated once, into an array, which failure messages show as one, such as a <c>System.Int32[]</c>.</summary>
   static TElement[] ElementsInAnArray<TElement>(IEnumerable<TElement> sequence) => [..sequence];

   extension<TElement>(IAssertionContext<IEnumerable<TElement>?> @this)
   {
      /// <summary>
      /// The context over the subject <see cref="Materialized{TElement}(IEnumerable{TElement})"/>: the assertion run on it, its failure<br/>
      /// message, and the assertions chained after it all read the same elements. A <see langword="null"/> subject stays <see langword="null"/>.
      /// </summary>
      internal IAssertionContext<IEnumerable<TElement>?> WithItsSubjectMaterialized() =>
         @this.Actual is {} subject
            ? new AssertionContext<IEnumerable<TElement>?>(subject.Materialized(), @this.Expression, @this.SerializationRules)
            : @this;
   }
}
