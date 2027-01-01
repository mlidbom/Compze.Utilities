namespace Compze.Must;
// ReSharper disable InconsistentNaming
/// <summary>
/// Assertions about the runtime type of the value. A <see langword="null"/> value fails each of them, so each returns a non-nullable context.<br/>
/// For a check that no Compze.Must assertion makes, pass the predicate to <see cref="MustExtensions.Must{T}(T, Func{T, bool}, Func{T, string}, string, string)"/>,<br/>
/// such as <c>items.Must(it => !it.Contains(item))</c>, or, in the middle of a chain, to <see cref="SatisfyAssertions.Satisfy{T}(IAssertionContext{T}, Func{T, bool}, Func{T, string}, string)"/>:<br/>
/// either takes any predicate, and its failure shows the predicate and the value.
/// </summary>
public static class TypeAssertions
{
   /// <summary>Asserts that the value's runtime type is exactly <typeparamref name="TExpected"/>, narrowing the context to it.</summary>
   public static IAssertionContext<TExpected> BeExactType<TExpected>(this IAssertionContext context) =>
      context.Cast<object?>()
             .RunAssertionRequiringValue(it => it.GetType() == typeof(TExpected), caller: CallName.For<TExpected>())
             .Cast<TExpected>();

   /// <summary>Asserts that the value is assignable to <typeparamref name="TExpected"/>, narrowing the context to it.</summary>
   public static IAssertionContext<TExpected> BeAssignableTo<TExpected>(this IAssertionContext context) =>
      context.Cast<object?>()
             .RunAssertionRequiringValue(it => it.GetType().IsAssignableTo(typeof(TExpected)), caller: CallName.For<TExpected>())
             .Cast<TExpected>();
}
