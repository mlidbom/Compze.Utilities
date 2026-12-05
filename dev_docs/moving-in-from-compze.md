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
| Compze.Threading | | | |

- **xUnitMatrix** depends on xunit alone: `Lazy<T>` and `ConfigureAwait(false)` where it used Compze.Threading's, and a
  copy of SystemCE's `CartesianProduct`.
- **Contracts' `NotDefault`** no longer boxes the default value; its timing specification became one that a passing check
  allocates nothing.
- **Must** has copies of the SystemCE conveniences it used: `StringCE`, `TypeCE`, `EnumCE`, `LambdaExpressionCE`, and
  `DeclaredTypeCE` with `DeclaredTypeOf<T>` and `ComparisonOperatorsOf<T>`, which keep its failure messages as they were.
- **The code policies** are copies of Compze's generic ones, in `test/Compze.Utilities.Tests.CodePolicies`.

## What is left

**The Threading family** (Compze.Threading, Compze.Threading.Interprocess, Compze.Threading.Testing):

- **Its version:** above each package's, so 0.19.0-alpha: Threading.Interprocess released 0.18.0-alpha from Compze on
  2026-12-05.
- **Former package ids** whose tags come along: Compze.Threading.Internal, Compze.Utilities.SystemCE.ThreadingCE,
  Compze.Utilities.SystemCE.ThreadingCE.Testing, Compze.InterprocessObject. Check each against the rename history first.
- **Its specifications** need a harness here: DbPool's, `test/Compze.DbPool.Tests.Infrastructure` in
  mlidbom/Compze.DbPool, holds copies of most. What they use of Compze's code, from `C-Get-AssemblyUses` on 2026-12-05:
  - **Compze.Tests.Infrastructure:** `UniversalTestBase`, `SpecificationTaskCE` (`AwaitCompletionWithinAsync`,
    `CompletesWithinAsync`), `IntentionalSpecificationException`, `EveryThreadPoolThreadHeld.Run`,
    `ExplicitTestInAChildProcess`, `ManagedAllocation.BytesAllocatedBy`, `TemporaryDirectory`,
    `TaskTimeoutDiagnosticsCE.WaitAsyncDumpingTheProcessOnTimeout`.
  - **Compze.Internals.Testing:** `TimeAsserter.Execute` and `ExecuteThreaded`, `StopwatchCE`.
  - **SystemCE:** `TimeSpanCE.Milliseconds` and `Seconds`, `EnumerableCE.ForEach` and `Through`, `TaskCE.RunAsync`,
    `RunOnDedicatedThreadAsync`, `WaitUnwrappingException`, `ResultUnwrappingException`,
    `TaskCEExceptionHandling.WithAggregateExceptionsAsync`; and SystemCE's own async locks, in the specifications that stay
    in Compze (below).
- **Threading and Threading.Interprocess use nothing of Compze's** any more: Interprocess's SystemCE reference goes.
- **Specifications of SystemCE's own types** in Threading.Specifications stay in Compze: `AsyncLockCE_specification`,
  `ThrowOnReentrancyAsyncLock_specification`, `A_reentrant_async_lock`, `A_throw_on_reentrancy_async_lock`. Compze's
  switch moves them to Compze.Internals.SystemCE.Tests.
- **Threading.Testing** copies SystemCE's `TaskCE.RunAsync`, `RunOnDedicatedThreadAsync` and `ThreadPoolCE.DescribeState`,
  drops its log lines and so Compze.Internals.Logging, and drops `IThreadGate.FailTransactionOnPreparePostPassThrough`.
  Its callers in Compze's tests write `SetPostPassThroughAction(_ => Transaction.Current.FailOnPrepare(exception))`.
- **Threading.Interprocess** drops its Compze.Internals.SystemCE reference, if `caf()` was all it used.
- **Compze.Tests.Benchmarks'** three Threading benchmarks, `CafBenchmarks`, `LazyCEBenchmarks` and `MonitorBenchmarks`,
  move to a benchmarks project here.
- **Must** then references Compze.Threading as a project.

- **Held in Compze** by `compze-owner-rep` from 2026-12-05 18:48 until the Threading switch merges: src/Compze.Threading*,
  test/Compze.Threading.*, and the three Threading benchmarks. An unreleased Threading.Interprocess design, Compze branch
  `interprocess-object-maps-its-file` (036f2e8fc), is ported here after the move, as a later release of the family.
- **Compze's versions:** in `CompzePackagesFromOtherRepositories.props`, the projects under src/ keep the versions they were
  released with (Threading 0.17.0-alpha, Threading.Interprocess 0.18.0-alpha, Threading.Testing 0.9.2-alpha), the rest take
  the family's new release, as for Contracts, Unit and Underscore.

**DbPool** then takes its packages from here alone and drops its private copy of `caf()`: a DbPool release, on
`compze-owner-rep`'s go.
