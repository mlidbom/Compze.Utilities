# Changelog

All notable changes to Compze.xUnitBDD will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/).

## 0.19.2-beta

- **Internal only:** names that were clauses are nouns and verbs, as most .NET code names such things. Nothing changed for a
  consumer.
- Requires exactly Compze.xUnit 0.19.2-beta (was 0.19.1-beta).

## 0.19.1-beta

- **Fixed: after an attribute had run a fact on another thread, xUnit could continue on that thread.** When the task of an
  override of `ExclusiveFactAttribute.RunTestAsync` completed on a UI thread, as with the README.md's example for Avalonia,
  the facts that xUnit ran next, and the disposal of the class's fixtures, ran on the UI thread too. This included facts
  with `[XF]`, and what the class shares through `ISharesOneScenario`. Any of it that blocked while it waited for the UI
  thread would have deadlocked. Now xUnit continues on the thread pool, or in its own `SynchronizationContext` if it has
  one, also when the override throws.
  - **Who was affected:** only test projects with an attribute that overrides `ExclusiveFactAttribute.RunTestAsync`. In such a
    project, this could also affect classes without the attribute, if xUnit ran them after one that has it, and not in
    parallel with it.
  - **A workaround to delete:** an `await Task.Yield()` at the end of such an override, added to leave the UI thread, is no
    longer needed.
- Requires exactly Compze.xUnit 0.19.1-beta (was 0.19.0-beta).

## 0.19.0-beta

- **An attribute derived from `xUnitBDD.ExclusiveFactAttribute` can control how its facts run, such as on which thread.**
  Override the new method `ExclusiveFactAttribute.RunTestAsync(Func<ValueTask> runTest)`, which runs the whole test: the
  constructors, the test method and the disposal of the instance. For example, an attribute can run every fact that has it
  on a UI thread, constructors included, without a discoverer or a test case of its own.
  - **A mistake in the override fails the fact, saying so:** if it never runs the fact, runs it twice, is done before the
    fact is, or throws.
  - **The fixtures of the class are outside the method,** and so is the disposal of a scenario shared through
    `ISharesOneScenario`. The README.md and the method's documentation say more.
- **A fact with such a derived attribute that is declared on an abstract class fails with other advice:** to declare the fact in
  each derived class. Before, it said to make it a `[Fact]`, as it still does for an `[XF]`, but a `[Fact]` wouldn't run as
  the derived attribute has it run.
- Requires exactly Compze.xUnit 0.19.0-beta (was 0.18.1-beta).

## 0.18.1-beta

- **Fixed a memory leak: a scenario that has ended no longer keeps its parts in memory.** `xUnitBDD.SharedScenario` still
  referenced every part of the scenario after it had disposed them. When something that the class started outlived the class,
  such as a timer, a thread or a pooled database connection, it kept the `ExecutionContext` it was started in, which leads to
  xUnit's `TestContext`, to the class's `xUnitBDD.SharedScenario`, and so to every part. Now the scenario lets go of all its
  parts as it ends, also when disposing one of them fails. When nothing outlived the class, nothing leaked.
- **A call of `ISharesOneScenario.BuildOnce` or `ISharesOneScenario.RunOnce` after the scenario has ended fails with an
  `InvalidOperationException` that says so,** and builds and runs nothing. Before, it failed with an `ObjectDisposedException`
  about xUnit's `FixtureMappingManager`, or, if code had disposed the `xUnitBDD.SharedScenario` itself, could return a part
  that was already disposed.
- **A part that is still being built as the class finishes is disposed with the others:** the class waits until it is built.
  Before, nothing disposed it.
  - **What a consumer could notice:** a build that never finishes, started by a task that no fact waits for, now keeps the
    class from finishing. Before, the class finished without it.
- Requires exactly Compze.xUnit 0.18.1-beta (was 0.18.0-beta).

## 0.18.0-beta

- **Breaking** — The class fixture `xUnitBDD.ScenarioOfTheClass` is now `xUnitBDD.SharedScenario`.
- **Breaking** — Replace `ISharesOneScenario.Once(action)` with `ISharesOneScenario.RunOnce(action)` for synchronous setup.
- **Breaking** — Replace `ISharesOneScenario.Once<TPart>(built)` with `ISharesOneScenario.BuildOnce<TPart>(build)`
  to share a result. Change any `built:` argument labels to `build:`.
