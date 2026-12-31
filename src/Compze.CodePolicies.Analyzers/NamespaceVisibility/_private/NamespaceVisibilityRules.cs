using Microsoft.CodeAnalysis;

namespace Compze.CodePolicies.Analyzers.NamespaceVisibility._private;

///<summary>The rules of the policy that a namespace says whether its types are for the consumers of their assembly.</summary>
static class NamespaceVisibilityRules
{
   const string Category = "NamespaceVisibility";
   const string HelpLink = "https://github.com/mlidbom/Compze.Utilities/blob/main/src/Compze.CodePolicies.Analyzers/README.md#the-checks";

   ///<summary>Message arguments: the type, and its namespace.</summary>
   internal static readonly DiagnosticDescriptor PublicTypeInNonPublicNamespace = new(
      "CompzeCodePolicies0001",
      "A public type is in an _internal or _private namespace",
      "'{0}' is public, but its namespace '{1}' says that it isn't for the consumers of its assembly: make it internal, or move it to a namespace without an '_internal' or '_private' section",
      Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, helpLinkUri: HelpLink);

   ///<summary>Message arguments: the type.</summary>
   internal static readonly DiagnosticDescriptor InternalTypeInPublicNamespace = new(
      "CompzeCodePolicies0002",
      "An internal type is outside _internal and _private namespaces",
      "'{0}' is internal, but its namespace doesn't say so: move it to a '_private' namespace, or to an '_internal' one if another assembly uses it",
      Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, helpLinkUri: HelpLink);

   ///<summary>Message arguments: the type, and the assembly that declares it.</summary>
   internal static readonly DiagnosticDescriptor PrivateTypeOfAnotherAssembly = new(
      "CompzeCodePolicies0003",
      "A type in a _private namespace of another assembly is used",
      "'{0}' is in a '_private' namespace, so only its own assembly, '{1}', may use it: use something else, or move it to an '_internal' namespace if the assemblies are to share it",
      Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, helpLinkUri: HelpLink);

   ///<summary>Message arguments: the assembly that grants its internals, and the test code's assembly.</summary>
   internal static readonly DiagnosticDescriptor InternalsVisibleToOrdinaryTestCode = new(
      "CompzeCodePolicies0004",
      "Test code whose name doesn't say that it tests internals is granted them",
      "'{0}' grants its internals to '{1}', whose name doesn't say that it tests internals: test the public API there, and put tests of internals in a csproj whose name ends in 'InternalSpecifications' or '.Internals'",
      Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, helpLinkUri: HelpLink, customTags: WellKnownDiagnosticTags.CompilationEnd);
}
