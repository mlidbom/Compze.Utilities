using System.Collections.Immutable;
using System.Globalization;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace Compze.CodePolicies.Analyzers.Specifications.TestInfrastructure;

/// <summary>
/// A csproj of someone who references Compze.CodePolicies.Analyzers: its files, compiled as its build compiles them, with the<br/>
/// analyzers that the package gives its compiler.
/// </summary>
sealed class AdoptersCsproj
{
   /// <summary>The id of the warning a compiler gives where an analyzer throws, in place of what the analyzer would have reported.</summary>
   const string AnalyzerThrewId = "AD0001";

   static readonly ImmutableArray<DiagnosticAnalyzer> Analyzers =
      [..new AnalyzerFileReference(Path.Combine(AppContext.BaseDirectory, "Compze.CodePolicies.Analyzers.dll"), new AnalyzerAssemblyLoader()).GetAnalyzers(LanguageNames.CSharp)];

   static readonly IReadOnlyList<MetadataReference> DotNetLibraries =
      [..((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
                                                                     .Where(it => Path.GetDirectoryName(it) == Path.GetDirectoryName(typeof(object).Assembly.Location))
                                                                     .Select(it => MetadataReference.CreateFromFile(it))];

   readonly string _name;

   public AdoptersCsproj(string name) => _name = name;

   /// <summary>The code of each of its files, by the file's name.</summary>
   public IReadOnlyDictionary<string, string> Files { get; init; } = ImmutableDictionary<string, string>.Empty;

   /// <summary>The code of its only file.</summary>
   public string Code { init => Files = new Dictionary<string, string> { ["Code.cs"] = value }; }

   /// <summary>The MSBuild properties it sets, among those that the package passes on to the compiler.</summary>
   public IReadOnlyDictionary<string, string> Properties { get; init; } = ImmutableDictionary<string, string>.Empty;

   public IReadOnlyList<AdoptersCsproj> References { get; init; } = [];

   public OutputKind OutputKind { get; init; } = OutputKind.DynamicallyLinkedLibrary;

   /// <summary>
   /// Each warning the analyzers give compiling it, in the order of the files and of the code: its id, and the code it is reported at, such<br/>
   /// as <c>CompzeCodePolicies0001 at Invoice</c>.
   /// </summary>
   public async Task<IReadOnlyList<string>> GetWarningsAsync() => [..(await GetDiagnosticsAsync()).Select(it => $"{it.Id} at {GetCodeAt(it)}")];

   /// <summary>The message of each warning the analyzers give compiling it.</summary>
   public async Task<IReadOnlyList<string>> GetWarningMessagesAsync() => [..(await GetDiagnosticsAsync()).Select(it => it.GetMessage(CultureInfo.InvariantCulture))];

   async Task<IReadOnlyList<Diagnostic>> GetDiagnosticsAsync()
   {
      var compilation = Compile();
      var options = new AnalyzerOptions([], new MSBuildProperties(Properties));
      var diagnostics = await compilation.WithAnalyzers(Analyzers, options).GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken);
      diagnostics.Where(it => it.Id == AnalyzerThrewId).Select(it => it.ToString()).Must().BeEmpty();
      return [..diagnostics.OrderBy(it => it.Location.SourceTree?.FilePath, StringComparer.Ordinal).ThenBy(it => it.Location.SourceSpan.Start)];
   }

   CSharpCompilation Compile()
   {
      var compilation = CSharpCompilation.Create(_name,
                                                 Files.Select(it => CSharpSyntaxTree.ParseText(it.Value, new CSharpParseOptions(LanguageVersion.Latest), it.Key, cancellationToken: TestContext.Current.CancellationToken)),
                                                 [..DotNetLibraries, ..References.Select(it => it.Compile().ToMetadataReference())],
                                                 new CSharpCompilationOptions(OutputKind, nullableContextOptions: NullableContextOptions.Enable));
      compilation.GetDiagnostics(TestContext.Current.CancellationToken).Where(it => it.Severity == DiagnosticSeverity.Error).Select(it => it.ToString()).Must().BeEmpty();
      return compilation;
   }

   static string GetCodeAt(Diagnostic warning) => warning.Location.SourceTree!.GetText(TestContext.Current.CancellationToken).ToString(warning.Location.SourceSpan);

   /// <summary>Loads the analyzers' assembly into this process, as a compiler loads it into its own.</summary>
   sealed class AnalyzerAssemblyLoader : IAnalyzerAssemblyLoader
   {
      public void AddDependencyLocation(string fullPath) {}
      public Assembly LoadFromPath(string fullPath) => Assembly.LoadFrom(fullPath);
   }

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

         public override bool TryGetValue(string key, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out string? value) =>
            _properties.TryGetValue(key.Replace("build_property.", "", StringComparison.Ordinal), out value);
      }
   }
}
