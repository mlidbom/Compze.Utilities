using System.Collections.Immutable;
using Compze.CodePolicies.Analyzers._private.MicrosoftBX.CodeAnalysisBX;
using Compze.CodePolicies.Analyzers.NamespaceVisibility._private;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Compze.CodePolicies.Analyzers.NamespaceVisibility;

///<summary>Warns of each type whose accessibility and namespace disagree on whether it is for the consumers of its assembly.</summary>
///<remarks>Only top-level types: a nested type is found through the type that contains it. Test code has no consumers, so its types may be<br/>
/// anywhere.</remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TypePlacementAnalyzer : DiagnosticAnalyzer
{
   ///<inheritdoc/>
   public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
      [NamespaceVisibilityRules.PublicTypeInNonPublicNamespace, NamespaceVisibilityRules.InternalTypeInPublicNamespace];

   ///<inheritdoc/>
   public override void Initialize(AnalysisContext context)
   {
      context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
      context.EnableConcurrentExecution();
      context.RegisterCompilationStartAction(start =>
      {
         var csproj = new AnalyzedCsproj(start.Compilation, start.Options);
         if(!csproj.IsFileBasedProgram && !csproj.IsTestCode)
            start.RegisterSymbolAction(AnalyzeType, SymbolKind.NamedType);
      });
   }

   static void AnalyzeType(SymbolAnalysisContext context)
   {
      var type = (INamedTypeSymbol)context.Symbol;
      if(type.IsNested) return;

      if(IsPublicInNonPublicNamespace())
         ReportPublicTypeInNonPublicNamespace(context, type);
      else if(IsInternalInPublicNamespace() && CanMove(type))
         ReportInternalTypeInPublicNamespace(context, type);

      bool IsPublicInNonPublicNamespace() => type.IsPublic && type.ContainingNamespace.IsNonPublic;
      bool IsInternalInPublicNamespace() => !type.IsPublic && !type.ContainingNamespace.IsNonPublic;
   }

   ///<summary>Whether <paramref name="type"/> could be in another namespace. The compiler finds a polyfill of one of its own types only in<br/>
   /// that type's namespace, below <c>System</c>, and declares the class of top-level statements in the global namespace.</summary>
   static bool CanMove(INamedTypeSymbol type) => !type.ContainingNamespace.IsSystem && !type.HasTopLevelStatements;

   ///<summary>Reports <paramref name="type"/> where its code says <c>public</c>. A part of a partial type that doesn't say it, such as the<br/>
   /// code beside a Razor component, is public only through generated code, which can't be changed.</summary>
   static void ReportPublicTypeInNonPublicNamespace(SymbolAnalysisContext context, INamedTypeSymbol type)
   {
      foreach(var declaration in type.GetPublicDeclarations(context.CancellationToken))
         context.ReportDiagnostic(Diagnostic.Create(NamespaceVisibilityRules.PublicTypeInNonPublicNamespace, declaration, type, type.ContainingNamespace));
   }

   static void ReportInternalTypeInPublicNamespace(SymbolAnalysisContext context, INamedTypeSymbol type)
   {
      foreach(var declaration in type.Locations)
         context.ReportDiagnostic(Diagnostic.Create(NamespaceVisibilityRules.InternalTypeInPublicNamespace, declaration, type));
   }
}
