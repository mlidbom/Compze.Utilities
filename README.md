# Compze.Utilities

Small general-purpose .NET libraries from the [Compze](https://github.com/mlidbom/Compze) family, each released on its own
cadence:

| Release family | Packages | What they are |
|---|---|---|
| Compze.CodePolicies.Analyzers | Compze.CodePolicies.Analyzers | Roslyn analyzers that keep internal types in namespaces named `_internal` or `_private`, and public types out of them. |
| Compze.Unit | Compze.Unit | The `Unit` type the BCL lacks. |
| Compze.Must | Compze.Must | Assertions whose failure messages do the debugging for you, with a fluent API that is trivially easy to extend. |
| Compze.Underscore | Compze.Underscore | Code that reads the way you would describe the algorithm in words: the pipe forward operator and friends. |
| Compze.SystemBX | Compze.SystemBX | Small conveniences over the BCL: `StartsWithOrdinal`, `5.Seconds()`, `1.Through(5)`, a list with value equality, and more. |
| Compze.Internals.Contracts | Compze.Internals.Contracts | For Compze's internal use only: the runtime assertions that Compze's packages check preconditions, invariants and state with. |
| Compze.xUnit | Compze.xUnit, Compze.xUnitBDD, Compze.xUnitMatrix | xUnit v3 extensions: BDD-style specifications, and every test run against every combination of pluggable components. |

Each package's own README.md, in `src/<package>`, says how to use it, and its CHANGELOG.md what changed in each version.

## Releases

A release family's packages are released together, at one version, under one tag, `<family>/v<version>`, such as
`Compze.xUnit/v0.13.0-beta`. `ReleaseFamilies.props` says which packages each family holds, and each family's version.
The packages are on nuget.org.

## Building

```shell
dotnet build Compze.Utilities.slnx
dotnet test Compze.Utilities.slnx
```

The .NET SDK that `global.json` names is required.

## License

Apache-2.0: see LICENSE.txt.
