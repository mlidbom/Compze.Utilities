namespace Compze.Must._private;

/// <summary>What the type <typeparamref name="T"/> declares, for the equality assertions.</summary>
sealed class DeclaredTypeOf<T>
{
   internal static readonly DeclaredTypeOf<T> Instance = new();
   DeclaredTypeOf() {}

   internal ComparisonOperatorsOf<T> Operators => ComparisonOperatorsOf<T>.Instance;
}
