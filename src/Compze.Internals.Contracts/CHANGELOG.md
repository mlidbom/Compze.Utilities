# Changelog

All notable changes to Compze.Internals.Contracts, named Compze.Contracts up to 0.8.0, will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/).

## 0.9.0

- **Breaking: the package is Compze.Internals.Contracts now, and was Compze.Contracts.** It is for Compze's internal use, and not
  recommended for direct use. Compze.Contracts 0.8.0 is that package's last release. The two are different assemblies with
  different namespaces, so both can be loaded in one process, and your code can move when it suits you. To move:
  1. **Replace your references** to Compze.Contracts with ones to Compze.Internals.Contracts.
  2. **Replace `Compze.Contracts` with `Compze.Internals.Contracts` everywhere in your code:** in `using`, `using static` and
     `global using` directives, and where a name is written in full. Then search for `Compze.Contracts` once more: while another
     package, such as Compze.Threading, still brings it in, code that you missed compiles, and goes on using the old package.
     Code that imports both namespaces gets CS0121 or CS0229 for an ambiguous call, or CS1929 where it takes `Contract` from the
     one and the extension methods from the other.
  3. **Correct each `Assert` that no longer compiles,** as described below. Each is a message that was reported as the condition.
  4. **Look at code that names an assertion's exception,** such as a specification that expects a `StateAssertionFailedException`.
     If another library throws it, its type is that of the package that library was built on. Name the .NET exception
     that both derive from instead: `InvalidOperationException` for `Contract.State`, `ArgumentException` for
     `Contract.Argument`. A `catch` that names the wrong one of the two compiles, and catches nothing.
- **Breaking: an `Assert` no longer takes a plain string as its message.** `Assert(found, "No such user")` compiled, and reported
  the message as if it were the condition: `State.Assert(No such user)`. So did a string variable, and an interpolated string
  joined with a plain one, as in `$"No user {id}. " + "Create it first."`, which was also made on every call. None of them compiles
  now: the compiler reports CS9205 or CS1620, or CS1503 after several conditions.
  - Write one interpolated string, `$"No such user"`, a raw `$"""` one if the message is long, or a lambda. An interpolated string
    with no values in it is the message now, where it was reported as the condition before.
  - An `Assert` of several conditions takes no message, as before. Assert the condition that has one by itself.
  - If you pass a condition's text yourself, name the parameter: `Assert(found, expression1: text)`.
  - What does this is a parameter after the conditions, of the new type `ConditionOnly`, which code never passes.
- **Breaking: the classes that hold the extension methods have new names.** Only code that names one is affected, and little does,
  since a call names the method: `BoolAssert` is `ConditionAssertions`, `TNotNull` is `NotNullAssertions`, `TStructNotDefault` is
  `NotDefaultAssertions`, `IDisposableNotDisposed` is `NotDisposedAssertions`, `StringNotNullOrEmpty` is
  `StringNotNullOrEmptyAssertions`, `StringNotNullEmptyOrWhitespace` is `StringNotNullEmptyOrWhitespaceAssertions`, and `TAssertions`
  is `PipeAssertions`.
- **Fixed: ReSharper and Rider no longer report "Possible multiple enumeration" for a sequence that is checked with `NotNull`,** or with
  `_assert()`, and then used once.

## 0.8.0

- **`Assert(condition, $"…{value}")`: a message written as an interpolated string is formatted only when the assertion fails.** A passing assertion allocates nothing, whatever values the message holds, where the lambda `() => $"…{value}"` costs a closure and a delegate on every call, 88 bytes for one capturing three values. The lambda overload stays, for a message that takes real work.

## 0.7.3

- **Released from its own repository now, [mlidbom/Compze.Utilities](https://github.com/mlidbom/Compze.Utilities),** where it moved from Compze's with its history.
- **A `NotDefault` check that passes allocates nothing.** It boxed the default value of the checked type: 24 bytes for each value checked.

## 0.7.2

- When an `Assert` given a message factory fails, the exception's message is the factory's message as written. It was wrapped as if it were a code expression, such as `Argument.Assert(The tokenizer gives no part of speech that is …)`.

## 0.7.1

- `TAssertions.True`'s documentation described a null check. It now describes the assertion it documents: throws when the value is false, returns the value on success.

## 0.7.0

- Internal refactoring; updated for the restructured Compze package layout.

## 0.6.0

### Changed

Major refactorings preparing for 1.0.0:
