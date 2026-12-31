using Microsoft.CodeAnalysis;

namespace Compze.CodePolicies.Analyzers.Specifications.TestInfrastructure;

/// <summary>The libraries of the .NET that runs the specifications, for an <see cref="InMemoryCsproj"/> to compile against.</summary>
static class DotNetLibraries
{
   public static readonly IReadOnlyList<MetadataReference> All = [..TrustedPlatformAssemblies.Where(IsPartOfDotNet).Select(it => MetadataReference.CreateFromFile(it))];

   /// <summary>The path of every assembly that this process can load by its name: .NET's, and those of the specifications.</summary>
   static IEnumerable<string> TrustedPlatformAssemblies => ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator);

   static bool IsPartOfDotNet(string assemblyPath) => Path.GetDirectoryName(assemblyPath) == Path.GetDirectoryName(typeof(object).Assembly.Location);
}
