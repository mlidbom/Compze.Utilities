using Microsoft.CodeAnalysis;

namespace Compze.CodePolicies.Analyzers.NamespaceVisibility._private;

static class NamespaceSymbolBX
{
   internal const string PrivateSection = "_private";
   const string InternalSection = "_internal";

   extension(INamespaceSymbol @this)
   {
      ///<summary>Whether the namespace says that its types aren't for the consumers of their assembly.</summary>
      internal bool IsNonPublic => @this.Sections.Any(it => it is InternalSection or PrivateSection);

      ///<summary>Whether the namespace says that only its own assembly may use its types.</summary>
      internal bool IsPrivate => @this.Sections.Contains(PrivateSection);

      ///<summary>Whether the namespace is <c>System</c> or below it.</summary>
      internal bool IsSystem => @this.Sections.LastOrDefault() == nameof(System);

      ///<summary>The names in the namespace's full name, the innermost first.</summary>
      IEnumerable<string> Sections
      {
         get
         {
            for(var current = @this; !current.IsGlobalNamespace; current = current.ContainingNamespace)
               yield return current.Name;
         }
      }
   }
}
