namespace Compze.CodePolicies.Analyzers.Specifications.NamespaceVisibility;

public static class A_public_type
{
   static async Task<IReadOnlyList<string>> GetWarningsAsync(string code) => await new InMemoryCsproj("Acme.Billing") { Code = code }.GetWarningsAsync();

   public class in_a__private_namespace
   {
      [XF] public async Task gives_a_warning() =>
         (await GetWarningsAsync("namespace Acme.Billing._private; public class Invoice;")).Must().SequenceEqual(["CompzeCodePolicies0001 at Invoice"]);

      [XF] public async Task gives_a_warning_that_names_the_type_and_the_namespace() =>
         (await new InMemoryCsproj("Acme.Billing") { Code = "namespace Acme.Billing._private; public class Invoice;" }.GetWarningMessagesAsync())
        .Single().Must().Contain("'Acme.Billing._private.Invoice' is public, but its namespace 'Acme.Billing._private'");
   }

   [XF] public static async Task in_an__internal_namespace_gives_a_warning() =>
      (await GetWarningsAsync("namespace Acme.Billing._internal; public interface IInvoice;")).Must().SequenceEqual(["CompzeCodePolicies0001 at IInvoice"]);

   [XF] public static async Task in_a_namespace_below_a__private_one_gives_a_warning() =>
      (await GetWarningsAsync("namespace Acme.Billing._private.Invoicing; public class Invoice;")).Must().SequenceEqual(["CompzeCodePolicies0001 at Invoice"]);

   [XF] public static async Task in_any_other_namespace_gives_no_warning() =>
      (await GetWarningsAsync("namespace Acme.Billing.Internals; public class Invoice;")).Must().BeEmpty();

   [XF] public static async Task nested_in_an_internal_type_in_a__private_namespace_gives_no_warning() =>
      (await GetWarningsAsync("namespace Acme.Billing._private; class Invoice { public class Line; }")).Must().BeEmpty();

   [XF] public static async Task in_a__private_namespace_of_test_code_gives_no_warning() =>
      (await new InMemoryCsproj("Acme.Billing.Tests") { Code = "namespace Acme.Billing.Tests._private; public class Invoice;", Properties = TestCodeProperties.TestProject }.GetWarningsAsync())
     .Must().BeEmpty();

   public class in_a__private_namespace_that_a_tool_generates
   {
      const string GeneratedCode = "namespace Acme.Billing._private; public partial class InvoicePage;";

      [XF] public async Task gives_no_warning() =>
         (await new InMemoryCsproj("Acme.Billing") { Files = new Dictionary<string, string> { ["InvoicePage.g.cs"] = GeneratedCode } }.GetWarningsAsync()).Must().BeEmpty();

      [XF] public async Task gives_no_warning_in_a_hand_written_part_that_does_not_say_public() =>
         (await new InMemoryCsproj("Acme.Billing")
                {
                   Files = new Dictionary<string, string>
                           {
                              ["InvoicePage.g.cs"] = GeneratedCode,
                              ["InvoicePage.razor.cs"] = "namespace Acme.Billing._private; partial class InvoicePage;"
                           }
                }.GetWarningsAsync()).Must().BeEmpty();
   }
}
