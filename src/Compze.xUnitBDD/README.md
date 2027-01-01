# Compze.xUnitBDD

**BDD-style specification testing for xUnit v3** — write nested, inheritable test classes that read like executable specifications.

## Tests that become an easy to read specification

Specifications are organized as nested classes where each level adds context. Namspaces + class names describe the scenario, test method names describe the expected results:

### In the Test Explorer or in reports this produces something like this:

```
OurApplication
└── Specifications
    └── UserAccounts
        └── Registration
            └── When_a_user_attempts_to_register
                ├── with_invalid_email
                │   ├── that_is_missing_the_at_sign
                │   │   ├── registration_is_rejected
                │   │   |── error_mentions_email
                |   |   └── error_mentions_at_character
                │   └── that_is_empty
                │       ├── registration_is_rejected
                │       └── error_mentions_required
                ├── with_invalid_password
                │   ├── that_is_too_short
                │   │   ├── registration_is_rejected
                │   │   └── error_mentions_password_length
                │   └── that_has_no_digit
                │       ├── registration_is_rejected
                │       └── error_mentions_digit
                └── with_all_valid_data
                    ├── registration_succeeds
                    ├── a_confirmation_email_is_sent
                    └── the_user_id_is_assigned
```


### Tests in this style look like this

```csharp
using Compze.Must;
using Compze.xUnitBDD;

namespace OurApplication.Specifications.UserAccounts.Registration;

public class When_a_user_attempts_to_register
{
   readonly RegistrationService _service = new();

   public class with_invalid_email : When_a_user_attempts_to_register
   {
      public class that_is_missing_the_at_sign : with_invalid_email
      {
         readonly RegistrationResult _result;
         public that_is_missing_the_at_sign() => _result = _service.Register("johndoe.com", "Secret123!");

         [XF] public void registration_is_rejected()  => _result.Succeeded.Must().BeFalse();
         [XF] public void error_mentions_email()       => _result.Error.Must().Contain("email");
         [XF] public void error_mentions_at_character()       => _result.Error.Must().Contain("@");
      }

      public class that_is_empty : with_invalid_email
      {
         readonly RegistrationResult _result;
         public that_is_empty() => _result = _service.Register("", "Secret123!");

         [XF] public void registration_is_rejected()  => _result.Succeeded.Must().BeFalse();
         [XF] public void error_mentions_required()    => _result.Error.Must().Contain("required");
      }
   }

   public class with_invalid_password : When_a_user_attempts_to_register
   {
      public class that_is_too_short : with_invalid_password
      {
         readonly RegistrationResult _result;
         public that_is_too_short() => _result = _service.Register("john@doe.com", "Ab1!");

         [XF] public void registration_is_rejected()     => _result.Succeeded.Must().BeFalse();
         [XF] public void error_mentions_password_length() => _result.Error.Must().Contain("at least 8");
      }

      public class that_has_no_digit : with_invalid_password
      {
         readonly RegistrationResult _result;
         public that_has_no_digit() => _result = _service.Register("john@doe.com", "SecretPassword!");

         [XF] public void registration_is_rejected()  => _result.Succeeded.Must().BeFalse();
         [XF] public void error_mentions_digit()       => _result.Error.Must().Contain("digit");
      }
   }

   public class with_all_valid_data : When_a_user_attempts_to_register
   {
      readonly RegistrationResult _result;
      public with_all_valid_data() => _result = _service.Register("john@doe.com", "Secret123!");

      [XF] public void registration_succeeds()       => _result.Succeeded.Must().BeTrue();
      [XF] public void a_confirmation_email_is_sent() => _result.ConfirmationEmailSent.Must().BeTrue();
      [XF] public void the_user_id_is_assigned()      => _result.UserId.Must().NotBe(Guid.Empty);
   }
}
```
note: We use our Must fluent assertion library in this code. You may want to check it out if you like our approach to testing...

Each `[XF]` test runs **exactly once** — in the class that declares it — even though child classes inherit parent members.

