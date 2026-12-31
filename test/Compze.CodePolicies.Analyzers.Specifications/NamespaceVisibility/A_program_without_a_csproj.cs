using Microsoft.CodeAnalysis;

namespace Compze.CodePolicies.Analyzers.Specifications.NamespaceVisibility;

///<summary>A program that is run with <c>dotnet run --file</c>. The code in each fact gives a warning in a csproj.</summary>
public static class A_program_without_a_csproj
{
   ///<summary>As the .NET SDK sets it in these programs.</summary>
   static readonly IReadOnlyDictionary<string, string> FileBasedProgram = new Dictionary<string, string> { ["FileBasedProgram"] = "true" };

   static async Task<IReadOnlyList<string>> GetWarningsAsync(string code) =>
      await new InMemoryCsproj("greet") { Code = code, Properties = FileBasedProgram, OutputKind = OutputKind.ConsoleApplication }.GetWarningsAsync();

   public class gives_no_warning
   {
      [XF] public async Task of_an_internal_type_outside__internal_and__private_namespaces() =>
         (await GetWarningsAsync("System.Console.WriteLine(new Greeter()); class Greeter;")).Must().BeEmpty();

      [XF] public async Task of_a_public_type_in_a__private_namespace() =>
         (await GetWarningsAsync("System.Console.WriteLine(new _private.Greeter()); namespace _private { public class Greeter; }")).Must().BeEmpty();

      [XF] public async Task where_it_uses_a_type_in_a__private_namespace_of_another_assembly() =>
         (await AcmeBilling.CreateGrantee("greet", "class Greeter { Acme.Billing._private.Invoice? _invoice; }", FileBasedProgram).GetWarningsAsync()).Must().BeEmpty();

      [XF] public async Task where_it_is_test_code_that_another_assembly_grants_its_internals() =>
         (await AcmeBilling.CreateGrantee("greet", "class GreeterTests;", new Dictionary<string, string>(FileBasedProgram) { ["IsTestProject"] = "true" }).GetWarningsAsync()).Must().BeEmpty();
   }
}
