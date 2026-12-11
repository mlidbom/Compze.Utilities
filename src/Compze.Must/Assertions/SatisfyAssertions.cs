using System.Runtime.CompilerServices;

// ReSharper disable InconsistentNaming

namespace Compze.Must;

/// <summary>
/// The universal predicate assertion: <see cref="Satisfy{T}(IAssertionContext{T}, System.Func{T, bool}, System.Func{T, string}, string)"/> checks any predicate and, on failure,<br/>
/// renders the predicate expression together with the serialized state of the value.<br/>
/// It is for the middle of a chain, such as after <see cref="NullabilityAssertions.NotBeNull{TValue}(IAssertionContext{TValue?})"/>.<br/>
/// At the start of one, <see cref="MustExtensions.Must{T}(T, System.Func{T, bool}, System.Func{T, string}, string, string)"/> makes the same check:<br/>
/// <c>items.Must(it => !it.Contains(item))</c>.
/// </summary>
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
                                                 [CallerArgumentExpression(nameof(predicate))] string predicateExpression = null!) =>
      context.SatisfyWrittenAs(context.AssertionCode(nameof(Satisfy), predicateExpression), predicate, failureMessage);

   /// <summary>
   /// The check <see cref="Satisfy{T}(IAssertionContext{T}, Func{T, bool}, Func{T, string}, string)"/> makes, for each form of it a consumer can write. Its failure shows<br/>
   /// <paramref name="assertionAsWritten"/>, the code of the form the consumer wrote, such as <c>items.Must().Satisfy(it => it.Any())</c> or <c>items.Must(it => it.Any())</c>.
   /// </summary>
   internal static IAssertionContext<T> SatisfyWrittenAs<T>(this IAssertionContext<T> context,
                                                            string assertionAsWritten,
                                                            Func<T, bool> predicate,
                                                            Func<T, string>? failureMessage)
   {
      var subject = context.WithItsSubjectMaterializedWhereAnArrayCanStandForIt();
      if(!predicate(subject.Actual))
      {
         var message = $"""
                        {AssertionContextWriter.FailingAssertionHeadingShowing(assertionAsWritten)}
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
