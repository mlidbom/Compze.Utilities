namespace Compze.CodePolicies.Analyzers.Specifications.NamespaceVisibility;

public static class An_assembly_that_grants_its_internals
{
   static AdoptersCsproj CreateGrantee(string name, IReadOnlyDictionary<string, string> properties) =>
      new(name)
      {
         Files = new Dictionary<string, string>
                 {
                    ["B.cs"] = "namespace Acme.Billing.Tests { public class B; }",
                    ["A.cs"] = "namespace Acme.Billing.Tests { public class A; }",
                    ["A.g.cs"] = "namespace Acme.Billing.Tests { public class Generated; }"
                 },
         Properties = properties,
         References = [new AdoptersCsproj("Acme.Billing") { Code = $"[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"{name}\")]" }]
      };

   public class to_test_code_whose_name_does_not_say_that_it_tests_internals
   {
      [XF] public async Task gives_the_test_code_one_warning_though_nothing_there_uses_them() =>
         (await CreateGrantee("Acme.Billing.Tests", TestCodeProperties.TestProject).GetWarningsAsync()).Must().SequenceEqual(["CompzeCodePolicies0004 at "]);

      [XF] public async Task gives_a_helper_that_only_tests_use_the_same_warning() =>
         (await CreateGrantee("Acme.Billing.Tests.Infrastructure", TestCodeProperties.TestHelper).GetWarningsAsync()).Must().SequenceEqual(["CompzeCodePolicies0004 at "]);

      [XF] public async Task gives_a_warning_that_names_both_assemblies() =>
         (await CreateGrantee("Acme.Billing.Tests", TestCodeProperties.TestProject).GetWarningMessagesAsync())
        .Single().Must().Contain("'Acme.Billing' grants its internals to 'Acme.Billing.Tests'");
   }

   [XF] public static async Task to_test_code_whose_name_ends_in_InternalSpecifications_gives_no_warning() =>
      (await CreateGrantee("Acme.Billing.InternalSpecifications", TestCodeProperties.TestProject).GetWarningsAsync()).Must().BeEmpty();

   [XF] public static async Task to_test_code_whose_name_ends_in_Internals_gives_no_warning() =>
      (await CreateGrantee("Acme.Billing.Tests.Internals", TestCodeProperties.TestProject).GetWarningsAsync()).Must().BeEmpty();

   [XF] public static async Task to_another_library_gives_no_warning() =>
      (await CreateGrantee("Acme.Reporting", new Dictionary<string, string>()).GetWarningsAsync()).Must().BeEmpty();
}
