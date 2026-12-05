namespace Compze.Must._private;

/// <summary>
/// Whether an enum value is one its type declares. Taken from Compze.Internals.SystemCE, which stays in Compze.
/// </summary>
static class EnumCE
{
   extension<TEnum>(TEnum @this) where TEnum : struct, Enum
   {
      internal bool IsValid() => DeclaredValues<TEnum>.All.Contains(@this);
   }

   static class DeclaredValues<TEnum> where TEnum : struct, Enum
   {
      internal static readonly IReadOnlySet<TEnum> All = Enum.GetValues<TEnum>().ToHashSet();
   }
}
