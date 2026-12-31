namespace Compze.CodePolicies.Analyzers.Specifications.NamespaceVisibility;

public static class A_type_in_a__private_namespace_of_the_same_assembly
{
   [XF] public static async Task gives_no_warning() =>
      (await AcmeBilling.CreateGrantee("Acme.Reporting", "namespace Acme.Reporting._private { class Report; } namespace Acme.Reporting.Printing._private { class Printer { Acme.Reporting._private.Report? _report; } }")
                        .GetWarningsAsync())
     .Must().BeEmpty();
}
