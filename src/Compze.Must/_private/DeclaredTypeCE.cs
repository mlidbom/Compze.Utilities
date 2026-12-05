namespace Compze.Must._private;

/// <summary>
/// The type a value is declared as, rather than its runtime type, and what that type declares: the equality assertions read<br/>
/// its comparison operators, as <c>it.DeclaredType().Operators.Equality</c>, which their failure messages show. Taken from<br/>
/// Compze.Internals.SystemCE, which stays in Compze.
/// </summary>
static class DeclaredTypeCE
{
   extension<T>(T @this)
   {
      internal DeclaredTypeOf<T> DeclaredType() => DeclaredTypeOf<T>.Instance;
   }
}
