using Microsoft.CodeAnalysis.Diagnostics;

namespace Compze.CodePolicies.Analyzers._private.MicrosoftBX.CodeAnalysisBX.DiagnosticsBX;

static class AnalyzerConfigOptionsBX
{
   extension(AnalyzerConfigOptions @this)
   {
      ///<summary>The value of the MSBuild property <paramref name="name"/>, or null when it is neither <c>true</c> nor <c>false</c>, such as when it<br/>
      /// isn't set. The compiler gets only the properties that a <c>CompilerVisibleProperty</c> item names.</summary>
      internal bool? FindBooleanBuildProperty(string name) =>
         @this.TryGetValue($"build_property.{name}", out var text) && bool.TryParse(text, out var value) ? value : null;
   }
}
