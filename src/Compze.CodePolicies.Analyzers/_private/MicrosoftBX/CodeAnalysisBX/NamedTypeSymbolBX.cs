using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Compze.CodePolicies.Analyzers._private.MicrosoftBX.CodeAnalysisBX;

static class NamedTypeSymbolBX
{
   extension(INamedTypeSymbol @this)
   {
      internal bool IsNested => @this.ContainingType is not null;

      internal bool IsPublic => @this.DeclaredAccessibility == Accessibility.Public;

      ///<summary>Whether the type is the class that the compiler declares for a program's top-level statements.</summary>
      internal bool HasTopLevelStatements => !@this.GetMembers(WellKnownMemberNames.TopLevelStatementsEntryPointMethodName).IsEmpty;

      ///<summary>Where the type's code says <c>public</c>. A part of a partial type that doesn't say it is public only through another part.</summary>
      internal IEnumerable<Location> GetPublicDeclarations(CancellationToken cancellationToken) => @this.Locations.Where(it => IsDeclaredPublicAt(it, cancellationToken));
   }

   static bool IsDeclaredPublicAt(Location location, CancellationToken cancellationToken) =>
      location.SourceTree?.GetRoot(cancellationToken).FindNode(location.SourceSpan) is MemberDeclarationSyntax declaration && declaration.Modifiers.Any(SyntaxKind.PublicKeyword);
}
