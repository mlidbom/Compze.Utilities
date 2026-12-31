namespace Compze.CodePolicies.Analyzers.Specifications.NamespaceVisibility;

public static class A_csproj
{
   ///<summary>Whether a csproj with the properties is test code, which shows in that its internal types may be anywhere.</summary>
   static async Task<bool> IsTestCodeAsync(Dictionary<string, string> properties) =>
      !(await new AdoptersCsproj("Acme.Billing") { Code = "namespace Acme.Billing; class Invoice;", Properties = properties }.GetWarningsAsync()).Any();

   [XF] public static async Task that_sets_neither_property_is_not_test_code() => (await IsTestCodeAsync([])).Must().BeFalse();

   [XF] public static async Task whose_IsTestProject_is_true_is_test_code() => (await IsTestCodeAsync(new() { ["IsTestProject"] = "true" })).Must().BeTrue();

   [XF] public static async Task whose_CompzeIsTestCode_is_true_is_test_code_though_its_IsTestProject_is_false() =>
      (await IsTestCodeAsync(new() { ["CompzeIsTestCode"] = "true", ["IsTestProject"] = "false" })).Must().BeTrue();

   [XF] public static async Task whose_CompzeIsTestCode_is_false_is_not_test_code_though_its_IsTestProject_is_true() =>
      (await IsTestCodeAsync(new() { ["CompzeIsTestCode"] = "false", ["IsTestProject"] = "true" })).Must().BeFalse();

   ///<summary>As the .NET SDK passes a property that isn't set to the compiler.</summary>
   [XF] public static async Task whose_CompzeIsTestCode_is_empty_is_test_code_when_its_IsTestProject_is_true() =>
      (await IsTestCodeAsync(new() { ["CompzeIsTestCode"] = "", ["IsTestProject"] = "true" })).Must().BeTrue();
}
