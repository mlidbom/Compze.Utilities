# Moving the utilities in from Compze

The utilities moved from Compze's repository to this one in December 2026, family by family, as Magnus decided on topic
`5fcc183f7e254f758985e508e6e7a36a`. Compze's `dev_docs/utilities-coupling-inventory.md` is the mapping the move followed:
what coupled each utility to Compze, and why the families are what they are. This is the record of how each step was
made, and what is left.

## How a family moves

1. **The history:** Compze's `C-Export-ProjectsWithHistory`, run in a Compze checkout, copies the family's projects into
   this repository with their history and their packages' release tags, those of former package ids too. It merges them
   in as an unrelated history, and rewrites the references: to a project here, a project reference; to anything else, a
   package reference at a version given. Its tags are pushed with `git push origin --tags`; they are on commits without
   this repository's workflows, so they start no release.
2. **Its own build here:** the family in `ReleaseFamilies.props` and `Compze.Utilities.slnx`, no `Version` in its project
   files, and whatever it used of Compze's code, such as Compze.Internals.SystemCE, as copies in its `_private` or the BCL.
   Its specifications use none of Compze's code either.
3. **Its release,** on `compze-owner-rep`'s go: the tag `<family>/v<version>`.
4. **Compze takes the packages:** `C-Replace-ProjectsWithPackages` deletes the projects there and has every project that
   referenced them take the packages, at the versions in Compze's `CompzePackagesFromOtherRepositories.props`. Compze's own
   packages, the projects under its `src/`, keep the versions they were released with, so the switch releases nothing.
   A Compze merge, package-free, on `compze-owner-rep`'s go, after a full CI.

## As built

| Family | Moved in | First release from here | Compze's switch |
|---|---|---|---|
| Compze.Contracts, Compze.Unit, Compze.Underscore, Compze.xUnit | 2026-12-05, from Compze `utilities-move-to-their-own-fproj` | Contracts 0.7.3, Unit and Underscore 0.6.1-beta, the xUnit family 0.13.0-beta | Compze main 408b354a4 |
| Compze.Must | 2026-12-05 | 0.13.0-alpha, taking Compze.Threading 0.17.0-alpha from the feeds | Compze main 389b64f79 |
| Compze.Threading, Compze.Threading.Interprocess, Compze.Threading.Testing | 2026-12-05 | 0.19.0-alpha | Compze's branch `utilities-move-to-their-own-fproj`, waiting to merge (below) |

- **xUnitMatrix** depends on xunit alone: `Lazy<T>` and `ConfigureAwait(false)` where it used Compze.Threading's, and a
  copy of SystemCE's `CartesianProduct`.
- **Contracts' `NotDefault`** no longer boxes the default value; its timing specification became one that a passing check
  allocates nothing.
- **Must** has copies of the SystemCE conveniences it used: `StringCE`, `TypeCE`, `EnumCE`, `LambdaExpressionCE`, and
  `DeclaredTypeCE` with `DeclaredTypeOf<T>` and `ComparisonOperatorsOf<T>`, which keep its failure messages as they were.
- **The code policies** are copies of Compze's generic ones, in `test/Compze.Utilities.Tests.CodePolicies`.
- **The Threading family** depends on nothing of Compze's: Threading.Interprocess dropped its unused Compze.Internals.SystemCE
  reference; Threading.Testing has copies of SystemCE's `TaskCE.RunAsync`, `RunOnDedicatedThreadAsync` and
  `ThreadPoolCE.DescribeState`, dropped its gates' log lines with Compze.Internals.Logging, and dropped
  `IThreadGate.FailTransactionOnPreparePostPassThrough`, a breaking change its changelog says how to upgrade from.
- **The specification harness,** `test/Compze.Utilities.Tests.Infrastructure`, holds copies of what the Threading family's
  specifications used of Compze.Tests.Infrastructure, Compze.Internals.Testing and SystemCE, nothing more; what Compze's
  harness logged goes to the running test's output. Four specifications of SystemCE's own async locks stayed in Compze, in
  Compze.Internals.SystemCE.Tests.
- **The benchmarks** of `caf()`, `LazyCE` and the monitor are in `test/Compze.Threading.Benchmarks`.
- **Moved along:** the changelogs of the retired Compze.InterprocessObject and Compze.Threading.Interprocess.MemoryPack, with
  their tags, and the exception document of `LazyCE`'s raw `Monitor`.

## What is left

**Compze's Threading switch** is ready on Compze's branch `utilities-move-to-their-own-fproj`, package-free: packed, its
packages have the same dependencies as main's. Every Compze project stays on the Threading versions Compze's packages were
released with, its tests too: Threading 0.17.0-alpha, Threading.Interprocess 0.18.0-alpha, Threading.Testing 0.9.2-alpha.
Interprocess requires exactly its own family's Threading, and reaches Compze's tests through Compze.Hosting, Tessaging and
DbPool, so the tests can't run a newer family while Compze's packages stay; Compze moves to the family later, as a release
of its own (`compze-owner-rep`, 2026-12-05). It merges after Compze takes DbPool 0.18.0-alpha, whose Interprocess matches:
with DbPool 0.16.0-alpha, Compze's `Sql.*.Testing` resolve an Interprocess that requires Threading 0.16.3-alpha. Until then
`compze-owner-rep` holds Compze's `src/Compze.Threading*`, `test/Compze.Threading.*` and the three Threading benchmarks.
An unreleased Threading.Interprocess design, Compze branch `interprocess-object-maps-its-file` (036f2e8fc), is ported here
after the move, as a later release of the family.

**DbPool** then takes its packages from here, at the versions released here. Its private copy of `caf()` is already gone.
A DbPool release, on `compze-owner-rep`'s go.
