namespace Compze.CodePolicies.Analyzers.Specifications.TestInfrastructure;

/// <summary>Acme.Billing, a library with types in a <c>_private</c> and in an <c>_internal</c> namespace.</summary>
static class AcmeBilling
{
   /// <summary>A csproj that references Acme.Billing, which grants it its internals.</summary>
   public static InMemoryCsproj CreateGrantee(string name, string code, IReadOnlyDictionary<string, string>? properties = null) =>
      new(name)
      {
         Code = code,
         Properties = properties ?? new Dictionary<string, string>(),
         References = [Create(name)]
      };

   static InMemoryCsproj Create(string grantee) =>
      new("Acme.Billing")
      {
         Code = $$"""
                  using System;
                  using System.Collections.Generic;
                  using System.Runtime.CompilerServices;
                  [assembly: InternalsVisibleTo("{{grantee}}")]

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
      };
}
