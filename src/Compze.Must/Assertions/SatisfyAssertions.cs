using System.Runtime.CompilerServices;
using Compze.Must._private;

// ReSharper disable InconsistentNaming

namespace Compze.Must;

/// <summary>The universal predicate assertion: <see cref="Satisfy{T}(IAssertionContext{T}, System.Func{T, bool}, System.Func{T, string}, string)"/> checks any predicate and, on failure, renders the predicate expression together with the serialized state of the value.</summary>
/// <remarks>
/// It enumerates a lazy sequence once, into an array, as the collection assertions do, where the array can stand for the value: where the<br/>
/// value is declared as an <see cref="IEnumerable{T}"/> of its elements, or as <see cref="object"/>. The predicate, the failure message,<br/>
/// the assertions chained after it and the returned context's <see cref="IAssertionContext{T}.Actual"/> all use that array, so a failure<br/>
/// shows the elements the predicate checked. A lazy sequence declared as a type no array is, such as its own class or an<br/>
/// <see cref="IOrderedEnumerable{TElement}"/>, is given to the predicate as it is, and the failure message enumerates it again.
/// </remarks>
public static class SatisfyAssertions
{
   /// <summary>Asserts that the value satisfies <paramref name="predicate"/>.</summary>
   public static IAssertionContext Satisfy(this IAssertionContext context,
                                           Func<object, bool> predicate,
                                           Func<object, string>? failureMessage = null,
                                           [CallerArgumentExpression(nameof(predicate))] string predicateExpression = null!) => context.Cast<object>().Satisfy(predicate, failureMessage: failureMessage, predicateExpression: predicateExpression);

   /// <summary>Asserts that the value satisfies <paramref name="predicate"/>, with an optional custom <paramref name="failureMessage"/>.</summary>
   public static IAssertionContext<T> Satisfy<T>(this IAssertionContext<T> context,
                                                 Func<T, bool> predicate,
                                                 Func<T, string>? failureMessage = null,
                                                 [CallerArgumentExpression(nameof(predicate))] string predicateExpression = null!)
   {
      var subject = context.WithItsSubjectMaterializedWhereAnArrayCanStandForIt();
      if(!predicate(subject.Actual))
      {
         var message = $"""
                        {subject.FailingAssertionHeading(nameof(Satisfy), predicateExpression)}
                        {CustomFailureMessage()}
                        {subject.ExpressionValue()}
                        """.RemoveLinesWhere(it => it == AssertionContext.RemoveLine);

         throw new AssertionFailedException(message);

         string CustomFailureMessage() =>
            failureMessage != null
               ? $"""
                  {failureMessage(subject.Actual)}
                  {AssertionContext.Separator}
                  """
               : AssertionContext.RemoveLine;
      }

      return subject;
   }
}
