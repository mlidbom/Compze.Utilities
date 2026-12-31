using System.Collections.Immutable;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace Compze.CodePolicies.Analyzers.Specifications.TestInfrastructure;

/// <summary>The analyzers in the assembly that the package Compze.CodePolicies.Analyzers contains, run as a compiler runs them.</summary>
static class PackagedAnalyzers
{
   /// <summary>The id of the warning a compiler gives where an analyzer throws, in place of what the analyzer would have reported.</summary>
   const string AnalyzerExceptionId = "AD0001";

   static readonly ImmutableArray<DiagnosticAnalyzer> All =
      new AnalyzerFileReference(Path.Combine(AppContext.BaseDirectory, "Compze.CodePolicies.Analyzers.dll"), new AssemblyLoader()).GetAnalyzers(LanguageNames.CSharp);

   /// <summary>What the analyzers report of <paramref name="compilation"/>, in no particular order.</summary>
   public static async Task<IReadOnlyCollection<Diagnostic>> AnalyzeAsync(Compilation compilation, MSBuildProperties properties)
   {
      var diagnostics = await compilation.WithAnalyzers(All, new AnalyzerOptions([], properties)).GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken);
      diagnostics.Where(it => it.Id == AnalyzerExceptionId).Select(it => it.ToString()).Must().BeEmpty();
      return diagnostics;
   }

   /// <summary>Loads the analyzers' assembly into this process, as a compiler loads it into its own.</summary>
   sealed class AssemblyLoader : IAnalyzerAssemblyLoader
   {
      public void AddDependencyLocation(string fullPath) {}
      public Assembly LoadFromPath(string fullPath) => Assembly.LoadFrom(fullPath);
   }
}
