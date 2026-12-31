using Compze.CodePolicies.Analyzers._private.MicrosoftBX.CodeAnalysisBX;
using Microsoft.CodeAnalysis;

namespace Compze.CodePolicies.Analyzers.NamespaceVisibility._private;

///<summary>What the sections of a namespace say about who may use its types.</summary>
static class NamespaceVisibilityExtensions
{
   const string PrivateSection = "_private";
   const string InternalSection = "_internal";

   extension(INamespaceSymbol @this)
   {
      ///<summary>Whether the namespace says that its types aren't for the consumers of their assembly.</summary>
      internal bool IsNonPublic => @this.Sections.Any(it => it is InternalSection or PrivateSection);

      ///<summary>Whether the namespace says that only its own assembly may use its types.</summary>
      internal bool IsPrivate => @this.Sections.Contains(PrivateSection);
   }

   extension(IAssemblySymbol @this)
   {
      ///<summary>Whether the assembly has a namespace with a <c>_private</c> section.</summary>
      internal bool HasPrivateNamespace => @this.NamespaceNames.Contains(PrivateSection);
   }
}
