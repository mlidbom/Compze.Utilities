using System.Collections.Concurrent;
using System.Reflection;

namespace Compze.Must._private;

/// <summary>
/// What Must asks of a <see cref="Type"/> to describe values and serialize them. Taken from Compze.Internals.SystemCE, Compze's
/// own conveniences, which stay in Compze, so that this package doesn't depend on it.
/// </summary>
static class TypeCE
{
   static readonly ConcurrentDictionary<Type, IReadOnlyList<Type>> GenericInterfacesByType = new();
   static readonly IReadOnlySet<Type> TypesWhoseToStringSaysNothing = new HashSet<Type> { typeof(object), typeof(ValueType), typeof(Enum) };

   extension(Type @this)
   {
      internal bool ImplementsGenericInterface(Type implementedGenericInterface) =>
         GenericInterfacesByType.GetOrAdd(@this, it => [..it.GetInterfaces().Where(implemented => implemented.IsGenericType)])
                                .Any(it => it.GetGenericTypeDefinition() == implementedGenericInterface);

      /// <summary>The type, then its base class, and so on up to <see cref="object"/>.</summary>
      internal IEnumerable<Type> ClassInheritanceChain()
      {
         for(var current = @this; current != null; current = current.BaseType)
            yield return current;
      }

      /// <summary>Whether the type's ToString is its own or a base class's that says more than its type's name.</summary>
      internal bool HasMeaningfulToStringOverride() =>
         !TypesWhoseToStringSaysNothing.Contains(@this.GetMethod(nameof(ToString), BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null)!.DeclaringType!);

      /// <summary>The type's full name as C# source would write it: <c>Namespace.Outer.Inner&lt;System.Int32&gt;</c>.</summary>
      internal string GetFullNameCompilable()
      {
         if(@this.IsGenericTypeDefinition)
         {
            var arity = @this.GetGenericArguments().Length;
            return @this.FullName!.ReplaceOrdinal("+", ".").ReplaceOrdinal($"`{arity}", $"<{new string(',', arity - 1)}>");
         }

         if(!@this.IsConstructedGenericType) return @this.FullName!.ReplaceOrdinal("+", ".");

         var typeArguments = @this.GenericTypeArguments;
         var genericTypeName = @this.GetGenericTypeDefinition().FullName!.ReplaceOrdinal("+", ".").ReplaceOrdinal($"`{typeArguments.Length}", "");
         return $"{genericTypeName}<{typeArguments.Select(type => type.GetFullNameCompilable()).Join(",")}>";
      }
   }
}
