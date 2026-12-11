# What Compze.Utilities is, and how this repository is laid out

Small general-purpose .NET libraries of the Compze family, public on nuget.org. They lived in Compze's repository until
December 2026, and moved here with their history so that each releases on its own cadence, verified by its own
specifications, instead of by Compze's whole suite. Compze, DbPool and Magnus's other fprojs consume them as packages.

> **Greenfield, and pre-1.0:** no compatibility constraints beyond what a release's changelog says. Optimize for the best
> long-term design. Code must still build with zero warnings, and every specification must still pass.

## Release families

A family's packages are released together, at one version, under one tag, `<family>/v<version>`. Each family has its
own version and cadence. `ReleaseFamilies.props` says which packages each holds, and each family's version.

- **Compze.Contracts:** fluent runtime assertions for preconditions, invariants and state checks. netstandard2.0.
- **Compze.Unit:** the `Unit` type. netstandard2.0.
- **Compze.Underscore:** the pipe forward operator and friends. netstandard2.0.
- **Compze.SystemCE:** small conveniences over the BCL, with an API kept stable, such as `StartsWithOrdinal`, `5.Seconds()` and
  `FailureGatherer`. It depends on Compze.Contracts alone, and stays below Compze.Threading, so that every library here may use
  it. Compze.Internals.SystemCE, in Compze, is Compze's own kitchen sink beside it.
- **Compze.Must:** assertions whose failure messages do the debugging for you. It references Compze.Threading as a
  project.
- **Compze.xUnit:** Compze.xUnit, the shared xUnit v3 extensibility base; Compze.xUnitBDD, BDD-style specifications;
  Compze.xUnitMatrix, each test run against every combination of pluggable components. They depend on xunit alone.
- **Compze.Threading:** synchronization within a process. Its package includes the Compze.Threading.Analyzers assembly.
- **Compze.Threading.Interprocess:** synchronization across processes. It uses Compze.Threading internals and requires
  the exact Compze.Threading version it was built against.
- **Compze.Threading.Testing:** tools for testing concurrent code, built on Compze.Threading's public API.

## Layout

- `src/<package>`: each package, with its README.md (the package's readme on nuget.org) and its CHANGELOG.md.
- `test/<package>.Specifications` or `.Tests`: its specifications.
- No FlexRef: projects reference each other as projects, and Compze's other packages as packages at a version.

## Who depends on these packages

Compze's frameworks, DbPool, and the other families here, none of which release with a family. A family's release must
not break what the newest published packages of theirs use: `publish.yml` runs Compze's post-release binding check against
them. A breaking change to an API they use ships in two releases: the new API beside the old, then, once they have
released against the new one, the old removed. Owner of the fproj, and of every release's go: `compze-owner-rep`.