- Requires exactly Compze.xUnit 0.18.0-beta (was 0.17.0-beta).

## 0.17.0-beta

- **Internal only:** its own conveniences for xUnit's and the BCL's types are marked BX, our mark for a bux. Nothing changed for a
  consumer.
- Requires exactly Compze.xUnit 0.17.0-beta (was 0.16.0-beta).

## 0.16.0-beta

- `ISharesOneScenario.Once(Action)` runs a synchronous setup step that returns nothing once per class and matrix combination. The caller's file and line and the action's method identify the step. If it throws, later calls rethrow the original exception.
- Requires exactly Compze.xUnit 0.16.0-beta (was 0.15.0-beta).

## 0.15.0-beta

- **`ISharesOneScenario`: a class's scenario built once for all of its facts.** xUnit makes a new instance of a class for each of its facts, so what the constructors set up is set up again for each. A class that implements `ISharesOneScenario` builds each part of its scenario with `ISharesOneScenario.Once(() => ...)` as its first fact is set up, and the facts after it get the same parts. The scenario ends as xUnit finishes the class, however many of its facts ran: each part that is disposable is disposed, the last built first, and for a part that is a task, built asynchronously, what it completed with, once it has. A part that throws as it is built fails every fact of the class with its exception, and isn't built again. Each class has a scenario of its own, a nested class that derives from one included, and facts that run in parallel wait for the part one of them builds. Under Compze.xUnitMatrix, each combination has a scenario of its own, shared by the facts that run under it, and all of them end as the class finishes. It is an xUnit class fixture, `ScenarioOfTheClass`. The README has a section on it.
- **Requires exactly Compze.xUnit 0.15.0-beta** (was 0.14.0-beta), as it uses its internals.

## 0.14.0-beta

- **An `[XF]` declared on an abstract class fails with a reworded message,** the same as a matrix theory's of Compze.xUnitMatrix there, naming the attribute as written. It still says to make it a `[Fact]`. Nothing else changed.
- **Requires exactly Compze.xUnit 0.14.0-beta** (was 0.13.0-beta), as it uses its internals.

## 0.13.0-beta

- **Released from its own repository now, [mlidbom/Compze.Utilities](https://github.com/mlidbom/Compze.Utilities),** where it moved from Compze's with its history.
- **Released together with Compze.xUnit, Compze.xUnitBDD and Compze.xUnitMatrix, at one version,** whatever changed: the version jumps to the family's.
- **Requires exactly Compze.xUnit 0.13.0-beta** (was 0.3.0-alpha or newer), as it uses its internals.

## 0.8.0-beta

- **An `[XF]` declared on an abstract class fails, instead of silently never running:** an `[XF]` runs only in the class that declares it, and xUnit never runs an abstract class, so such a fact ran in no class at all, and nothing said so. Now each class derived from the abstract class lists the fact as a test that fails, saying to make it a `[Fact]`, which runs in every derived class.
  - **What a consumer could notice:** facts that never ran now fail, once in each derived class, until each is made a `[Fact]` or moved to a class that isn't abstract.

## 0.7.0-beta

- **Targets .NET 11 (`net11.0`) instead of .NET 10, and is compiled with runtime async:** the runtime, instead of state machines the compiler generates, suspends and resumes its async methods, so live stack traces show the real call chain. An application that uses this version must target .NET 11.
- **Requires newer minor versions of other Compze packages:** Compze.xUnit 0.3.0-alpha (was 0.2.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.6.0-beta

### Changed
- Requires xUnit.net v3 4.0 or later (below 5.0). xUnit.net 4.0 changed the extensibility API in ways that are not
  binary compatible with 3.x, in either direction: 0.5.1-beta fails at runtime under xUnit.net 4.x, and this version
  fails under xUnit.net 3.x. Projects still on xUnit.net 3.x should stay on 0.5.1-beta.

## 0.5.1-beta

- The visibility sweep reaches this package: non-public machinery moves below `_internal`/`_private` namespace sections — the markers that replaced the old `Internal`/`Private` spelling — and types and members are narrowed to the least visibility that compiles.

## 0.5.0-beta

- Initial release
