using System.Reflection;

namespace Compze.Must._private;

/// <summary>
/// The comparison operators that <typeparamref name="T"/> declares, each null when it declares none: the equality assertions<br/>
/// check that each agrees with Equals. Only operators that return <see cref="bool"/> count, not SqlBoolean and the like.
/// </summary>
/// <remarks>Taken from Compze.Internals.SystemCE's Type&lt;T&gt;.Operators, which stays in Compze.</remarks>
sealed class ComparisonOperatorsOf<T>
{
   internal static readonly ComparisonOperatorsOf<T> Instance = new();
   ComparisonOperatorsOf() {}

   internal Func<T, T, bool>? Equality { get; } = BooleanOperatorNamed("op_Equality");
   internal Func<T, T, bool>? InEquality { get; } = BooleanOperatorNamed("op_Inequality");
   internal Func<T, T, bool>? LessThan { get; } = BooleanOperatorNamed("op_LessThan");
   internal Func<T, T, bool>? GreaterThan { get; } = BooleanOperatorNamed("op_GreaterThan");
   internal Func<T, T, bool>? LessThanOrEqual { get; } = BooleanOperatorNamed("op_LessThanOrEqual");
   internal Func<T, T, bool>? GreaterThanOrEqual { get; } = BooleanOperatorNamed("op_GreaterThanOrEqual");

   static Func<T, T, bool>? BooleanOperatorNamed(string operatorName) =>
      typeof(T).GetMethod(operatorName, BindingFlags.Public | BindingFlags.Static, null, [typeof(T), typeof(T)], null) is { } method
   && method.ReturnType == typeof(bool)
         ? (left, right) => (bool)method.Invoke(null, [left, right])!
         : null;
}
