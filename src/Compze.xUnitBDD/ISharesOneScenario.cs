using System.Runtime.CompilerServices;
using Compze.xUnitBDD._private;
using Xunit;

namespace Compze.xUnitBDD;

/// <summary>
/// Marks a class of specifications whose facts all look at one scenario, built once for all of them: each part that its<br/>
/// constructors build with <see cref="BuildOnce{TPart}"/> is kept for the facts after the first, and a step passed to<br/>
/// <see cref="RunOnce"/> runs just once for them all.<br/>
/// The scenario ends as xUnit finishes the class, however many of its facts ran.
/// </summary>
/// <remarks>
/// xUnit makes a new instance of a class for each of its facts, so what its constructors set up is set up again for each<br/>
/// fact. For a scenario that takes seconds to build, such as one that starts a server, that soon adds up to minutes.<br/>
/// Implementing this interface promises that the class's facts change nothing in the scenario: a fact that changes it<br/>
/// changes it for the facts that run after it.
/// </remarks>
/// <remarks>
/// Each class that implements it has a scenario of its own. A nested class that derives from one builds the parts its base<br/>
/// class builds again, for its own facts, and then its own parts on top of them.<br/>
/// What the facts look at must all be built with <see cref="BuildOnce{TPart}"/>: what a constructor builds otherwise is built<br/>
/// again for each fact, and a part built from it keeps what the first fact's constructor built.<br/>
/// Under Compze.xUnitMatrix, the facts that run under one combination share a scenario of their own, since the class's<br/>
/// constructors may build it from the combination: each part is built once for each combination. All of them end as the<br/>
/// class finishes, so they live side by side: a scenario that takes what only one can have at a time, such as a fixed port,<br/>
/// collides with itself under a second combination.<br/>
/// It is an xUnit class fixture (<see cref="IClassFixture{TFixture}"/>): xUnit makes a <see cref="SharedScenario"/> for<br/>
/// each class that implements it as the class starts, and disposes it as the class finishes.
/// </remarks>
public interface ISharesOneScenario : IClassFixture<SharedScenario>
{
   /// <summary>
   /// Runs a synchronous setup step once for the scenario. Facts of the same class and matrix combination that reach<br/>
   /// this step wait for <paramref name="action"/> to finish. If it throws, each receives the original exception.
   /// </summary>
   /// <remarks>
   /// As with <see cref="BuildOnce{TPart}"/>, the caller's <paramref name="file"/> and <paramref name="line"/> and the method<br/>
   /// of <paramref name="action"/> identify the step. A wrapper should forward its caller's file and line.<br/>
   /// Once the scenario has ended, a call fails, saying so, without running <paramref name="action"/>.
   /// </remarks>
   static void RunOnce(Action action, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
   {
      ArgumentNullException.ThrowIfNull(action);
      GetOrBuildPart<object?>(action, file, line, () =>
      {
         action();
         return null;
      });
   }

   /// <summary>
   /// Calls <paramref name="build"/> once for each scenario and returns the same part to every fact that reaches this call.<br/>
   /// Use it in the constructors of a class that implements <see cref="ISharesOneScenario"/>.
   /// </summary>
   /// <remarks>
   /// Each call in the code builds a part of its own, kept by the call's file and line, which the compiler fills in as<br/>
   /// <paramref name="file"/> and <paramref name="line"/>, and by the lambda it is given. A method that calls this one for<br/>
   /// its callers, such as a base class's for its derived classes, passes on its own caller's file and line.<br/>
   /// A part that throws as it is built is not built again: each fact that asks for it fails with its exception.<br/>
   /// When the class's facts run in parallel, one of them builds the part, and the others wait for it.<br/>
   /// A part that is disposable is disposed as the scenario ends: see <see cref="SharedScenario"/>. A part that is a task,<br/>
   /// such as one an async lambda builds, is awaited by the facts that look at it: as the scenario ends, what it completed<br/>
   /// with is disposed, if that is disposable, once it has completed.<br/>
   /// Once the scenario has ended, a call fails, saying so: it neither builds a part nor returns one built before.
   /// </remarks>
   static TPart BuildOnce<TPart>(Func<TPart> build, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
   {
      ArgumentNullException.ThrowIfNull(build);
      return GetOrBuildPart(build, file, line, build);
   }

   private static TPart GetOrBuildPart<TPart>(Delegate callback, string file, int line, Func<TPart> build, [CallerMemberName] string caller = "") =>
      SharedScenario.OfTheClassThatRunsNow(caller).Part(new PlaceInTheCode(file, line, callback.Method), build, caller);
}
