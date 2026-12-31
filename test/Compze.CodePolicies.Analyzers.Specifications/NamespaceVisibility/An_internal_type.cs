using Microsoft.CodeAnalysis;

namespace Compze.CodePolicies.Analyzers.Specifications.NamespaceVisibility;

public static class An_internal_type
{
   static async Task<IReadOnlyList<string>> GetWarningsAsync(string code, OutputKind outputKind = OutputKind.DynamicallyLinkedLibrary) =>
      await new AdoptersCsproj("Acme.Billing") { Code = code, OutputKind = outputKind }.GetWarningsAsync();

   public class in_a_namespace_without_an__internal_or__private_section
   {
      [XF] public async Task gives_a_warning() =>
         (await GetWarningsAsync("namespace Acme.Billing; class Invoice;")).Must().SequenceEqual(["CompzeCodePolicies0002 at Invoice"]);

      [XF] public async Task gives_a_warning_that_names_the_type() =>
         (await new AdoptersCsproj("Acme.Billing") { Code = "namespace Acme.Billing; class Invoice;" }.GetWarningMessagesAsync())
        .Single().Must().Contain("'Acme.Billing.Invoice' is internal, but its namespace doesn't say so");

      [XF] public async Task gives_a_warning_whatever_kind_of_type_it_is() =>
         (await GetWarningsAsync("""
                                 namespace Acme.Billing;
                                 internal class AClass;
                                 internal struct AStruct;
                                 internal interface IAnInterface;
                                 internal enum AnEnum;
                                 internal record ARecord;
                                 internal delegate void ADelegate();
                                 file class AFileLocalClass;
                                 """)).Must()
                                      .SequenceEqual([
                                         "CompzeCodePolicies0002 at AClass",
                                         "CompzeCodePolicies0002 at AStruct",
                                         "CompzeCodePolicies0002 at IAnInterface",
                                         "CompzeCodePolicies0002 at AnEnum",
                                         "CompzeCodePolicies0002 at ARecord",
                                         "CompzeCodePolicies0002 at ADelegate",
                                         "CompzeCodePolicies0002 at AFileLocalClass"
                                      ]);

      [XF] public async Task gives_a_warning_in_a_program() =>
         (await GetWarningsAsync("namespace Acme.Billing; class Program { static void Main() {} }", OutputKind.ConsoleApplication))
        .Must().SequenceEqual(["CompzeCodePolicies0002 at Program"]);

      [XF] public async Task gives_no_warning_in_test_code() =>
         (await new AdoptersCsproj("Acme.Billing.Tests") { Code = "namespace Acme.Billing.Tests; class Invoice;", Properties = TestCodeProperties.TestProject }.GetWarningsAsync())
        .Must().BeEmpty();
   }

   [XF] public static async Task in_the_global_namespace_gives_a_warning() =>
      (await GetWarningsAsync("class Invoice;")).Must().SequenceEqual(["CompzeCodePolicies0002 at Invoice"]);

   [XF] public static async Task in_a__private_namespace_gives_no_warning() =>
      (await GetWarningsAsync("namespace Acme.Billing._private; class Invoice;")).Must().BeEmpty();

   [XF] public static async Task in_an__internal_namespace_gives_no_warning() =>
      (await GetWarningsAsync("namespace Acme.Billing.Invoicing._internal.Lines; class Line;")).Must().BeEmpty();

   [XF] public static async Task nested_in_a_public_type_gives_no_warning() =>
      (await GetWarningsAsync("namespace Acme.Billing; public class Invoice { internal class Line; }")).Must().BeEmpty();

   public class that_can_be_nowhere_else
   {
      [XF] public async Task gives_no_warning_when_it_is_a_polyfill_in_a_namespace_of_System() =>
         (await GetWarningsAsync("namespace System.Runtime.CompilerServices; class IsExternalInit;")).Must().BeEmpty();

      [XF] public async Task gives_no_warning_when_it_is_the_class_of_top_level_statements() =>
         (await GetWarningsAsync("System.Console.WriteLine();", OutputKind.ConsoleApplication)).Must().BeEmpty();
   }
}
