using System.Runtime.CompilerServices;

// ReSharper disable InconsistentNaming

namespace Compze.Must;

/// <summary>
/// The assertion that a collection contains an item. A <see langword="null"/> collection fails, so it returns a non-nullable context.<br/>
/// For a check that no Compze.Must assertion makes, pass the predicate to <see cref="MustExtensions.Must{T}(T, Func{T, bool}, Func{T, string}, string, string)"/>,<br/>
/// such as <c>items.Must(it => !it.Contains(item))</c>, or, in the middle of a chain, to <see cref="SatisfyAssertions.Satisfy{T}(IAssertionContext{T}, Func{T, bool}, Func{T, string}, string)"/>:<br/>
/// either takes any predicate, and its failure shows the predicate and the value.
/// </summary>
/// <remarks>
/// It takes the subject as an <see cref="IEnumerable{T}"/> of its element type and returns the context as one, as<br/>
/// <see cref="EnumerableAssertions"/> do: the element type comes from the subject, so an item of a narrower type compiles.<br/>
/// It enumerates a lazy sequence once, into an array, as they do: the check, the failure message, the assertions chained after it<br/>
/// and the returned context's <see cref="IAssertionContext{T}.Actual"/> all use that array. A collection, such as a set, holds its<br/>
/// elements, and is used as it is, so a set's own comparer still decides.
/// </remarks>
public static class ContainmentAssertions
{
   /// <summary>Asserts that the collection contains <paramref name="item"/>, as the collection itself decides: a set by its own comparer.</summary>
   public static IAssertionContext<IEnumerable<TItem>> Contain<TItem>(this IAssertionContext<IEnumerable<TItem>?> context, TItem item, [CallerArgumentExpression(nameof(item))] string itemExpression = null!)
      => context.WithItsSubjectMaterialized()
                .RunAssertionThatANullValueFails(it => ContainsAsTheCollectionItselfDecides(it, item), expressionValues: [new(itemExpression, item)]);

   /// <summary>
   /// Whether <paramref name="collection"/> contains <paramref name="item"/>, asking the collection itself where it can answer.<br/>
   /// <see cref="Enumerable.Contains{TSource}(IEnumerable{TSource}, TSource)"/> asks an <see cref="ICollection{T}"/>, which every .NET set is;<br/>
   /// a read-only set that isn't one would otherwise be searched by the default equality, not by its own comparer.
   /// </summary>
   static bool ContainsAsTheCollectionItselfDecides<TItem>(IEnumerable<TItem> collection, TItem item) =>
      collection is IReadOnlySet<TItem> readOnlySet ? readOnlySet.Contains(item) : collection.Contains(item);
}
