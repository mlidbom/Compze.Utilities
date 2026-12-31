namespace Compze.CodePolicies.Analyzers.Specifications.NamespaceVisibility;

public static class A_type_in_a__private_namespace_of_another_assembly
{
   static AdoptersCsproj Create(string name, string code, IReadOnlyDictionary<string, string>? properties = null) =>
      new(name)
      {
         Code = code,
         Properties = properties ?? new Dictionary<string, string>(),
         References =
         [
            new AdoptersCsproj("Acme.Billing")
            {
               Code = $$"""
                        using System;
                        using System.Collections.Generic;
                        using System.Runtime.CompilerServices;
                        [assembly: InternalsVisibleTo("{{name}}")]

                        namespace Acme.Billing._private
                        {
                           class Invoice { internal decimal Total => 0; internal Line FirstLine => new(); internal class Line; }
                           static class DecimalBX { internal static decimal Rounded(this decimal @this) => decimal.Round(@this); }
                           class CalculatedAttribute : Attribute;
                        }

                        namespace Acme.Billing._internal
                        {
                           class Invoices { internal _private.Invoice Latest => new(); internal IReadOnlyList<_private.Invoice[]> Batches => []; }
                           class Payment;
                        }
                        """
            }
         ]
      };

   static async Task<IReadOnlyList<string>> GetWarningsAsync(string code) => await Create("Acme.Reporting", code).GetWarningsAsync();

   public class gives_a_warning
   {
      [XF] public async Task where_it_is_named() =>
         (await GetWarningsAsync("using Acme.Billing._private; namespace Acme.Reporting._private; class Report { Invoice? _invoice; }"))
        .Must().SequenceEqual(["CompzeCodePolicies0003 at Invoice"]);

      [XF] public async Task that_names_the_type_and_its_assembly() =>
         (await Create("Acme.Reporting", "using Acme.Billing._private; namespace Acme.Reporting._private; class Report { Invoice? _invoice; }").GetWarningMessagesAsync())
        .Single().Must().Contain("'Acme.Billing._private.Invoice' is in a '_private' namespace, so only its own assembly, 'Acme.Billing', may use it");

      [XF] public async Task where_a_file_first_uses_it_and_not_again_in_that_file() =>
         (await GetWarningsAsync("using Acme.Billing._private; namespace Acme.Reporting._private; class Report : Invoice { Invoice? _invoice; decimal Sum() => new Invoice().Total; }"))
        .Must().SequenceEqual(["CompzeCodePolicies0003 at Invoice"]);

      [XF] public async Task where_it_is_a_type_argument() =>
         (await GetWarningsAsync("using System.Collections.Generic; using Acme.Billing._private; namespace Acme.Reporting._private; class Report { List<Invoice> _invoices = []; }"))
        .Must().SequenceEqual(["CompzeCodePolicies0003 at Invoice"]);

      [XF] public async Task where_it_is_an_attribute() =>
         (await GetWarningsAsync("using Acme.Billing._private; namespace Acme.Reporting._private; [Calculated] class Report;"))
        .Must().SequenceEqual(["CompzeCodePolicies0003 at Calculated"]);

      [XF] public async Task where_its_extension_method_is_called() =>
         (await GetWarningsAsync("using Acme.Billing._private; namespace Acme.Reporting._private; class Report { decimal _total = 1.5m.Rounded(); }"))
        .Must().SequenceEqual(["CompzeCodePolicies0003 at Rounded"]);

      [XF] public async Task where_code_uses_it_through_a_member_that_returns_it() =>
         (await GetWarningsAsync("using Acme.Billing._internal; namespace Acme.Reporting._private; class Report { string? Text() { var invoice = new Invoices().Latest; return invoice.ToString(); } }"))
        .Must().SequenceEqual(["CompzeCodePolicies0003 at Latest"]);

      [XF] public async Task where_code_uses_it_through_a_member_that_returns_a_collection_of_arrays_of_it() =>
         (await GetWarningsAsync("using Acme.Billing._internal; namespace Acme.Reporting._private; class Report { int _count = new Invoices().Batches.Count; }"))
        .Must().SequenceEqual(["CompzeCodePolicies0003 at Batches"]);

      [XF] public async Task where_it_is_nested_in_another_type() =>
         (await GetWarningsAsync("namespace Acme.Reporting._private; class Report { Acme.Billing._private.Invoice.Line? _line; }"))
        .Must().SequenceEqual(["CompzeCodePolicies0003 at Invoice", "CompzeCodePolicies0003 at Line"]);

      [XF] public async Task in_test_code_whose_name_does_not_say_that_it_tests_internals() =>
         (await Create("Acme.Billing.Tests", "class InvoiceTests { Acme.Billing._private.Invoice? _invoice; }", TestCodeProperties.TestProject).GetWarningsAsync())
        .Must().Contain("CompzeCodePolicies0003 at Invoice");

      [XF] public async Task in_a_library_whose_name_ends_as_that_of_test_code_of_internals() =>
         (await Create("Acme.Internals", "namespace Acme._private; class Report { Acme.Billing._private.Invoice? _invoice; }").GetWarningsAsync())
        .Must().SequenceEqual(["CompzeCodePolicies0003 at Invoice"]);
   }

   public class gives_no_warning
   {
      [XF] public async Task in_test_code_whose_name_ends_in_InternalSpecifications() =>
         (await Create("Acme.Billing.InternalSpecifications", "class InvoiceSpecifications { Acme.Billing._private.Invoice? _invoice; }", TestCodeProperties.TestProject).GetWarningsAsync())
        .Must().BeEmpty();

      [XF] public async Task in_test_code_whose_name_ends_in_Internals() =>
         (await Create("Acme.Billing.Tests.Internals", "class InvoiceTests { Acme.Billing._private.Invoice? _invoice; }", TestCodeProperties.TestHelper).GetWarningsAsync())
        .Must().BeEmpty();

      [XF] public async Task where_only_a_documentation_comment_names_it() =>
         (await GetWarningsAsync("""
                                 namespace Acme.Reporting._private;
                                 /// <summary>Lists each <see cref="Acme.Billing._private.Invoice"/>.</summary>
                                 class Report;
                                 """)).Must().BeEmpty();
   }

   [XF] public static async Task A_type_in_an__internal_namespace_of_another_assembly_gives_no_warning() =>
      (await GetWarningsAsync("using Acme.Billing._internal; namespace Acme.Reporting._private; class Report { Payment? _payment; }")).Must().BeEmpty();

   [XF] public static async Task A_type_in_a__private_namespace_of_the_same_assembly_gives_no_warning() =>
      (await GetWarningsAsync("namespace Acme.Reporting._private { class Report; } namespace Acme.Reporting.Printing._private { class Printer { Acme.Reporting._private.Report? _report; } }"))
     .Must().BeEmpty();
}
