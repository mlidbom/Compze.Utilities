namespace Compze.CodePolicies.Analyzers.Specifications.TestInfrastructure;

/// <summary>The MSBuild properties that say whether an <see cref="InMemoryCsproj"/> is test code.</summary>
static class TestCodeProperties
{
   /// <summary>As the package Microsoft.NET.Test.Sdk sets it.</summary>
   public static readonly IReadOnlyDictionary<string, string> TestProject = new Dictionary<string, string> { ["IsTestProject"] = "true" };

   /// <summary>As a helper that only tests use sets it. <c>dotnet test</c> would try to run the helper if it were a test project.</summary>
   public static readonly IReadOnlyDictionary<string, string> TestHelper = new Dictionary<string, string> { ["IsTestProject"] = "false", ["CompzeIsTestCode"] = "true" };
}
