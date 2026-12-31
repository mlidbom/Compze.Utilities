using Microsoft.CodeAnalysis;

namespace Compze.CodePolicies.Analyzers._private.MicrosoftBX.CodeAnalysisBX;

static class NamespaceSymbolBX
{
   extension(INamespaceSymbol @this)
   {
      ///<summary>Whether the namespace is <c>System</c> or below it.</summary>
      internal bool IsSystem => @this.Sections.LastOrDefault() == nameof(System);

      ///<summary>The names in the namespace's full name, the innermost first.</summary>
      internal IEnumerable<string> Sections
      {
         get
         {
            for(var current = @this; !current.IsGlobalNamespace; current = current.ContainingNamespace)
               yield return current.Name;
         }
      }
   }
}
