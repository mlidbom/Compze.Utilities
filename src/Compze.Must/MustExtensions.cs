using System.Runtime.CompilerServices;
using Compze.Must._private.Serialization.Rules;
// ReSharper disable InconsistentNaming

namespace Compze.Must;

/// <summary>
/// Entry point for assertions: the <see cref="Must{T}(T, string)"/> extension that begins a chain over any value,<br/>
/// and <see cref="Must{T}(T, Func{T, bool}, Func{T, string}, string, string)"/>, which begins one by checking a predicate.
/// </summary>
public static class MustExtensions
{
   /// <summary>
   /// Begins an assertion chain over <paramref name="subject"/>, e.g. <c>subject.Must().Be(expected)</c>.<br/>
   /// For a check that no Compze.Must assertion makes, pass the predicate to <see cref="Must{T}(T, Func{T, bool}, Func{T, string}, string, string)"/>,<br/>
   /// such as <c>subject.Must(it => !it.Contains(item))</c>: it takes any predicate, and its failure shows the predicate and the value.
   /// </summary>
   public static IAssertionContext<T> Must<T>(this T subject, [CallerArgumentExpression(nameof(subject))] string expression = null!) =>
      new AssertionContext<T>(subject, expression, MustSerialization.Rules);

   /// <summary>
   /// Asserts that <paramref name="subject"/> satisfies <paramref name="predicate"/>, and begins an assertion chain over it, e.g.<br/>
   /// <c>items.Must(it => !it.Contains(item))</c>. It takes any predicate, so it makes any check that no Compze.Must assertion makes,<br/>
   /// and its failure shows the code as written, <paramref name="failureMessage"/>'s message if one is given, and the value.
   /// </summary>
   /// <remarks>
   /// It is the check <see cref="SatisfyAssertions.Satisfy{T}(IAssertionContext{T}, Func{T, bool}, Func{T, string}, string)"/> makes, in the form that starts a chain:<br/>
   /// <c>subject.Must(predicate)</c> is <c>subject.Must().Satisfy(predicate)</c>, and a lazy sequence is enumerated once, into an array, as there.<br/>
   /// <see cref="SatisfyAssertions.Satisfy{T}(IAssertionContext{T}, Func{T, bool}, Func{T, string}, string)"/> makes it in the middle of a chain, such as after<br/>
   /// <see cref="NullabilityAssertions.NotBeNull{TValue}(IAssertionContext{TValue?})"/>, and after <see cref="Must{T}(T, Func{ISerializationConfig{T}, ISerializationConfig{T}}, string)"/>.
   /// </remarks>
   /// <param name="subject">The value to assert on.</param>
   /// <param name="predicate">The check: what the value must satisfy.</param>
   /// <param name="failureMessage">A message of your own, made from the value, that the failure shows above the value.</param>
   /// <param name="expression">The source text of <paramref name="subject"/>, captured by the compiler.</param>
   /// <param name="predicateExpression">The source text of <paramref name="predicate"/>, captured by the compiler.</param>
   public static IAssertionContext<T> Must<T>(this T subject,
                                              Func<T, bool> predicate,
                                              Func<T, string>? failureMessage = null,
                                              [CallerArgumentExpression(nameof(subject))] string expression = null!,
                                              [CallerArgumentExpression(nameof(predicate))] string predicateExpression = null!)
   {
      var context = subject.Must(expression);
      return context.SatisfyWrittenAs(context.AssertionCodeOfMustChecking(predicateExpression), predicate, failureMessage);
   }

   /// <summary>
   /// Begins an assertion chain over <paramref name="subject"/> that serializes values by rules of its own, for its failure messages
   /// and for <see cref="DeepEqualAssertions"/>' comparisons, e.g.
   /// <c>subject.Must(serialization: it => it.ExcludeMember(subject => subject.Id)).DeepEqual(expected)</c>.<br/>
   /// These rules take precedence over the global ones of <see cref="MustSerialization"/>.<br/>
   /// For a check that no Compze.Must assertion makes, use <see cref="SatisfyAssertions.Satisfy{T}(IAssertionContext{T}, Func{T, bool}, Func{T, string}, string)"/>,<br/>
   /// such as <c>subject.Must(serialization: it => it.ExcludeType&lt;ILogger&gt;()).Satisfy(it => !it.Contains(item))</c>: it takes any predicate, and its failure shows the predicate and the value.
   /// </summary>
   /// <param name="subject">The value to assert on.</param>
   /// <param name="serialization">Configures the chain's own serialization rules.</param>
   /// <param name="expression">The source text of <paramref name="subject"/>, captured by the compiler.</param>
   public static IAssertionContext<T> Must<T>(this T subject,
                                              Func<ISerializationConfig<T>, ISerializationConfig<T>> serialization,
                                              [CallerArgumentExpression(nameof(subject))] string expression = null!) =>
      new AssertionContext<T>(subject, expression, SerializationConfig<T>.RulesFrom(serialization).TakingPrecedenceOver(MustSerialization.Rules));
}
