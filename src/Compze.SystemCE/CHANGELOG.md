# Changelog

All notable changes to Compze.SystemCE will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/).

## 0.3.0-beta

- **New: `T.TryParseInvariant(text, out result)` on every `IParsable<T>`,** the try-form of `ParseInvariant`, with
  `using Compze.SystemCE;`: `long.TryParseInvariant(text, out var count)`, `TimeSpan.TryParseInvariant(text, out var duration)`. It
  reads by the invariant culture, and returns false, not an exception, for text that holds no value of the type, null included.
- **New: `T.TryParseInvariant(text, styles, out result)` on every `INumberBase<T>`,** for numbers written in given `NumberStyles`:
  `int.TryParseInvariant(text, NumberStyles.HexNumber, out var id)`.
- Both take a nullable text and carry the nullability attributes of the BCL's `TryParse`, so the compiler knows the text isn't null
  when they return true, as it does after `TryParse`.

## 0.2.0-beta

Formatting and parsing by the invariant culture, for every type that can be formatted or parsed, so that the .NET analyzers' rule
CA1305, "Specify IFormatProvider", is answered by the method's sname instead of a `CultureInfo.InvariantCulture` at each call.

- **New: `Invariant($"…")`, an interpolated string with each value formatted by the invariant culture,** with
  `using static Compze.SystemCE.StringCE;`: `Invariant($"Waited {seconds:0.0} s")` is `"Waited 1.5 s"` on every machine. It allocates
  only the string, where `FormattableString.Invariant($"…")` also allocates a `FormattableString` and boxes each value, and takes a `+`
  of several interpolated strings as one. Its twin, `InCurrentCulture($"…")`, formats by the current culture, for text that people read.
- **New: `ToStringInvariant(format)` on every `IFormattable`,** such as the numbers, `DateTime` and `TimeSpan`, with `using Compze.SystemCE;`:
  `count.ToStringInvariant()`, `vendorId.ToStringInvariant("X4")`. Generic, so a value of a struct isn't boxed.
- **New: `T.ParseInvariant(text)` on every `IParsable<T>`,** a static member of the type, with `using Compze.SystemCE;`:
  `long.ParseInvariant(text)`, `DateTime.ParseInvariant(text)`.
- **New: `AppendInvariant($"…")` and `AppendLineInvariant($"…")` on a `StringBuilder`,** with `using Compze.SystemCE.TextCE;`: they
  append an interpolated string formatted by the invariant culture, and `AppendLineInvariant` a line terminator after it.
  `AppendInvariant` comes from Compze.Internals.SystemCE: replace `using Compze.Internals.SystemCE.TextCE;` with
  `using Compze.SystemCE.TextCE;`. It now formats into a pooled buffer, then copies that into the builder.
- **Breaking: `IntCE.ParseInvariant(text)` is `int.ParseInvariant(text)`.** `IntCE`'s `ToStringInvariant()` on an `int` is gone too,
  and the same call, `count.ToStringInvariant()`, now reaches the new one for every `IFormattable`, with no change at the call: a
  package compiled against 0.1.0-beta that calls it still runs. `IntCE` keeps its sequences: `Through`, `Until` and `By`.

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
