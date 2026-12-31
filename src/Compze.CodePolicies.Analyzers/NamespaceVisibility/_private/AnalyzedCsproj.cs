using Compze.CodePolicies.Analyzers._private.MicrosoftBX.CodeAnalysisBX.DiagnosticsBX;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Compze.CodePolicies.Analyzers.NamespaceVisibility._private;

///<summary>The csproj whose code the analyzers analyze: whether it is test code, and whether it is there to test internals.</summary>
sealed class AnalyzedCsproj
{
   const string IsTestCodeProperty = "CompzeIsTestCode";
   const string IsTestProjectProperty = "IsTestProject";

   readonly string _assemblyName;
   readonly AnalyzerConfigOptions _options;

   internal AnalyzedCsproj(Compilation compilation, AnalyzerOptions options)
   {
      _assemblyName = compilation.Assembly.Name;
      _options = options.AnalyzerConfigOptionsProvider.GlobalOptions;
   }

   ///<summary>Whether only tests use the csproj's code, which then has no consumers that its namespaces could tell anything.</summary>
   internal bool IsTestCode => _options.FindBooleanBuildProperty(IsTestCodeProperty) ?? _options.FindBooleanBuildProperty(IsTestProjectProperty) ?? false;

   ///<summary>Whether the csproj is test code whose name says that it tests internals.</summary>
   internal bool IsTestCodeOfInternals => IsTestCode && IsNamedForInternals;

   ///<summary>Whether the csproj is test code whose name doesn't say that it tests internals.</summary>
   internal bool IsOrdinaryTestCode => IsTestCode && !IsNamedForInternals;

   bool IsNamedForInternals => _assemblyName.EndsWith("InternalSpecifications", StringComparison.Ordinal) || _assemblyName.EndsWith(".Internals", StringComparison.Ordinal);
}
