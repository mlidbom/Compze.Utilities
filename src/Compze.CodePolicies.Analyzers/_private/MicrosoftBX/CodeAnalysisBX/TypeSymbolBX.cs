using Microsoft.CodeAnalysis;

namespace Compze.CodePolicies.Analyzers._private.MicrosoftBX.CodeAnalysisBX;

static class TypeSymbolBX
{
   extension(ITypeSymbol @this)
   {
      ///<summary>Each named type that the type consists of: itself, or the type of an array's elements or of what a pointer points at, and the type<br/>
      /// arguments, at any depth.</summary>
      internal IEnumerable<INamedTypeSymbol> NamedTypes => @this switch
      {
         INamedTypeSymbol named     => [named, ..named.TypeArguments.SelectMany(it => it.NamedTypes)],
         IArrayTypeSymbol array     => array.ElementType.NamedTypes,
         IPointerTypeSymbol pointer => pointer.PointedAtType.NamedTypes,
         _                          => []
      };
   }
}
