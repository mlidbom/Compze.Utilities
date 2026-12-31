using System.Collections.Immutable;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Compze.CodePolicies.Analyzers.Specifications.TestInfrastructure;

/// <summary>
/// A csproj that references Compze.CodePolicies.Analyzers: its files, which are in memory alone, compiled as its build compiles them, with<br/>
/// the analyzers that the package gives its compiler.
/// </summary>
sealed class InMemoryCsproj
{
   readonly string _name;

   public InMemoryCsproj(string name) => _name = name;

   /// <summary>The code of each of its files, by the file's name.</summary>
   public IReadOnlyDictionary<string, string> Files { get; init; } = ImmutableDictionary<string, string>.Empty;

   /// <summary>The code of its only file.</summary>
   public string Code { init => Files = new Dictionary<string, string> { ["Code.cs"] = value }; }

   /// <summary>The MSBuild properties it sets, among those that the package passes on to the compiler.</summary>
   public IReadOnlyDictionary<string, string> Properties { get; init; } = ImmutableDictionary<string, string>.Empty;

   public IReadOnlyList<InMemoryCsproj> References { get; init; } = [];

   public OutputKind OutputKind { get; init; } = OutputKind.DynamicallyLinkedLibrary;

   /// <summary>
   /// Each warning the analyzers give compiling it, in the order of the files and of the code: its id, and the code it is reported at, such<br/>
   /// as <c>CompzeCodePolicies0001 at Invoice</c>.
   /// </summary>
   public async Task<IReadOnlyList<string>> GetWarningsAsync() => [..(await AnalyzeAsync()).Select(it => $"{it.Id} at {GetCodeAt(it)}")];

   /// <summary>The message of each warning the analyzers give compiling it.</summary>
   public async Task<IReadOnlyList<string>> GetWarningMessagesAsync() => [..(await AnalyzeAsync()).Select(it => it.GetMessage(CultureInfo.InvariantCulture))];

   async Task<IReadOnlyList<Diagnostic>> AnalyzeAsync() =>
   [
      ..(await PackagedAnalyzers.AnalyzeAsync(Compile(), new MSBuildProperties(Properties)))
       .OrderBy(it => it.Location.SourceTree?.FilePath, StringComparer.Ordinal)
       .ThenBy(it => it.Location.SourceSpan.Start)
   ];

   CSharpCompilation Compile()
   {
      var compilation = CSharpCompilation.Create(_name,
                                                 ParseFiles(),
                                                 [..DotNetLibraries.All, ..References.Select(it => it.Compile().ToMetadataReference())],
                                                 new CSharpCompilationOptions(OutputKind, nullableContextOptions: NullableContextOptions.Enable));
      compilation.GetDiagnostics(TestContext.Current.CancellationToken).Where(it => it.Severity == DiagnosticSeverity.Error).Select(it => it.ToString()).Must().BeEmpty();
      return compilation;
   }

   IEnumerable<SyntaxTree> ParseFiles() =>
      Files.Select(it => CSharpSyntaxTree.ParseText(it.Value, new CSharpParseOptions(LanguageVersion.Latest), path: it.Key, cancellationToken: TestContext.Current.CancellationToken));

   static string GetCodeAt(Diagnostic warning) => warning.Location.SourceTree!.GetText(TestContext.Current.CancellationToken).ToString(warning.Location.SourceSpan);
}
