# Compze.Utilities

Small general-purpose .NET libraries from the [Compze](https://github.com/mlidbom/Compze) family, each released on its own
cadence:

| Release family | Packages | What they are |
|---|---|---|
| Compze.Contracts | Compze.Contracts | Fluent runtime assertions for preconditions, invariants and state checks. |
| Compze.Unit | Compze.Unit | The `Unit` type the BCL lacks. |
| Compze.Must | Compze.Must | Assertions whose failure messages do the debugging for you, with a fluent API that is trivially easy to extend. |
| Compze.Underscore | Compze.Underscore | Code that reads the way you would describe the algorithm in words: the pipe forward operator and friends. |
| Compze.SystemCE | Compze.SystemCE | Small conveniences over the BCL: `StartsWithOrdinal`, `5.Seconds()`, `1.Through(5)`, a list with value equality, and more. |
| Compze.xUnit | Compze.xUnit, Compze.xUnitBDD, Compze.xUnitMatrix | xUnit v3 extensions: BDD-style specifications, and every test run against every combination of pluggable components. |
| Compze.Threading | Compze.Threading | Synchronization within a process. Includes the Compze.Threading.Analyzers assembly. |
| Compze.Threading.Interprocess | Compze.Threading.Interprocess | Synchronization across processes. Uses Compze.Threading internals and requires the exact version it was built against. |
| Compze.Threading.Testing | Compze.Threading.Testing | Tools for testing concurrent code, built on Compze.Threading's public API. |

Each package's own README.md, in `src/<package>`, says how to use it, and its CHANGELOG.md what changed in each version.

## Releases

A release family's packages are released together, at one version, under one tag, `<family>/v<version>`, such as
`Compze.xUnit/v0.13.0-beta`. `ReleaseFamilies.props` says which packages each family holds, and each family's version.
The packages are on the shared feed, https://nuget.deskmancer.com/index.json: nothing goes to nuget.org since
2026-12-12.

## Building

```shell
dotnet build Compze.Utilities.slnx
dotnet test Compze.Utilities.slnx
```

The .NET SDK that `global.json` names is required.

## License

Apache-2.0: see LICENSE.txt.
