using System.Collections.Concurrent;
using System.Collections.Immutable;
using Compze.CodePolicies.Analyzers.NamespaceVisibility._private;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Compze.CodePolicies.Analyzers.NamespaceVisibility;

///<summary>Warns of each assembly that grants its internals to test code whose name doesn't say that it tests internals.</summary>
///<remarks>
/// Warns of the grant, whether or not the tests use it: it invites tests of internals. The warning is given in the test code's build, as<br/>
/// only that knows that it is test code, and at the start of its first file, as <c>.editorconfig</c> applies to warnings in files alone.
///</remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InternalsVisibleToAnalyzer : DiagnosticAnalyzer
{
   ///<inheritdoc/>
   public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [NamespaceVisibilityRules.InternalsVisibleToOrdinaryTestCode];

   ///<inheritdoc/>
   public override void Initialize(AnalysisContext context)
   {
      context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
      context.EnableConcurrentExecution();
      context.RegisterCompilationStartAction(start =>
      {
         var csproj = new AnalyzedCsproj(start.Compilation, start.Options);
         if(csproj.IsFileBasedProgram || !csproj.IsOrdinaryTestCode) return;

         var handwrittenFiles = new ConcurrentBag<SyntaxTree>();
         start.RegisterSyntaxTreeAction(file => handwrittenFiles.Add(file.Tree)); //Roslyn passes it no generated files, unlike Compilation.SyntaxTrees
         start.RegisterCompilationEndAction(end => ReportGrants(end, FindStartOfFirstFile(handwrittenFiles)));
      });
   }

   static Location? FindStartOfFirstFile(IEnumerable<SyntaxTree> files) =>
      files.OrderBy(it => it.FilePath, StringComparer.Ordinal).Select(it => Location.Create(it, new TextSpan(0, 0))).FirstOrDefault();

   static void ReportGrants(CompilationAnalysisContext context, Location? location)
   {
      foreach(var grantor in FindGrantors(context.Compilation))
         context.ReportDiagnostic(Diagnostic.Create(NamespaceVisibilityRules.InternalsVisibleToOrdinaryTestCode, location, grantor.Name, context.Compilation.Assembly.Name));
   }

   ///<summary>The assemblies that grant their internals to the one that <paramref name="compilation"/> compiles.</summary>
   static IEnumerable<IAssemblySymbol> FindGrantors(Compilation compilation) =>
      compilation.SourceModule.ReferencedAssemblySymbols.Where(it => it.GivesAccessTo(compilation.Assembly));
}
