using Compze.xUnitBDD._private;
using Xunit;

namespace Compze.xUnitBDD;

/// <summary>
/// The scenario that all the facts of a class that implements <see cref="ISharesOneScenario"/> look at: the parts that the<br/>
/// class's constructors build with <see cref="ISharesOneScenario.BuildOnce{TPart}"/>, each built as the first fact is set up<br/>
/// and kept for the others. Under Compze.xUnitMatrix, the facts that run under one combination look at a scenario of<br/>
/// their own.
/// </summary>
/// <remarks>
/// xUnit makes one for each such class, as the class's fixture, as the class starts, and disposes it as the class finishes,<br/>
/// however many of its facts ran: then each part that is disposable is disposed, the last built first. For a part that is<br/>
/// a task, what it completes with is disposed, once it has.<br/>
/// Then it lets go of all its parts, so that they can be freed even if something the class started, such as a timer or a<br/>
/// pooled database connection, outlives the class: that references the scenario through xUnit's <see cref="TestContext"/>.
/// </remarks>
public sealed class SharedScenario : IAsyncDisposable
{
   readonly SharedResource<ScenarioParts> _parts = new(new ScenarioParts());
   bool _isDisposed;

   /// <summary>For xUnit, which makes one for each class that implements <see cref="ISharesOneScenario"/>, as the class starts.</summary>
   public SharedScenario() {}

   /// <summary>
   /// Ends the scenario as xUnit finishes the class: disposes each part that is disposable, the last built first, and lets go<br/>
   /// of all the parts.
   /// </summary>
   /// <remarks>
   /// A part that is still being built is disposed with the others: this waits until it is built. So a build that never<br/>
   /// finishes, or that waits for another part to be disposed, keeps the class from finishing.<br/>
   /// Each part is disposed even when one disposed before it fails: then this throws, once all the parts are disposed.
   /// </remarks>
   public async ValueTask DisposeAsync()
   {
      if(Interlocked.Exchange(ref _isDisposed, true)) return;

      var parts = await _parts.EndAsync().ConfigureAwait(false);
      await parts.DisposeAsync().ConfigureAwait(false);
   }

   /// <summary>The scenario of the class whose fact runs now, which xUnit made as the class started, as its fixture.</summary>
   internal static SharedScenario OfTheClassThatRunsNow(string caller)
   {
      try
      {
         return TestContext.Current.FixtureOfTheClass<SharedScenario>()
             ?? throw new InvalidOperationException($"{DescribeCall(caller)}, so it must implement {nameof(ISharesOneScenario)}: only the facts of such a class share a scenario, which xUnit ends as the class finishes.");
      }
      catch(ObjectDisposedException fixturesOfTheClassAreDisposed)
      {
         throw CreateScenarioHasEndedException(caller, fixturesOfTheClassAreDisposed);
      }
   }

   /// <summary>
   /// The part that <paramref name="build"/> builds at <paramref name="whereItIsBuilt"/>, under the combination the fact that runs<br/>
   /// now runs under, if any: built by the first call, and the same for each call after it under that combination.
   /// </summary>
   internal TPart Part<TPart>(PlaceInTheCode whereItIsBuilt, Func<TPart> build, string caller) =>
      _parts.TryUse(it => it.GetOrBuild(whereItIsBuilt, build), out var part) ? part : throw CreateScenarioHasEndedException(caller);

   static InvalidOperationException CreateScenarioHasEndedException(string caller, Exception? innerException = null) =>
      new($"{DescribeCall(caller)} after its scenario has ended. xUnit ends the scenario as the class finishes: what the class started and that outlives it, " +
          "such as a task or a timer, can't use the scenario then, and neither can a part of the scenario as it is disposed.",
          innerException);

   static string DescribeCall(string caller) =>
      $"{TestContext.Current.TestClass?.TestClassName ?? "Code that runs in no class of tests"} calls {nameof(ISharesOneScenario)}.{caller}";
}
