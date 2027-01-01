# Changelog

All notable changes to Compze.Must will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/).

## 0.23.1

- **Fixed: `BeExactType` and `BeAssignableTo` threw a `NullReferenceException` on a `null` value.** They now fail it as the other
  assertions that need a value do, with a message that shows the assertion and says that the value was `null`, such as
  `exception was null, so BeExactType<IOException> had no value to check.`

## 0.23.0

Nothing changed in Compze.Must's API or its failure messages. One dependency did:

- **Requires Compze.Threading 0.33.0** (was 0.31.0), so Compze.Must no longer brings in Compze.Contracts, only
  Compze.Internals.Contracts. Code that uses Compze.Contracts without referencing it no longer compiles: reference Compze.Contracts
  0.8.0 yourself, or move your code to Compze.Internals.Contracts, whose
  [changelog](https://github.com/mlidbom/Compze.Utilities/blob/main/src/Compze.Internals.Contracts/CHANGELOG.md) says how.
- **If you use Compze.Threading yourself,** or Compze.Threading.Interprocess or Compze.Threading.Testing, this upgrade raises it past
  the breaking changes of 0.32.0 and 0.33.0:
  [its changelog](https://github.com/mlidbom/Compze.Threading/blob/main/src/Compze.Threading/CHANGELOG.md) says what to change, and
  which versions of the other two to take with it.

## 0.22.0

Nothing changed in Compze.Must's API or its failure messages. One dependency did:

- **Requires Compze.Internals.Contracts 0.9.0, which replaces Compze.Contracts.** If your specifications use Compze.Contracts and got
  it only through Compze.Must, they compile as long as Compze.Threading, which Compze.Must also requires, brings it in. Don't count on
  that: reference Compze.Contracts 0.8.0 yourself, or move your code to Compze.Internals.Contracts, whose
  [changelog](https://github.com/mlidbom/Compze.Utilities/blob/main/src/Compze.Internals.Contracts/CHANGELOG.md) says how. The two work
  side by side.

## 0.21.0

- **Breaking** — In custom assertions, replace `AssertionPrimitive.RunAssertionThatANullValueFails` with
  `AssertionPrimitive.RunAssertionRequiringValue`. A null subject still fails before the predicate runs.
- `MustActions.ThrowAsync` now works with both Compze.Threading 0.31.0 and 0.32.0. Upgrade to Compze.Must 0.21.0
  before moving to Compze.Threading 0.32.0. Earlier versions reference an awaitable that 0.32.0 renames.
- **Requires Compze.Threading 0.31.0 or later** (was 0.29.0). Its changelog applies to this upgrade as well.

## 0.20.0

- **Built against Compze.Threading 0.29.0, Compze.Underscore 0.8.0 and Compze.Unit 0.8.0,** whose `Unit` is in the root
  namespace `Compze` (was `Compze.SystemCE`). Nothing changed in Compze.Must's API, but code compiled against 0.19.0 must be
  rebuilt.
- **Requires Compze.Threading 0.29.0, Compze.Underscore 0.8.0 and Compze.Unit 0.8.0 or later** (were 0.28.0, 0.7.0 and 0.7.0).
  Their changelogs apply to this upgrade as well.

## 0.19.0

- The Compze.Must API is settled. This release drops the pre-release marker. Until 1.0, a minor version may still introduce a breaking API change.
- Requires Compze.Threading 0.28.0, Compze.Underscore 0.7.0 and Compze.Unit 0.7.0 or later. All package dependencies now have versions without a pre-release marker.

## 0.18.0-alpha

- **`Must(predicate)`: any check, at the start of a chain.** `items.Must(it => !it.Contains(item))` is the check `items.Must().Satisfy(it => !it.Contains(item))` makes, in one call. It takes `Satisfy`'s optional `failureMessage`, enumerates a lazy sequence once as `Satisfy` does, and returns the context, so assertions chain after it. Its failure shows the code as written, `items.Must(it => !it.Contains(item))`, then the value. `Satisfy` stays, for the middle of a chain, such as after `NotBeNull()`, `BeAssignableTo<T>()` or `Must(serialization: …)`.
  - The compiler tells it from `Must(serialization: …)` by what the lambda returns, a bool or serialization rules, with or without the parameter's name. A lambda that would compile as either is ambiguous, such as `flag.Must(it => it)` on a `bool`, which `flag.Must().BeTrue()` says better.
  - The README and the doc comments lead with it, where they pointed to `Satisfy` for a check no assertion makes.
- **Requires a newer minor version of Compze.Contracts:** 0.8.0 (was 0.7.3). Upgrading to this version upgrades Compze.Contracts too, so its changelog applies to this upgrade as well: 0.8.0 adds an `Assert` overload whose message, written as an interpolated string, is formatted only when the assertion fails.

## 0.17.0-alpha

One change below can break code of yours: it is marked **Breaking**.

- **Fixed: `DeepEqual`, `Be`, `NotBe`, `SequenceEqual` and `Satisfy` could check one reading of a value and show another.** Given a value that reads differently each time, such as a lazy sequence whose elements differ from one enumeration to the next, or a getter that makes a new value each time, a failure message could contradict the check, or its diff the JSON below it:
  - `DeepEqual` and its variants compared one serialization of each value and showed a second below the diff. They now show the JSON they compared, and serialize each value once, so a lazy sequence is enumerated once.
  - `Be`, `NotBe` and `SequenceEqual` serialized each value once for the diff and again for the JSON below it. Each part of their failure messages now shows one reading of each value, and a value's `ToString()` is called once.
  - `Satisfy` handed the predicate a lazy sequence, and its failure message, your custom one too, enumerated it again, so it could show elements that satisfy the predicate. It now enumerates a lazy sequence once, into an array, as the collection assertions do, where an array can stand in for the value: where the value is declared as an `IEnumerable<T>` of its elements, or as `object`. The predicate, the failure message, the assertions chained after it and the returned context's `Actual` all use that array. A lazy sequence declared as a type no array is, such as an `IOrderedEnumerable<T>` or its own class, reaches the predicate as it is, as before.
  - **Breaking: `Satisfy` enumerates such a sequence whole, so it no longer returns on an endless one,** where a predicate that read only its first elements did before. Give it a finite sequence, such as the endless one's first elements by `Take`. The predicate also sees the array, not the sequence's own object.
  - **`DeepEqualPublic` and `DeepEqualInternal` failures show the members they compared,** where they showed every member below the diff. For any other value that reads the same each time, the messages are as before.
- **Fixed: a failure of `DeepEqualPublic`, `DeepEqualInternal` or `DeepEqualPrivate` named the failing call `DeepEqual`.** Each now names itself.

## 0.16.0-alpha

Two changes below can break code of yours: each is marked **Breaking**.

- **Fixed: a collection assertion could check a lazy sequence on one enumeration and show it from another.** `HaveCount`, `BeEmpty`, `NotBeEmpty`, `Contain`, `SequenceEqual` and `ContainExactlyInAnyOrder` enumerated a sequence that doesn't hold its elements, such as a LINQ query or an iterator method's sequence, once for the check and again for each part of a failure message, and the expected values likewise. A sequence whose elements differ from one enumeration to the next could then fail with a message that contradicts the check, such as "Expected count to be 2 but it was 2", and making the elements ran its side effects several times. Each now enumerates such a sequence once, into an array, and the check, the failure message, the assertions chained after it and the returned context's `Actual` all use that array.
  - **Failure messages show the array,** such as a `System.Int32[]`, where they showed the sequence's own type, such as a LINQ iterator's or your own class's.
  - **Breaking: the whole sequence is enumerated, so `BeEmpty`, `NotBeEmpty` and `Contain` no longer return on an endless sequence.** They stopped at the first element, or at the item, before, and now enumerate a lazy sequence whole even where the check needs only its first elements. Give them a finite sequence, such as the endless one's first elements by `Take`.
  - A collection or a string holds its elements, and is used as it is: nothing changes for them, and a set's own comparer still decides what it contains.
- **Breaking: requires a newer minor version of Compze.Threading, 0.27.0-alpha (was 0.24.1-alpha), which renamed two members of `LazyCE`.** Upgrading to this version upgrades Compze.Threading too, so its changelog applies to this upgrade as well: since 0.24.1-alpha it added `task.TryWaitAsync(waitTimeout)`, `Task.RunOnThreadPoolAsync`, `Task.RunOnDedicatedThreadAsync` and `ThreadPool.DescribeState()`, and 0.27.0-alpha renamed `LazyCE`'s `IsInitialized` to `IsValueCreated` and its `ValueIfInitialized()` to `ValueIfCreated()`, which breaks code of yours that reads them.
  - Code of yours that also references Compze.Threading.Interprocess needs it at 0.27.0-alpha: each version of it requires exactly its own family's Compze.Threading.

## 0.15.0-alpha

- **`ContainExactlyInAnyOrder`: a collection's contents, in any order.** `actual.Must().ContainExactlyInAnyOrder(expected)` passes when the collection holds each element of `expected` as many times as `expected` does, and nothing else, whatever the order of either. It compares elements as `SequenceEqual` does, by their own `Equals`, so a set's own comparer doesn't decide. Its failure shows what `expected` holds that the collection lacks, in `expected`'s order, and what the collection holds that `expected` lacks, in the collection's order, then both: no more sorting both sides before `SequenceEqual`, nor reading two sorted lists to see what differs. Like the other collection assertions, it takes its element type from the collection, fails a `null` collection, and throws an `ArgumentNullException` for a `null` `expected`. It takes time in proportion to the product of the two collections' lengths.
- **Requires a newer minor version of Compze.Threading:** 0.24.1-alpha (was 0.20.0-alpha). Upgrading to this version upgrades Compze.Threading too, so its changelog applies to this upgrade as well: what it added since 0.20.0-alpha is `caf()` for `await foreach`, and suppressions of CA2000 where `caf()` passes an object on. Nothing in its API that 0.20.0-alpha had changed.
  - Code of yours that also references Compze.Threading.Interprocess needs it at 0.24.1-alpha: each version of it requires exactly its own family's Compze.Threading.

## 0.14.0-alpha

- **Requires a newer minor version of Compze.Threading:** 0.20.0-alpha (was 0.17.0-alpha). Upgrading to this version upgrades Compze.Threading too, so its changelog applies to this upgrade as well: its API is the same as in 0.17.0-alpha. Nothing else changes in Compze.Must.
  - Code of yours that also references Compze.Threading.Interprocess needs it at 0.20.0-alpha: each version of it requires exactly its own family's Compze.Threading, and 0.18.0-alpha requires 0.17.0-alpha.

## 0.13.0-alpha

- **Released from its own repository now, [mlidbom/Compze.Utilities](https://github.com/mlidbom/Compze.Utilities),** where it moved from Compze's with its history.
- **No longer depends on Compze.Internals.SystemCE:** the few conveniences it used are its own now. Nothing else changes for you.
- **Requires newer patch versions of other Compze packages:** Compze.Contracts 0.7.3 (was 0.7.2), Compze.Underscore 0.6.1-beta and Compze.Unit 0.6.1-beta (were 0.6.0-beta). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.12.1-alpha

- **Awaits through `caf()` from Compze.Threading,** where it moved from Compze.Internals.SystemCE. Code of yours that calls `caf()` needs `using Compze.Threading.Tasks;` once this upgrade brings the new Compze.Internals.SystemCE. Nothing else changed.
- **Requires newer minor versions of other Compze packages:** Compze.Internals.SystemCE 0.19.0-internal (was 0.17.0-internal), Compze.Threading 0.17.0-alpha (was 0.15.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.12.0-alpha

- **Fixed: failure messages now show a value's members in ordinal order in every culture.** Previously the current culture determined their order. In expected messages that show both properties starting with `A`–`Z` and fields starting with `_`, those properties now come before those fields.

## 0.11.0-alpha

- **Fixed: `DeepEqual` passed on two values that differ only in a private field of a base class.** Must read the fields .NET's `Type.GetFields` gives, which leaves those out. It now reads every field of a value, those each base class declares included, so `DeepEqual` compares them and failure messages show them; `DeepEqualInternal` and `DeepEqualPublic` still leave private fields out. The field that holds the value of a base class's private auto-property is written under the auto-property's name.
- **Fixed: Must could serialize no value of a type with a field that hides a base class's field of the same name,** such as `System.Text.OSEncoding`, whose own `_codePage` hides `Encoding`'s: Newtonsoft threw "An item with the same key has already been added". The hidden field is now written qualified with the name of the class that declares it, such as `"Encoding._codePage"`, and so is a field that a property of a subclass hides.
- **Fixed: `DeepEqual` on a value whose JSON is immense could run for hours, or never finish.** It compared all of both values, however long their JSON, and Must writes an object by every path that leads to it, so the JSON of a graph whose objects are shared by many others can be immense without the graph being large. `DeepEqual` now stops at 10,000,000 characters, as failure messages do, and fails, saying it could not compare the values because a value's JSON grows longer than Must serializes, and where it stopped. So values whose JSON is longer than that, which `DeepEqual` compared before, however slowly, now fail it. What it compares, and the JSON it compares, are unchanged.
  - The message that says JSON grows too long, in any assertion's failure, now reads "The value's JSON grows longer than Must serializes", without "for a failure message".

## 0.10.0-alpha

- **`Be` passes on two `double.NaN`s, or two `float.NaN`s,** as `Equals` and `CompareTo` find them equal. It failed on them, as their `==` operator says no, as IEEE 754 has it: so a value computed as NaN couldn't be specified with `Be`. A NaN and a number, or a `double.NaN` and a `float.NaN`, still fail.
- **Fixed: a failing assertion on a value that held a `Thread` could run for over ten minutes before it failed,** serializing all the thread leads to: its execution context holds whatever any code put in an `AsyncLocal<T>`, the test framework's machinery included. A failing assertion now always fails promptly:
  - A thread is written as its id, its name and its state, such as `(thread 17 named 'Worker': Background, WaitSleepJoin)`.
  - An execution context is written as the marker `(execution context)`. Many objects capture one, such as each callback registered with a `CancellationTokenSource`: a value holding one with a single callback wrote over ten million characters of the test framework's test cases.
  - JSON for a failure message stops at 10,000,000 characters, and the message says the value's JSON grows longer than that, and where Must stopped, in place of the JSON. Must writes an object by every path that leads to it, so a graph whose objects are shared by many others could take forever. `DeepEqual` still compares all of both values, however long their JSON.
- **Fixed: `Be` on two values that print the same but differ in type said "Expected 1 but got 1".** `someLong.Must().Be(1)` now leads with the types that tell them apart: `Expected 1 (System.Int32) but got 1 (System.Int64)`.
- **Requires newer minor versions of other Compze packages:** Compze.Internals.SystemCE 0.17.0-internal (was 0.16.0-internal), Compze.Threading 0.15.0-alpha (was 0.14.1-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.9.3-alpha

- **Internal: built against Compze.Internals.SystemCE 0.16.0-internal, whose `caf()` resumes on the thread pool,** which this version requires. The version before fails at runtime against that SystemCE, whose `caf()` returns an awaitable of Compze's own.
- **Requires newer minor versions of other Compze packages:** Compze.Internals.SystemCE 0.16.0-internal (was 0.10.0-internal), Compze.Threading 0.14.1-alpha (was 0.13.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.9.2-alpha

- **Fixed: `Be` threw on two equal tuples holding an item that can't be compared.** A `ValueTuple` or a `Tuple` implements `IComparable` whatever its items, and its `CompareTo` throws an `ArgumentException`, "At least one object must implement IComparable", for an item that implements none, such as a class with value equality alone. `Be` now compares a tuple with `CompareTo` only when each of its items can be compared, and by its equality alone otherwise. Equal tuples holding the same instances passed before, which hid the bug until a tuple held an equal but distinct instance, such as one read back from a file.
- **Requires newer minor versions of other Compze packages:** Compze.Internals.SystemCE 0.10.0-internal (was 0.9.0-internal), Compze.Threading 0.13.0-alpha (was 0.12.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.9.1-alpha

- **The documentation says what to use for a check that no assertion makes:** `Satisfy`, which takes any predicate, and whose failure shows the predicate and the value. `Must()`, `IAssertionContext<T>`, each assertion class and the readme now say so.
- **Requires newer minor versions of other Compze packages:** Compze.Internals.SystemCE 0.9.0-internal (was 0.8.0-internal). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.9.0-alpha

- **Targets .NET 11 (`net11.0`) instead of .NET 10, and is compiled with runtime async:** the runtime, instead of state machines the compiler generates, suspends and resumes its async methods, so live stack traces show the real call chain. An application that uses this version must target .NET 11.
- **Requires newer minor versions of other Compze packages:** Compze.Internals.SystemCE 0.8.0-internal (was 0.6.2-internal), Compze.Threading 0.12.0-alpha (was 0.10.1-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.8.0-alpha

- **Breaking: the collection assertions take their element type from the subject.** `HaveCount`, `BeEmpty`, `NotBeEmpty`, `SequenceEqual` and `Contain` take the subject as an `IEnumerable<T>` of its element type, and return the context as one. So the expected values need no element type of their own: `SequenceEqual(["a", "b"])` on a `List<string?>` no longer warns CS8631, and `SequenceEqual([])`, expected values of a narrower type than the subject's elements, and values of several types compile, where they gave CS0411 or CS0311. What a consumer may meet: the assertions chained after one, and its `Actual`, see an `IEnumerable<T>`, not the subject's own collection type, such as a `List<T>`; a struct collection, such as an `ImmutableArray<T>`, reaches them through `.AsEnumerable()`, and a subject that is only a non-generic `IEnumerable` through `.Cast<object>()`; and `HaveCount`, `BeEmpty` and `NotBeEmpty` on a string return its characters, so string assertions can't follow them. Code compiled against an earlier version must be recompiled.
- **`Contain` is one assertion for every collection,** in place of its overloads for `HashSet<T>`, `ISet<T>`, `IReadOnlySet<T>` and `ReadOnlyCollection<T>`. A set's own comparer decides what it contains, as before, and now also for a read-only set that isn't an `ICollection<T>` when its static type is a plain `IEnumerable<T>`, which was searched by the default equality.
- **Fixed: on Windows, the failure messages of the released package showed a stray `RemoveLine` line,** where an assertion had no message part to show, and mixed lines ending in LF with lines ending in CRLF. Must's own text comes from raw string literals, which hold the line endings of the source files they were compiled from, and the released package is compiled on Linux. Every line of a failure message now ends in `Environment.NewLine`, whatever line endings the text it was made of had, a custom assertion's own text included.
- Fixed: two different multi-line strings whose lines end in LF are diffed line by line on Windows too, where they were diffed as one line of words; and a subject's expression that spans several lines loses the indentation its lines share whatever their line endings.
- `HaveCount`'s caller-filled parameter `predicateExpression` is named `countExpression`, for what it holds.

## 0.7.0-alpha

- **`RunAssertionThatANullValueFails`** joins `RunAssertion` as the extension point for a custom assertion that needs a value to check, such as one about a string's text. It accepts a subject declared nullable, fails a `null` value itself, so the predicate never sees one, and returns the context narrowed to the non-nullable type. Every built-in assertion that needs a value is now built on it.
- **A `null` subject's failure message says the assertion had no value to check:** `entry was null, so StartWith had no value to check.` Before, a `was null:` line among the values was the only sign.
- **A `null` expected value is a bug in the test, and throws an `ArgumentNullException` naming its expression,** where null can't be what anyone expects: the string `Contain`, `NotContain`, `StartWith` and `EndWith`, `SequenceEqual`, and `BeGreaterThan`, `BeGreaterThanOrEqualTo`, `BeLessThan` and `BeLessThanOrEqualTo`. Before, the string assertions and `SequenceEqual` threw .NET's own `ArgumentNullException`, naming .NET's parameter, and the comparisons compared with it: `"b".Must().BeGreaterThan(null)` passed, as .NET orders null before every string.

## 0.6.0-alpha

- **An assertion accepts its subject whatever nullability the subject is declared with.** On a subject declared nullable, such as a `string?` or a `List<T>?`, every assertion compiles without a nullable warning, and a `null` value simply fails it, or passes `BeNull` and `BeNullOrEmpty`. Before, `Be` with a string, `Contain`, `NotContain`, `StartWith`, `EndWith`, `HaveCount`, `BeEmpty`, `NotBeEmpty`, `SequenceEqual` and a collection's `Contain` warned on a nullable subject (CS8620 or CS8631), so specifications wrote `subject!.Must()`; and on a `null` value the string, collection and comparison assertions threw a `NullReferenceException` or an `ArgumentNullException` instead of failing.
- **An assertion that only a non-null value can pass returns a non-nullable context**, so its `Actual` and the assertions chained after it need no `!`: `Contain`, `NotContain`, `StartWith`, `EndWith`, `HaveCount`, `BeEmpty`, `NotBeEmpty`, `SequenceEqual`, a collection's `Contain`, `BeGreaterThan`, `BeGreaterThanOrEqualTo`, `BeLessThan`, `BeLessThanOrEqualTo`, `BePositive` and `BeNegative`, as `NotBeNull`, `NotBeNullOrEmpty` and `NotBeNullOrWhiteSpace` already did. `Be` keeps the nullability the subject is declared with.
- `NotBeNull` narrows a nullable value type to its underlying type: an `int?` becomes an `int`, which the assertions over `int` take, as in `flag.Must().NotBeNull().BeTrue()` on a `bool?`.
- `ReferenceEqual` and `NotReferenceEqual` take values declared nullable. Two nulls are the same instance.
- **Breaking:** `StringEqualityAssertions` is gone. `Be` on two strings is now `EqualityAssertions.Be`, which compares two strings ordinally and shows a diff of their text on failure, as the string overload did. Calls compile unchanged, but code compiled against an earlier version must be recompiled.
- **Requires newer minor versions of other Compze packages:** Compze.Internals.SystemCE 0.6.0-internal (was 0.5.0-internal). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.5.0-alpha

- **A failure message never fails.** When Must cannot serialize a value, the `AssertionFailedException` still carries the assertion's own message, and in place of the value's JSON it says what was thrown, while reading which member, at which path, and the configuration line that leaves the member out. Before, the serializer's exception replaced the assertion's message.
- **Nothing Must serializes can kill the test process any more.** Each of these did, taking every other test in the run with it:
  - A graph nested deeper than 1,000 levels: Must now stops there, or sooner where the thread's stack would run out, and reports it. The `MaxDepth = 32` setting meant to prevent this never applied to writing JSON, and is gone.
  - A getter throwing a few hundred levels down: Newtonsoft rethrew the exception at every level it unwound through, which overflowed the stack. Every error is now handled where it is thrown.
  - A delegate or a reflection object anywhere in the graph: serializing its members called the runtime's private getters, and one killed the process with a fatal CLR error (`0x80131506`). Delegates, methods, properties, fields, events, constructors, parameters, assemblies and modules are now written as a short description.
- A task is written as its status, its result once it has one, and its exception's message if it faulted. Reading the result of a task that never completed hung the test forever.
- Members nothing can read are left out instead of failing the serialization: indexers, properties without a getter, and pointer, by-ref and ref-like members such as `Span<T>`. Value tuples, `JsonElement` and `JsonNode` serialize as a result.
- A dictionary that implements only the generic `IDictionary<TKey, TValue>`, such as `JsonObject`, serializes; it threw an `InvalidCastException`.
- **Serialization rules for one assertion chain** go on the `Must` call, `actual.Must(serialization: it => ...)`, through `ISerializationConfig<TValue>`: `ExcludeMember` (by expression, or by declaring type and name for private members and unnameable types), `ExcludeType`, `SerializeAs` and `WithoutTypeNames`. They apply to the chain's failure messages and to `DeepEqual`.
- **Serialization rules for every assertion** go on `MustSerialization`, set once as the test assembly starts: `ExcludeType`, `ExcludeMember` and `SerializeAs`. A chain's own rules take precedence.
- **Breaking:** `DeepEqual`'s `config` parameter and `DeepEqualConfig` are gone; their rules moved to the `Must` call. `config => config.ExcludeMember(...)` becomes `.Must(serialization: it => it.ExcludeMember(...))`, and `IgnoreTypes()` becomes `WithoutTypeNames()`.
- Text too long for a failure message, longer than `MustSerialization.LongestTextShownInFull` (100,000 characters by default), is written to a file under the test assembly's output folder, `MustOutput`, and the message shows its start and the file's path.

## 0.4.1-alpha

- The assertion machinery moves below `_private` — the assertion context, the call-name reader, the diff generator and the invoking-must-throw extensions. The `Must` vocabulary itself is unchanged.
- The visibility sweep reaches this package: non-public machinery moves below `_internal`/`_private` namespace sections — the markers that replaced the old `Internal`/`Private` spelling — and types and members are narrowed to the least visibility that compiles.

## 0.4.0-alpha

- Move extension methods back to `Compze.Must` namespace.

## 0.3.0-alpha

- The assertion classes moved from the `Compze.Must` namespace to `Compze.Must.Assertions` — the namespace now matches the folder they always lived in. Consumers add `using Compze.Must.Assertions;` beside `using Compze.Must;`.

## 0.2.1-alpha

- First release under the new name. Previously published as [Compze.Utilities.Testing.Must](https://www.nuget.org/packages/Compze.Utilities.Testing.Must/).

## 0.2.0-alpha.1 *(as Compze.Utilities.Testing.Must)*

Refactoring.

## 0.1.0-alpha.3 *(as Compze.Utilities.Testing.Must)*

- Initial pre-release
