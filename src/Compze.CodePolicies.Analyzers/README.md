# Compze.CodePolicies.Analyzers

**Open a csproj and see at a glance what is public.** Everything else is in `_private` or `_internal`, and the compiler warns when a type is in the wrong place.

```
Acme.Billing
├── _private
│   ├── Invoicing
│   │   ├── InvoiceNumberSequence.cs
│   │   └── InvoicePdfWriter.cs
│   └── TaxTables.cs
├── _internal
│   └── InvoiceStore.cs
├── IInvoice.cs
└── IInvoices.cs
```

Two files are what consumers of this csproj can use. Nothing outside it depends on what is in `_private`, so all of that can change freely.

## What the namespaces mean

| A type in | Is used by |
|---|---|
| A namespace with a `_private` section, such as `Acme.Billing._private.Invoicing` | Its own assembly alone |
| A namespace with an `_internal` section, such as `Acme.Billing._internal` | Also other assemblies that `InternalsVisibleTo` gives access |
| Any other namespace | Everyone: it is public |

This is the same in every csproj, programs included. The compiler can't tell the first two apart, because `InternalsVisibleTo` gives access to every internal type.

A section can be at any depth. Put it below the concept that it implements: what implements `Acme.Billing.Invoicing` goes in `Acme.Billing.Invoicing._private`.

## Installation

Reference the package in `Directory.Build.props`, so that every csproj has it:

```xml
<ItemGroup>
  <PackageReference Include="Compze.CodePolicies.Analyzers" Version="0.1.1-beta" PrivateAssets="all" />
</ItemGroup>
```

It requires the .NET SDK 9.0.300 or later, or Visual Studio 2022 17.14 or later.

## The checks

| Id | Warns when | Fix |
|---|---|---|
| `CompzeCodePolicies0001` | A public type is in an `_internal` or `_private` namespace | Make it internal, or move it out |
| `CompzeCodePolicies0002` | An internal type is outside `_internal` and `_private` namespaces | Move it to a `_private` namespace, or to an `_internal` one if another assembly uses it |
| `CompzeCodePolicies0003` | A type in a `_private` namespace of another assembly is used | Use something else, or move it to an `_internal` namespace |
| `CompzeCodePolicies0004` | An assembly grants its internals to test code whose name doesn't say that it tests internals | Test the public API, or move the tests to a csproj whose name ends in `InternalSpecifications` or `.Internals` |

- **Nested types** are not checked: they are found through the type that contains them.
- **Programs without a csproj,** run with `dotnet run --file`, are not checked. There is no csproj to open and see what is public.
- **Generated code** is not checked. A Razor component, which is always public, can be in a `_private` namespace.
- **Two kinds of internal types can be where they are,** because they can be nowhere else: polyfills in `System` namespaces, and the `Program` class of top-level statements.
- **`CompzeCodePolicies0003` warns once per type in each file,** where the file first uses it.
- **`CompzeCodePolicies0004` is reported in the test csproj,** at the start of its first file. The grant itself is in the other csproj.

### Make them errors

The four checks have the category `NamespaceVisibility`. One line in `.editorconfig` sets them all:

```ini
[*.cs]
dotnet_analyzer_diagnostic.category-NamespaceVisibility.severity = error
```

To clean up existing code gradually, set a check to `none` in an `.editorconfig` in the folders that aren't done yet:

```ini
[*.cs]
dotnet_diagnostic.CompzeCodePolicies0002.severity = none
```

## Test code

Test code has no consumers, so its types can be anywhere: the first two checks skip it. A csproj is test code when its MSBuild property `IsTestProject` is true, which the package Microsoft.NET.Test.Sdk sets.

That leaves out helpers that only tests use. Don't set `IsTestProject` in them, because `dotnet test` would then try to run them. Set `CompzeIsTestCode` instead, such as in a `Directory.Build.props` in the folder of all your tests:

```xml
<PropertyGroup>
  <CompzeIsTestCode>true</CompzeIsTestCode>
</PropertyGroup>
```

Test code whose name ends in `InternalSpecifications` or `.Internals` may use every internal type. The names show where the tests are that depend on how things are implemented, rather than on what the public API promises.

## Allow the names `_internal` and `_private`

Two other tools can warn about the underscore:

- **CA1707** [Identifiers should not contain underscores], where you have enabled it: set `dotnet_diagnostic.CA1707.severity = none` in `.editorconfig`.
- **ReSharper and Rider:** in the C# naming settings, add a style with the prefix `_` and `lowerCamelCase` to the rule for namespaces.

## What the analyzers can't check

An `_internal` type that no other assembly uses belongs in `_private`. Finding those takes the whole solution, and an analyzer sees one csproj at a time.

## License

[Apache-2.0](../../LICENSE.txt)
