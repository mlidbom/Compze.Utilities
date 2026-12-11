using System.Runtime.CompilerServices;

// ReSharper disable InconsistentNaming

namespace Compze.Must;

/// <summary>
/// Assertions over enumerable sequences.<br/>
/// For a check that no Compze.Must assertion makes, pass the predicate to <see cref="MustExtensions.Must{T}(T, Func{T, bool}, Func{T, string}, string, string)"/>,<br/>
/// such as <c>items.Must(it => !it.Contains(item))</c>, or, in the middle of a chain, to <see cref="SatisfyAssertions.Satisfy{T}(IAssertionContext{T}, Func{T, bool}, Func{T, string}, string)"/>:<br/>
/// either takes any predicate, and its failure shows the predicate and the value.
/// </summary>
/// <remarks>
/// Each takes the subject as an <see cref="IEnumerable{T}"/> of its element type and returns the context as one, as<br/>
/// <see cref="ContainmentAssertions.Contain{TItem}"/> does. The element type comes from the subject, so the expected values<br/>
/// need no type of their own: <c>[]</c>, values of a narrower type than the subject's elements, and values of several types<br/>
/// all compile. The subject's own collection type, such as <see cref="List{T}"/>, is not kept for the assertions after it.
/// </remarks>
/// <remarks>
/// Each enumerates a lazy sequence once, the subject and the expected elements alike. A sequence that doesn't hold its elements,<br/>
/// such as a LINQ query or an iterator method's sequence, is enumerated once, into an array: the check, the failure message, the<br/>
/// assertions chained after it and the returned context's <see cref="IAssertionContext{T}.Actual"/> all use that array, and the<br/>
/// failure message shows the array, not the sequence's own type. The whole sequence is enumerated, even where the check needs only<br/>
/// its first element, as <see cref="NotBeEmpty{TElement}"/>'s does. A collection or a string holds its elements, and is used as it is.
/// </remarks>
public static class EnumerableAssertions
{
   /// <summary>Asserts that the sequence contains exactly <paramref name="count"/> elements. A <see langword="null"/> sequence fails, so the returned context is non-nullable.</summary>
   public static IAssertionContext<IEnumerable<TElement>> HaveCount<TElement>(this IAssertionContext<IEnumerable<TElement>?> context, int count, [CallerArgumentExpression(nameof(count))] string countExpression = null!)
      => context.WithItsSubjectMaterialized()
                .RunAssertionThatANullValueFails(it => it.Count() == count,
                                                 failureMessage: it => $"Expected count to be {count} but it was {it.Count()}",
                                                 expressionValues: [new(countExpression, count)]);

   /// <summary>Asserts that the sequence is empty. A <see langword="null"/> sequence is not empty: it fails, so the returned context is non-nullable.</summary>
   public static IAssertionContext<IEnumerable<TElement>> BeEmpty<TElement>(this IAssertionContext<IEnumerable<TElement>?> context)
      //bug: A subject that is a struct enumerable, such as JsonElement.ArrayEnumerator or ImmutableArray<T>, doesn't compile with
      //   BeEmpty, NotBeEmpty, HaveCount, SequenceEqual or ContainmentAssertions.Contain (CS0411): covariance doesn't apply to a
      //   value type, so an IAssertionContext<JsonElement.ArrayEnumerator> is no IAssertionContext<IEnumerable<JsonElement>?>.
      //   Broken since 0.8.0-alpha took the element type from the subject; 0.7.0-alpha accepted it. Found by JAStudio
      //   (2026-11-14), which calls ToList() meanwhile. Type inference doesn't use constraints, so an overload constrained to
      //   IEnumerable<TElement> wouldn't infer TElement either.
      => context.WithItsSubjectMaterialized().RunAssertionThatANullValueFails(it => !it.Any());

   /// <summary>Asserts that the sequence contains at least one element. A <see langword="null"/> sequence fails, so the returned context is non-nullable.</summary>
   public static IAssertionContext<IEnumerable<TElement>> NotBeEmpty<TElement>(this IAssertionContext<IEnumerable<TElement>?> context)
      => context.WithItsSubjectMaterialized().RunAssertionThatANullValueFails(it => it.Any());