## Why do you need a separate library to do this?

xUnit runs every `[Fact]` it finds on a class, *including inherited ones*. So if you nest-inherit test classes in this way it causes an exponential *explosion* of redundant test executions and an unreadable specification. This makes BDD-style testing impractical.


### How context flows through inheritance

The key technique: each nested class **inherits from its parent**, gaining access to the shared setup (here, `_service`). Each level's **constructor** adds its own specific context — the "act" step in each scenario. Tests declared at that level assert the outcome. Because `[XF]` skips inherited tests, only the assertions *declared* in each class execute there.

## How it works

`[ExclusiveFact]` / `[XF]` is an xUnit v3 `[Fact]` with a custom discoverer. During discovery it compares the declaring type of the test method against the current test class. If they differ (i.e. the test was inherited), the test case is simply not emitted. No reflection hacks, no runtime skipping — just clean xUnit extensibility.

Put `[XF]` only on classes that aren't abstract. xUnit never runs an abstract class, so an `[XF]` declared on one would run nowhere. Instead, each class derived from it lists the fact as a test that fails, saying so. A fact meant to run in every derived class is a `[Fact]`.

## One scenario for all of a class's facts: `ISharesOneScenario`

xUnit makes a new instance of a class for each of its facts, so what the constructors set up is set up again for each fact. When that takes seconds, such as starting a server, and the facts only look at what was set up, a class can build it once for all of its facts instead:

```csharp
public class When_a_user_registers_with_valid_data : ISharesOneScenario
{
   readonly RegistrationResult _result;

   public When_a_user_registers_with_valid_data() =>
      _result = ISharesOneScenario.BuildOnce(() => new RegistrationService().Register("john@doe.com", "Secret123!"));

   [XF] public void registration_succeeds()        => _result.Succeeded.Must().BeTrue();
   [XF] public void a_confirmation_email_is_sent() => _result.ConfirmationEmailSent.Must().BeTrue();
   [XF] public void the_user_id_is_assigned()      => _result.UserId.Must().NotBe(Guid.Empty);
}
```

