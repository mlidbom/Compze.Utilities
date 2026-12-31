using System.Collections.Immutable;
using Compze.CodePolicies.Analyzers.NamespaceVisibility._private;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Compze.CodePolicies.Analyzers.NamespaceVisibility;

///<summary>Warns of each type in a <c>_private</c> namespace of another assembly that a file uses, where the file first uses it.</summary>
///<remarks>
/// The compiler can't tell <c>_private</c> from <c>_internal</c>: an <c>InternalsVisibleTo</c> gives access to every internal type. Test code<br/>
/// that is there to test internals may use them all.
///</remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class PrivateTypeUsageAnalyzer : DiagnosticAnalyzer
{
   ///<inheritdoc/>
   public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = [NamespaceVisibilityRules.PrivateTypeOfAnotherAssembly];

   ///<inheritdoc/>
   public override void Initialize(AnalysisContext context)
   {
      context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
      context.EnableConcurrentExecution();
      context.RegisterCompilationStartAction(start =>
      {
         var csproj = new AnalyzedCsproj(start.Compilation, start.Options);
         if(!csproj.IsFileBasedProgram && !csproj.IsTestCodeOfInternals && ReferencesAssemblyWithPrivateNamespace(start.Compilation))
            start.RegisterSemanticModelAction(AnalyzeFile);
      });
   }

   static bool ReferencesAssemblyWithPrivateNamespace(Compilation compilation) => compilation.SourceModule.ReferencedAssemblySymbols.Any(it => it.HasPrivateNamespace);

   static void AnalyzeFile(SemanticModelAnalysisContext context)
   {
      var reportedTypes = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
      foreach(var name in FindNames(context))
      foreach(var type in FindPrivateTypesOfOtherAssemblies(context, name))
         if(reportedTypes.Add(type))
            ReportUse(context, name, type);
   }

   ///<summary>Every name in the file's code, in its order, except <c>var</c>: the expression that gives the variable its type names what it uses.</summary>
   static IEnumerable<SimpleNameSyntax> FindNames(SemanticModelAnalysisContext context) =>
      context.SemanticModel.SyntaxTree.GetRoot(context.CancellationToken).DescendantNodes().OfType<SimpleNameSyntax>().Where(it => !it.IsVar);

   ///<summary>Each type in a <c>_private</c> namespace of another assembly that <paramref name="name"/> uses.</summary>
   static IEnumerable<INamedTypeSymbol> FindPrivateTypesOfOtherAssemblies(SemanticModelAnalysisContext context, SimpleNameSyntax name) =>
      new UsedSymbol(context.SemanticModel.GetSymbolInfo(name, context.CancellationToken).Symbol).Types.Where(it => IsPrivateTypeOfAnotherAssembly(it, context.SemanticModel.Compilation));

   static bool IsPrivateTypeOfAnotherAssembly(INamedTypeSymbol type, Compilation compilation) =>
      type.ContainingNamespace is { IsPrivate: true } && !SymbolEqualityComparer.Default.Equals(type.ContainingAssembly, compilation.Assembly);

   static void ReportUse(SemanticModelAnalysisContext context, SimpleNameSyntax name, INamedTypeSymbol type) =>
      context.ReportDiagnostic(Diagnostic.Create(NamespaceVisibilityRules.PrivateTypeOfAnotherAssembly, name.Identifier.GetLocation(), type, type.ContainingAssembly.Name));
}
