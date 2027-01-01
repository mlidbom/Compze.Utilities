using System.Runtime.CompilerServices;
using Xunit;
using Xunit.v3;
using Compze.xUnitBDD._private.ExclusiveFacts;

// ReSharper disable ExplicitCallerInfoArgument

namespace Compze.xUnitBDD;

/// <summary>
/// Exclusive Fact attribute.
/// This attribute will run the test exclusively for the class that declares the test. It will not be executed when inheriting classes run their tests.
/// This enables us to use BDD style nested classes with inheritance to achieve specification like testing, without an explosion of duplicated test runs.
/// </summary>
/// <remarks>
/// An abstract class's test runs only in the classes derived from it, since xUnit never runs an abstract class.<br/>
/// So a fact with this attribute that is declared on an abstract class would run nowhere: instead, each derived class<br/>
/// lists it as a test that fails, saying so. Use <see cref="Xunit.FactAttribute"/> for a fact to run in every derived class.<br/>
/// <br/>
/// To control how a test runs, such as on which thread, derive an attribute from this one and override <see cref="RunTestAsync"/>.
/// </remarks>
[XunitTestCaseDiscoverer(typeof(ExclusiveFactDiscoverer))]
public class ExclusiveFactAttribute(
   [CallerFilePath] string? sourceFilePath = null,
   [CallerLineNumber] int sourceLineNumber = -1) :
   FactAttribute(sourceFilePath, sourceLineNumber)
{
   /// <summary>
   /// Runs the test that has this attribute, by calling <paramref name="runTest"/>. Override it to run something before and<br/>
   /// after the test, or to run the test on another thread, such as a UI thread.
   /// </summary>
   /// <param name="runTest">
   /// Runs the whole test: it creates the instance of the test's class, and so runs its constructors, runs the test method, and<br/>
   /// disposes the instance. Call it once, and await what it returns: the test fails if it is never called, called twice, or still<br/>
   /// running when this method is done.<br/>
   /// It doesn't throw when the test fails: xUnit has recorded the failure.
   /// </param>
   /// <remarks>
   /// The test also fails if this method throws. This method isn't called for a test that is skipped by its attribute.<br/>
   /// <br/>
   /// <b>What runs outside this method:</b> the fixtures of the class are created before it, and disposed after the last test of<br/>
   /// the class. So a scenario that the class shares through <see cref="ISharesOneScenario"/> is built inside this method, but<br/>
   /// disposed outside it, on a thread that xUnit chooses.<br/>
   /// <br/>
   /// <b>A thread to run the test on needs a <see cref="SynchronizationContext"/>,</b> as UI threads have: without one, .NET<br/>
   /// continues the test on the thread pool after an await, and xUnit runs the whole of a test that has a<br/>
   /// <see cref="Xunit.FactAttribute.Timeout"/> there. The timeout is timed on the thread that the test runs on, so a test that<br/>
   /// blocks that thread doesn't time out.
   /// </remarks>
   protected internal virtual ValueTask RunTestAsync(Func<ValueTask> runTest)
   {
      ArgumentNullException.ThrowIfNull(runTest);
      return runTest();
   }
}
