using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Compze.CodePolicies.Analyzers.Specifications.TestInfrastructure;

/// <summary>The MSBuild properties of a csproj, as the .NET SDK passes them to the compiler.</summary>
sealed class MSBuildProperties : AnalyzerConfigOptionsProvider
{
   public MSBuildProperties(IReadOnlyDictionary<string, string> properties) => GlobalOptions = new Options(properties);

   public override AnalyzerConfigOptions GlobalOptions { get; }
   public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => new Options(ImmutableDictionary<string, string>.Empty);
   public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => new Options(ImmutableDictionary<string, string>.Empty);

   sealed class Options : AnalyzerConfigOptions
   {
      readonly IReadOnlyDictionary<string, string> _properties;

      public Options(IReadOnlyDictionary<string, string> properties) => _properties = properties;

      public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value) =>
         _properties.TryGetValue(key.Replace("build_property.", "", StringComparison.Ordinal), out value);
   }
}
