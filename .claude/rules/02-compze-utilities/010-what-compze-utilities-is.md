# What Compze.Utilities is, and how this repository is laid out

Small general-purpose .NET libraries of the Compze family, public on nuget.org. They lived in Compze's repository until
December 2026, and moved here with their history so that each releases on its own cadence, verified by its own
specifications, instead of by Compze's whole suite. Compze, DbPool and Magnus's other fprojs consume them as packages.

> **Greenfield, and pre-1.0:** no compatibility constraints beyond what a release's changelog says. Optimize for the best
> long-term design. Code must still build with zero warnings, and every specification must still pass.

## Release families

A family's packages are released together, at one version, under one tag, `<family>/v<version>`. Each family has its
own version and cadence. `ReleaseFamilies.props` says which packages each holds, and each family's version.

- **Compze.Internals.Contracts:** fluent runtime assertions for preconditions, invariants and state checks, for Compze's
  internal use. netstandard2.0. It was Compze.Contracts up to 0.8.0: consumers may still use that one beside it, each
  moving when its owner chooses.
- **Compze.Unit:** the `Unit` type. netstandard2.0.
- **Compze.Underscore:** the pipe forward operator and friends. netstandard2.0.
- **Compze.SystemBX:** a bux, small conveniences over the BCL, with an API kept stable, such as `StartsWithOrdinal`,
  `5.Seconds()` and `FailureGatherer`. It depends on Compze.Internals.Contracts alone, so that every library may
  use it.
  Compze.Internals.SystemBX, in Compze.Infrastructure since 2026-12-24, is Compze's own catch-all beside it.
- **Compze.Must:** assertions whose failure messages do the debugging for you. It references Compze.Threading as a
  package.
- **Compze.xUnit:** Compze.xUnit, the shared xUnit v3 extensibility base; Compze.xUnitBDD, BDD-style specifications;
  Compze.xUnitMatrix, each test run against every combination of pluggable components. They depend on xunit alone.

## Layout

- `src/<package>`: each package, with its README.md (the package's readme on nuget.org) and its CHANGELOG.md.
- `test/<package>.Specifications` or `.Tests`: its specifications.
- The csprojs reference each other as projects, and Compze's other packages as packages at a version.
- Compze.Threading, Compze.Threading.Interprocess and Compze.Threading.Testing moved out on 2026-12-19, with their
  history, to an fproj of their own, `mlidbom/Compze.Threading`, owned by `threading-head`. Must and one SystemBX
  specification take them as packages.

## Who depends on these packages

Compze's frameworks, the libraries split from Compze, and the other families here consume a family's releases
independently, by minimum version.
Owner of the fproj, and of every release's go: `utilities-head`, since 2026-12-19.

**A breaking change to an API that Compze or a library split from it uses ships in one release,** with the old API gone
(Magnus, 2026-12-19). Those libraries are DbPool, Compze.Threading, Compze.DependencyInjection and Compze.TypeIdentifiers.

- **Its tag waits** until Compze, and each of those libraries that uses the family, have prepared their moves onto it.
  They release right after it.
- **The consumers' owners hold:** told before the tag not to upgrade, and told again once Compze is out.

NuGet's 0.x ranges accept the next minor, so a consumer that raises every Compze line in the window between the two
releases gets Compze's packages built on the old API beside the new one, and they fail at run time. `utilities-head`
coordinates it: a haigent that prepares a breaking release says so when it asks for the go.