- **Use `ISharesOneScenario.BuildOnce(build)` to share a result.** The first fact to reach the call builds the part. Each later fact gets that same part. Each call site builds a part of its own.
- **Use `ISharesOneScenario.RunOnce(action)` for a synchronous setup step** such as `ISharesOneScenario.RunOnce(SeedDatabase)`. Every fact that reaches the call waits for the step to finish and receives its exception if it fails.
- **Implementing `ISharesOneScenario` promises that the facts change nothing in the scenario:** a fact that changed it would change it for the facts that run after it.
- **The scenario ends as xUnit finishes the class,** however many of its facts ran, as when a filter picks only some: each part that is disposable, or only asynchronously disposable, is disposed, the last built first. Then the scenario lets go of its parts, so that they can be freed even if something that the class started, such as a timer or a pooled database connection, outlives the class.
- **Nothing can use the scenario once it has ended:** a call of `ISharesOneScenario.BuildOnce` or `ISharesOneScenario.RunOnce` then, such as from a task that outlives the class, fails, saying that the scenario has ended.
- **A part can be built asynchronously.** Each fact awaits the task returned by `ISharesOneScenario.BuildOnce(() => StartTheServerAsync())`. As the scenario ends, what the task completed with is disposed, once it has completed.
- **A part that throws as it is built fails every fact of the class with its exception,** and isn't built again.
- **Each class has a scenario of its own.** A nested class that derives from one builds the parts its base class builds again, for its own facts, and then its own.
- **Facts that run in parallel** (xUnit's `ParallelMode.All`) wait for the part one of them builds.
- **Under [Compze.xUnitMatrix](https://www.nuget.org/packages/Compze.xUnitMatrix), each combination has a scenario of its own,** shared by the facts that run under it, since the constructors may build it from the combination. All of them end as the class finishes, so they live side by side: a scenario that takes what only one can have at a time, such as a fixed port, collides with itself under a second combination.
- **Build shared parts with `ISharesOneScenario.BuildOnce`.** Anything else a constructor builds is built again for each fact, and a shared part built from it retains what the first fact's constructor built.

For each class that implements `xUnitBDD.ISharesOneScenario`, xUnit creates a `xUnitBDD.SharedScenario` fixture as the class starts and disposes it as the class finishes.

## Running facts your own way: override `RunTestAsync`

Some facts can't run on just any thread: a specification that uses UI controls must create and use them on the UI thread. Derive an attribute from `ExclusiveFactAttribute` and override `RunTestAsync`, and every fact with that attribute runs the way you decide. Here on the UI thread of a headless [Avalonia](https://avaloniaui.net) application:

```csharp
[AttributeUsage(AttributeTargets.Method)]
public sealed class XFOnUIThreadAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
   : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
{
   static readonly HeadlessUnitTestSession Session = HeadlessUnitTestSession.StartNew(typeof(App));

   protected override async ValueTask RunTestAsync(Func<ValueTask> runTest) =>
      await Session.Dispatch(async () => { await runTest(); return true; }, CancellationToken.None);
}

public class When_a_text_box_is_created
{
   readonly TextBox _textBox = new();

   [XFOnUIThread] public void it_is_empty() => _textBox.Text.Must().BeNull();
}
```

- **`runTest` runs the whole test:** the constructors, the fact and the disposal of the instance.
- **The rest works as with `[XF]`:** the fact runs only in the class that declares it, and can use `ISharesOneScenario`, `Skip` and `Timeout`.
- **Call `runTest` once, and await it.** If the override never runs the fact, runs it twice, is done before the fact is, or throws, the fact fails, saying so. So a mistake in the override can't make facts pass that never ran.
- **`runTest` doesn't throw when the fact fails.** xUnit has recorded the failure, and reports it.
- **The fixtures of the class are outside it.** xUnit creates them before the facts and disposes them after the last one, on a thread it chooses. So what a class shares through `ISharesOneScenario` is built on your thread, but not disposed on it.
- **A thread to run facts on needs a `SynchronizationContext`,** as every UI thread has. Without one, .NET continues the fact on the thread pool after an `await`, and xUnit runs the whole of a fact that has a `Timeout` there.
- **A `Timeout` doesn't stop a fact that blocks the thread,** such as in a deadlock on the UI thread: the time is measured on that same thread.

## Key benefits

- **Reads like a specification** — class names are the context ("Given…", "When…", "And…"), method names are the assertions
- **No duplicated runs** — inherited tests are silently excluded at discovery time
- **Shared setup via constructors and inheritance** — each nested class adds context on top of the parent, just like BDD `context` blocks
- **Works with standard xUnit tooling** — Test Explorer, `dotnet test`, CI — everything sees a clean hierarchy
- **Zero ceremony** — swap `[Fact]` for `[XF]`, nest your classes, done
- **Expensive scenarios built once per class** — `ISharesOneScenario` builds what the facts look at once for all of them, and ends it as the class finishes
- **Facts on the thread they need** — derive an attribute, override one method, and a whole specification runs on the UI thread
- **xUnit v3 native** — built on the v3 extensibility APIs (`IXunitTestCaseDiscoverer`)

## Installation

```shell
dotnet add package Compze.xUnitBDD
```

Requires xUnit.net v3 4.0 or later. On xUnit.net v3 3.x, use version 0.5.1-beta.

## Related packages

| Package | Description |
|---------|-------------|
| [Compze.Must](https://www.nuget.org/packages/Compze.Must) | Fluent assertions (`Must().Be()`, `Must().Throw<>()`, etc.) |
| [Compze.Tessaging.Hosting.Testing](https://www.nuget.org/packages/Compze.Tessaging.Hosting.Testing) | Full integration testing infrastructure |
| [Compze.Utilities.Testing.DbPool](https://www.nuget.org/packages/Compze.Utilities.Testing.DbPool) | Database pool management for tests |

## License

Apache-2.0