   //Todo: rename
   /// <summary>
   /// Asserts that the sequence equals <paramref name="expected"/> element-by-element, rendering a diff on failure. A <see langword="null"/> sequence<br/>
   /// fails, so the returned context is non-nullable. A <see langword="null"/> <paramref name="expected"/> is a bug in the test: it throws an <see cref="ArgumentNullException"/>.
   /// </summary>
   public static IAssertionContext<IEnumerable<TElement>> SequenceEqual<TElement>(this IAssertionContext<IEnumerable<TElement>?> context, IEnumerable<TElement> expected, [CallerArgumentExpression(nameof(expected))] string expectedExpression = null!)
   {
      Argument.NotNull(expected, expectedExpression);
      var subject = context.WithItsSubjectMaterialized();
      var expectedElements = expected.Materialized();
      return subject.RunAssertionThatANullValueFails(it => it.SequenceEqual(expectedElements), messageOverride: _ => FailureMessage());

      string FailureMessage()
      {
         var actual = subject.ReadForAFailureMessage(subject.Actual);
         var expectedReading = subject.ReadForAFailureMessage(expectedElements);
         return $"""
                 {subject.FailingAssertionHeading(nameof(SequenceEqual), [new(expectedExpression, expectedElements)])}
                 {subject.Diff(expectedReading, actual)}
                 {subject.ExpressionValue(subject.Expression, actual)}
                 {subject.ExpressionValue(expectedExpression, expectedReading)}
                 """;
      }
   }

   /// <summary>
   /// Asserts that the sequence holds exactly the elements of <paramref name="expected"/>, in any order: each element as many times<br/>
   /// as <paramref name="expected"/> holds it, and nothing else. On failure it shows what <paramref name="expected"/> holds that the<br/>
   /// sequence lacks, and what the sequence holds that <paramref name="expected"/> lacks, each in the order its collection has it.
   /// </summary>
   /// <remarks>
   /// Elements are compared as <see cref="SequenceEqual{TElement}"/> compares them, by <see cref="EqualityComparer{T}.Default"/>.<br/>
   /// A <see langword="null"/> sequence fails, so the returned context is non-nullable. A <see langword="null"/> <paramref name="expected"/><br/>
   /// is a bug in the test: it throws an <see cref="ArgumentNullException"/>.
   /// </remarks>
   public static IAssertionContext<IEnumerable<TElement>> ContainExactlyInAnyOrder<TElement>(this IAssertionContext<IEnumerable<TElement>?> context, IEnumerable<TElement> expected, [CallerArgumentExpression(nameof(expected))] string expectedExpression = null!)
   {
      //review-naming: ContainExactlyInAnyOrder, after AssertJ's containsExactlyInAnyOrder, with Must's Contain. JAStudio suggested
      //   HoldExactlyInAnyOrder. (Claude, 2026-12-09)
      Argument.NotNull(expected, expectedExpression);
      var subject = context.WithItsSubjectMaterialized();
      var expectedElements = expected.Materialized();
      return subject.RunAssertionThatANullValueFails(
         it => DifferenceInElements<TElement>.Between(it, expectedElements).IsNone,
         messageOverride: _ => FailureMessage(DifferenceInElements<TElement>.Between(subject.Actual._assert().NotNull(), expectedElements)));

      //bug: An element that reads differently each time, such as one whose getter makes a new value each time, can show one reading in
      //   what one collection lacks and another in the whole collection below it: each value shown is read once, by a ValueReading, but
      //   the same element is in two of them. A fix would serialize each element once and build each shown value's JSON from those.
      string FailureMessage(DifferenceInElements<TElement> difference) =>
         $"""
          {subject.FailingAssertionHeading(nameof(ContainExactlyInAnyOrder), [new(expectedExpression, expectedElements)])}
          {ElementsIfAny($"What {expectedExpression} holds and {subject.Expression} lacks", difference.Missing)}
          {ElementsIfAny($"What {subject.Expression} holds and {expectedExpression} lacks", difference.Extra)}
          {subject.ExpressionValue()}
          {subject.ExpressionValue(expectedExpression, expectedElements)}
          """.RemoveLinesWhere(it => it == AssertionContext.RemoveLine);

      string ElementsIfAny(string description, IReadOnlyList<TElement> elements) =>
         elements.Count == 0 ? AssertionContext.RemoveLine : subject.ExpressionValue(description, elements);
   }
}
