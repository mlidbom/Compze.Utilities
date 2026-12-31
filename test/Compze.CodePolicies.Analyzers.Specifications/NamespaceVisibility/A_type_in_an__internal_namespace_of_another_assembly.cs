namespace Compze.CodePolicies.Analyzers.Specifications.NamespaceVisibility;

public static class A_type_in_an__internal_namespace_of_another_assembly
{
   [XF] public static async Task gives_no_warning() =>
      (await AcmeBilling.CreateGrantee("Acme.Reporting", "using Acme.Billing._internal; namespace Acme.Reporting._private; class Report { Payment? _payment; }").GetWarningsAsync())
     .Must().BeEmpty();
}
