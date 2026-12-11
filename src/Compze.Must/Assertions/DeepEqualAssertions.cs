using System.Runtime.CompilerServices;
using Compze.Must._private.Serialization;

// ReSharper disable InconsistentNaming
namespace Compze.Must;

/// <summary>
/// Deep structural-equality assertions that compare two values by serializing both and diffing the results.<br/>
/// For a check that no Compze.Must assertion makes, pass the predicate to <see cref="MustExtensions.Must{T}(T, Func{T, bool}, Func{T, string}, string, string)"/>,<br/>
/// such as <c>items.Must(it => !it.Contains(item))</c>, or, in the middle of a chain, to <see cref="SatisfyAssertions.Satisfy{T}(IAssertionContext{T}, Func{T, bool}, Func{T, string}, string)"/>:<br/>
/// either takes any predicate, and its failure shows the predicate and the value.
/// </summary>
/// <remarks>
/// The method decides which members are compared: all of them, internal and public ones, or public ones. The Must call's
/// <see cref="ISerializationConfig{TValue}"/>, and the global rules of <see cref="MustSerialization"/>, decide what is
/// left out or written differently.<br/>
/// Each value is serialized once, and a failure shows the JSON that was compared: the diff, and each value below it. So a value that<br/>
/// reads differently each time, such as a lazy sequence whose elements differ from one enumeration to the next, shows what was compared,<br/>
/// and a failure of <see cref="DeepEqualPublic{TValue}"/> shows the public members it compared, as one of <see cref="DeepEqualInternal{TValue}"/><br/>
/// shows the internal and public ones.<br/>
/// When either value cannot be serialized, the assertion fails, saying why, instead of comparing what could be serialized.<br/>
/// So it does when a value's JSON grows longer than 10,000,000 characters, as a graph whose objects are shared by many others can,<br/>
/// since Must writes an object by every path that leads to it.
/// </remarks>
public static class DeepEqualAssertions
{
   /// <summary>Asserts deep structural equality with <paramref name="expected"/>, comparing all members (public, internal, and private). Equivalent to <see cref="DeepEqualPrivate{TValue}"/>.</summary>
   public static IAssertionContext<TValue> DeepEqual<TValue>(this IAssertionContext<TValue> context,
                                                             TValue expected,
                                                             [CallerArgumentExpression(nameof(expected))] string expectedExpression = null!) =>
      DeepEqualCore(context, expected, expectedExpression, MemberVisibility.AllMembers, nameof(DeepEqual));

   /// <summary>Asserts deep structural equality with <paramref name="expected"/>, comparing all members including private ones.</summary>
   public static IAssertionContext<TValue> DeepEqualPrivate<TValue>(this IAssertionContext<TValue> context,
                                                                    TValue expected,
                                                                    [CallerArgumentExpression(nameof(expected))] string expectedExpression = null!) =>
      DeepEqualCore(context, expected, expectedExpression, MemberVisibility.AllMembers, nameof(DeepEqualPrivate));

   /// <summary>Asserts deep structural equality with <paramref name="expected"/>, comparing internal and public members.</summary>
   public static IAssertionContext<TValue> DeepEqualInternal<TValue>(this IAssertionContext<TValue> context,
                                                                     TValue expected,
                                                                     [CallerArgumentExpression(nameof(expected))] string expectedExpression = null!)
      => DeepEqualCore(context, expected, expectedExpression, MemberVisibility.InternalAndPublicMembers, nameof(DeepEqualInternal));

   /// <summary>Asserts deep structural equality with <paramref name="expected"/>, comparing only public members.</summary>
   public static IAssertionContext<TValue> DeepEqualPublic<TValue>(this IAssertionContext<TValue> context,
                                                                   TValue expected,
                                                                   [CallerArgumentExpression(nameof(expected))] string expectedExpression = null!)
      => DeepEqualCore(context, expected, expectedExpression, MemberVisibility.PublicMembers, nameof(DeepEqualPublic));

   static IAssertionContext<TValue> DeepEqualCore<TValue>(IAssertionContext<TValue> context,
                                                          TValue expected,
                                                          string expectedExpression,
                                                          MemberVisibility visibility,
                                                          string assertion)
   {
      var actual = ValueReading.ForAComparison(context.Actual, visibility, context.SerializationRules);
      var expectedReading = ValueReading.ForAComparison(expected, visibility, context.SerializationRules);

      if(!actual.Serialized.Succeeded || !expectedReading.Serialized.Succeeded)
      {
         throw new AssertionFailedException($"""
                                             {context.FailingAssertionHeading(assertion, [new ExpressionValue(expectedExpression, expected)])}
                                             {assertion} could not compare the values, because Must could not serialize them both.
                                             {AssertionContext.Separator}
                                             {context.WhyItCouldNotBeSerialized(context.Expression, actual.Serialized)}
                                             {context.WhyItCouldNotBeSerialized(expectedExpression, expectedReading.Serialized)}
                                             """.RemoveLinesWhere(it => it == AssertionContext.RemoveLine));
      }

      return context.RunAssertion(_ => actual.Serialized.Json == expectedReading.Serialized.Json,
                                  messageOverride: _ =>
                                     $"""
                                      {context.FailingAssertionHeading(assertion, [new ExpressionValue(expectedExpression, expected)])}
                                      {context.Diff(expectedReading, actual)}
                                      {context.ExpressionValue(context.Expression, actual)}
                                      {context.ExpressionValue(expectedExpression, expectedReading)}
                                      """);
   }
}
