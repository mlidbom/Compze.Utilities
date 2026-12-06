# Building, testing and releasing

## Build and test

```powershell
dotnet build Compze.Utilities.slnx       # zero warnings: read the count it ends with
dotnet test Compze.Utilities.slnx --no-build
```

Performance specifications (the harness's `TimeAsserter`) read two environment variables: `COMPOSABLE_PERFORMANCE_TESTS_STRESS_TEST_ONLY`
set to `true` runs them as stress tests, their time limits not asserted, and `COMPOSABLE_MACHINE_SLOWNESS` multiplies the limits. CI
sets them to `true` and `5.0`; a plain local `dotnet test` sets neither, and enforces the limits as written.

## CI

`.github/workflows/ci.yml` runs on pushes to main and pull requests: the build and every specification, on Linux in
Release and on Windows in Debug. A push to another branch starts none: `gh workflow run ci.yml --ref <branch>` does.

## Releasing a family

A merge to main that changes a family's package is released, as in Compze.

1. **Prepare on the work branch** after its last merge of main: raise the family's `Version` in `ReleaseFamilies.props`,
   minor by default, and give each of its packages' CHANGELOG.md a section `## <version>`, saying what changed for a
   consumer of that package. Every package of the family is released at that version, whatever changed.
2. **Verify:** zero warnings; every specification; a CI run of the commit.
3. **The go:** send `compze-owner-rep` the SHA, the family and version, and the evidence. On its go, fast-forward main to
   the SHA, push main, then push the tag `<family>/v<version>` on it. The tag starts `.github/workflows/publish.yml`,
   which checks that a CI run of the commit passed, packs the family, checks it (`.github/scripts/check_the_release.py`)
   and runs the binding check against the newest published Compze packages (`.github/scripts/binding_check.py`), then
   publishes to the shared feed and nuget.org, and makes the GitHub release once the shared feed serves the version,
   with the binding check's record of the versions it checked, which Compze's upgrade report reads.
4. **Follow it:** tell `compze-owner-rep` when the shared feed serves the version and when nuget.org has it.

A family that depends on another family's package needs that version published first: the release check refuses a
dependency that no feed serves.
