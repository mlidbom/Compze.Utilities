using Microsoft.CodeAnalysis;

namespace Compze.CodePolicies.Analyzers.NamespaceVisibility._private;

///<summary>A symbol that code names, and the types that naming it uses, as the compiled assembly refers to them.</summary>
sealed class UsedSymbol
{
   readonly ISymbol? _symbol;

   internal UsedSymbol(ISymbol? symbol) => _symbol = symbol;

   ///<summary>The definition of each type that is used: the named type itself; or, of a member, the type that declares it and the types in<br/>
   /// its signature, type arguments among them, which code can use without naming them. A named type's own type arguments have names of<br/>
   /// their own.</summary>
   internal IEnumerable<INamedTypeSymbol> Types => (_symbol is INamedTypeSymbol type ? [type] : TypesInSignature.SelectMany(GetNamedTypes)).Select(it => it.OriginalDefinition);

   IEnumerable<ITypeSymbol?> TypesInSignature => _symbol switch
   {
      IMethodSymbol usedMethod     => [usedMethod.ContainingType, usedMethod.ReturnType, ..usedMethod.TypeArguments, ..usedMethod.Parameters.Select(it => it.Type)],
      IPropertySymbol usedProperty => [usedProperty.ContainingType, usedProperty.Type, ..usedProperty.Parameters.Select(it => it.Type)],
      IFieldSymbol usedField       => [usedField.ContainingType, usedField.Type],
      IEventSymbol usedEvent       => [usedEvent.ContainingType, usedEvent.Type],
      _                            => []
   };

   static IEnumerable<INamedTypeSymbol> GetNamedTypes(ITypeSymbol? type) => type switch
   {
      INamedTypeSymbol named     => [named, ..named.TypeArguments.SelectMany(GetNamedTypes)],
      IArrayTypeSymbol array     => GetNamedTypes(array.ElementType),
      IPointerTypeSymbol pointer => GetNamedTypes(pointer.PointedAtType),
      _                          => []
   };
}
