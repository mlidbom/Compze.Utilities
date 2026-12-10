# Changelog

All notable changes to Compze.SystemCE will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/).

## 0.1.0-beta

- **The first release: the conveniences of Compze.Internals.SystemCE that are designed for every consumer, with an API kept stable.**
  Compze.Internals.SystemCE stays Compze's internal kitchen sink, whose API may change at any release. Coming from it, replace
  `Compze.Internals.SystemCE` with `Compze.SystemCE` in the usings of what moved:
  - **`using Compze.SystemCE;`:** the `*Ordinal` and `*OrdinalIgnoreCase` string methods, `ToLowerInvariantIntentional`, `Join`,
    `IntCE.ParseInvariant` and `ToStringInvariant`, the `TimeSpan` factories `Milliseconds()`, `Seconds()`, `Minutes()`, `Hours()`
    and `Days()`, `FailureGatherer`, `Environment.PhysicalCoreCount`, `Disposable`, `ScopedChange`, and `Through`, `Until` and `By`.
  - **`using Compze.SystemCE.CollectionsCE.GenericCE;`:** `ImmutableValueEqualityList<T>`, `ToImmutableValueEqualityList()`, and
    `DictionaryCE`'s `GetOrAdd`.
  - **`using Compze.SystemCE.LinqCE;`:** `CartesianProduct`.
  - **`using Compze.SystemCE.ReactiveCE;`:** `SimpleObservable<T>` and `Subscribe(onNext)`.
- **What changed on the way:**
  - **`Through`, `Until` and `By` moved from `Compze.Internals.SystemCE.LinqCE` to `IntCE`, with `using Compze.SystemCE;`,** where
    the other conveniences on `int` are.
  - **`Through` and `Until` end at the ends of `int`:** `0.Through(int.MaxValue)` ran forever, its counter wrapping around to
    `int.MinValue`, and `0.Until(int.MinValue)` went up to `int.MaxValue`.
  - **`By(0)` throws:** its sequence never moved, so `Through` and `Until` never ended.
  - **`GetOrAddDefault` is `GetOrAddNewValue`:** it adds a new value made by the parameterless constructor, never `default`.
  - **`SimpleObservable<T>` and `Disposable` are sealed,** and `SimpleObservable`'s type parameter is `T`.
  - **`FailureGatherer.RunEachAsync` and `RunAsync` await with `ConfigureAwait(false)`,** where they resumed on the thread pool
    through Compze.Threading's `caf()`: this package depends on Compze.Contracts alone. A step after one that completed
    asynchronously starts on the thread that completed it.
