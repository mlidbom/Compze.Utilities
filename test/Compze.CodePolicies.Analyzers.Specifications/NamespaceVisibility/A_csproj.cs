namespace Compze.CodePolicies.Analyzers.Specifications.NamespaceVisibility;

///<summary>That a csproj is test code shows in that its internal types may be anywhere: the one here gives a warning in any other csproj.</summary>
public static class A_csproj
{
   static async Task<IReadOnlyList<string>> GetWarningsAsync(Dictionary<string, string> properties) =>
      await new InMemoryCsproj("Acme.Billing") { Code = "namespace Acme.Billing; class Invoice;", Properties = properties }.GetWarningsAsync();

   [XF] public static async Task that_sets_neither_property_is_not_test_code() => (await GetWarningsAsync([])).Must().NotBeEmpty();

   [XF] public static async Task whose_IsTestProject_is_true_is_test_code() => (await GetWarningsAsync(new() { ["IsTestProject"] = "true" })).Must().BeEmpty();

   [XF] public static async Task whose_CompzeIsTestCode_is_true_is_test_code_though_its_IsTestProject_is_false() =>
      (await GetWarningsAsync(new() { ["CompzeIsTestCode"] = "true", ["IsTestProject"] = "false" })).Must().BeEmpty();

   [XF] public static async Task whose_CompzeIsTestCode_is_false_is_not_test_code_though_its_IsTestProject_is_true() =>
      (await GetWarningsAsync(new() { ["CompzeIsTestCode"] = "false", ["IsTestProject"] = "true" })).Must().NotBeEmpty();

   ///<summary>As the .NET SDK passes a property that isn't set to the compiler.</summary>
   [XF] public static async Task whose_CompzeIsTestCode_is_empty_is_test_code_when_its_IsTestProject_is_true() =>
      (await GetWarningsAsync(new() { ["CompzeIsTestCode"] = "", ["IsTestProject"] = "true" })).Must().BeEmpty();

   [XF] public static async Task whose_FileBasedProgram_is_false_is_checked() => (await GetWarningsAsync(new() { ["FileBasedProgram"] = "false" })).Must().NotBeEmpty();
}
