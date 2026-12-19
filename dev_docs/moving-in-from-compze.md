# Moving the utilities in from Compze

The utilities moved from Compze's repository to this one in December 2026, family by family, as Magnus decided on topic
`5fcc183f7e254f758985e508e6e7a36a`. Compze's coupling inventory is the mapping the move followed:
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
   referenced them take the packages, at the published versions. Compze's own
   packages keep the versions they were released with, so the switch releases nothing.
   A Compze merge, package-free, on `compze-owner-rep`'s go, after a full CI.

## As built

| Family | Moved in | First release from here | Compze's switch |
|---|---|---|---|
| Compze.Contracts, Compze.Unit, Compze.Underscore, Compze.xUnit | 2026-12-05, from Compze `utilities-move-to-their-own-fproj` | Contracts 0.7.3, Unit and Underscore 0.6.1-beta, the xUnit family 0.13.0-beta | Compze main 408b354a4 |
| Compze.Must | 2026-12-05 | 0.13.0-alpha, taking Compze.Threading 0.17.0-alpha from the feeds | Compze main 389b64f79 |
| Compze.Threading, Compze.Threading.Interprocess, Compze.Threading.Testing | 2026-12-05 | 0.19.0-alpha | Compze main 8309b1a45, on the versions Compze's packages were released with (below) |

- **xUnitMatrix** depends on xunit alone: `Lazy<T>` and `ConfigureAwait(false)` where it used Compze.Threading's, and a
  copy of SystemCE's `CartesianProduct`.
- **Contracts' `NotDefault`** no longer boxes the default value; its timing specification became one that a passing check
  allocates nothing.
- **Must** has copies of the SystemCE conveniences it used, marked BX since 2026-12-14: `StringBX`, `TypeBX`, `EnumBX`,
  `LambdaExpressionBX`, and `DeclaredTypeBX` with `DeclaredTypeOf<T>` and `ComparisonOperatorsOf<T>`, which keep its failure messages as they were.
- **The code policies** are copies of Compze's generic ones, in `test/Compze.Utilities.Tests.CodePolicies`.
- **The Threading family** depends on nothing of Compze's: Threading.Interprocess dropped its unused Compze.Internals.SystemCE
  reference; Threading.Testing had copies of SystemCE's `TaskCE.RunAsync`, `RunOnDedicatedThreadAsync` and
  `ThreadPoolCE.DescribeState`, until they moved into Compze.Threading in 0.26.0-alpha as `Task.RunOnThreadPoolAsync`,
  `Task.RunOnDedicatedThreadAsync` and `ThreadPool.DescribeState`; it dropped its gates' log lines with
  Compze.Internals.Logging, and dropped
  `IThreadGate.FailTransactionOnPreparePostPassThrough`, a breaking change its changelog says how to upgrade from.
- **The specification harness,** `test/Compze.Utilities.Tests.Infrastructure`, holds copies of what the Threading family's
  specifications used of Compze.Tests.Infrastructure, Compze.Internals.Testing and SystemCE, nothing more; what Compze's
  harness logged goes to the running test's output. Four specifications of SystemCE's own async locks stayed in Compze, in
  Compze.Internals.SystemCE.Tests.
- **The benchmarks** of `caf()`, `LazyBX` and the monitor are in `test/Compze.Threading.Benchmarks`.
- **Moved along:** the changelogs of the retired Compze.InterprocessObject and Compze.Threading.Interprocess.MemoryPack, with
  their tags, and the exception document of `LazyBX`'s raw `Monitor`.

## Compze and DbPool on the Threading family

Every Compze project, its tests too, stays on the Threading versions Compze's packages were released with: Threading
0.17.0-alpha, Threading.Interprocess 0.18.0-alpha, Threading.Testing 0.9.2-alpha. Interprocess requires exactly its own
family's Threading, and reaches Compze's tests through Compze.Hosting, Tessaging and DbPool, so the tests can't run a newer
family while Compze's packages stay. DbPool's packages stay on the same versions; its specifications take the other
families' releases from here (DbPool main cb48807). Compze and DbPool move to the Threading family later, together, each as
a release of its own (`compze-owner-rep`, 2026-12-05).

## Compze.SystemCE: what consumers rely on, split from Compze.Internals.SystemCE

Compze.SystemBX since 2026-12-14, when Magnus decided that a bux is marked BX.

Not a family that moved whole: Magnus decided on 2026-12-10, on topic `088d0298ff9c4bf8853aa10467c27cac`, that what
consumers rely on of Compze.Internals.SystemCE becomes a stable family here, while Compze.Internals.SystemCE stays in Compze
as its internal kitchen sink, depending on this one. Magnus approved Compze's inventory on that topic:
each public type, whether it moved, and why.

- **Copied, not exported with history:** the types moved out of a package that stays, so `C-Export-ProjectsWithHistory`,
  which moves whole projects, didn't fit. Their history is in Compze's.
- **Their specifications came along** from Compze's Compze.Internals.SystemCE.Tests, and new ones cover what had none.
- **It depends on Compze.Contracts alone,** below Compze.Threading: `FailureGatherer` awaits with `ConfigureAwait(false)`.
- **What changed on the way** is in the package's CHANGELOG.md, 0.1.0-beta.
- **Not done:** Must, xUnitMatrix, Threading.Testing and the specification harness keep their copies of SystemCE helpers.
  Whether they take this family instead is a question of their own dependencies.

## What is left

An unreleased Threading.Interprocess design, Compze branch `interprocess-object-maps-its-file` (036f2e8fc), is ported here
as a later release of the family, 0.20.0-alpha.

## Moved out since

**The Threading families, 2026-12-19,** to an fproj of their own, `mlidbom/Compze.Threading`, owned by `threading-head`,
on Magnus's word on topic [Threading moves out of utilities](cloyt:topic?id=be020f14dd0845a8ba1dab6e058cd8cc). A move is
only a move: their versions stayed, Threading 0.31.0, Interprocess 0.32.0-alpha and Testing 0.29.0-alpha, and Must and
SystemBX's specifications take them as packages at those versions. What only Threading's specifications used of the
harness and the code policies left with them.

- **How the history went:** a clone of Utilities' main and its tags, rewritten by `git filter-repo --paths-from-file` to
  every file ever under the moving folders, and every earlier path a rename brought each of them from, found by
  `git -c diff.renameLimit=0 log --name-status -M --diff-filter=R`. Its 1178 commits reach back to 2017, and its tip held
  exactly the files Utilities' main held on those paths. The tags kept were the families' and their former package ids'.
- **Next:** Must, by Magnus's word on the same topic.
