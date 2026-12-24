# Compze.Internals.Contracts

For Compze internal use only. Do not take a direct dependency on this package.

The runtime assertions that Compze's packages check preconditions, invariants and state with. It was Compze.Contracts up to
0.8.0:
[its changelog](https://github.com/mlidbom/Compze.Utilities/blob/main/src/Compze.Internals.Contracts/CHANGELOG.md) says how to
move.

**A failed assertion means a bug. Its exceptions are not for catching:** fix the code that broke the assertion.

| Assertion | What it checks | Throws |
|---|---|---|
| `Contract.Argument` | the arguments of the current method | `ArgumentAssertionFailedException`, an `ArgumentException`, or `ArgumentNullException` for a null |
| `Contract.State` | the current state of `this` | `StateAssertionFailedException`, an `InvalidOperationException` |
| `Contract.Invariant` | what must always be true of `this` | `InvariantAssertionFailedException` |
| `value._assert()` | a value in an expression, which it returns | `AssertionFailedException` |

## Asserting

```csharp
using Compze.Internals.Contracts;
using static Compze.Internals.Contracts.Contract;

Argument.NotNull2(from, to).Assert(amount > 0);
State.NotDisposed(_disposed, this);
```

The assertions chain, and the exception's message is the assertion as written, such as `Argument.Assert(amount > 0)`.

## A message of your own

```csharp
State.Assert(user.IsActive, $"The user {user.Id} is not active");   // formatted only if the assertion fails
State.Assert(found, () => DescribeWhatIsMissing());                 // for a message that takes real work
```

No other string compiles as a message: not a variable, a plain `"…"`, nor parts joined with `+` of which one isn't
interpolated. Write one interpolated string, also for a message with no values in it, or a raw `$"""` one if it is long.

An `Assert` of several conditions takes no message. It reports the condition that failed.

## In an expression

```csharp
var connection = GetConnection()._assert().NotNull();
var name = GetName()._assert(it => it.Length > 0);
var id = GetId()._assert(it => it != Guid.Empty, it => $"Invalid id: {it}");
```

## Assertions of your own

Every assertion is an extension method, of `ContractAsserter` or of `PipeAssertTarget<T>`, and so are yours:

```csharp
extension(ContractAsserter @this)
{
   public ContractAsserter IsValidEmail(string? value, [CallerArgumentExpression(nameof(value))] string expression = "")
   {
      if(!value.IsValidEmail()) @this.ThrowFailed(expression);   // "Argument.IsValidEmail(userEmail)"
      return @this;
   }
}

public static string IsValidEmail(this PipeAssertTarget<string?> @this)
{
   if(!@this.Value.IsValidEmail()) @this.ThrowAssertionFailed();   // "GetUserEmail()._assert().IsValidEmail()"
   return @this.Value!;
}
```

## License

Apache-2.0
