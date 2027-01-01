using Xunit;

namespace Compze.xUnitBDD._private.ExclusiveFacts;

/// <summary>
/// The <see cref="TestContext"/> that xUnit made for a test, which flows with the <see cref="ExecutionContext"/>, captured<br/>
/// where xUnit runs the test, so that the test has it on whichever thread it runs.
/// </summary>
sealed class CapturedTestContext
{
   readonly ITestContext _testContext;
   readonly ExecutionContext? _executionContext;

   CapturedTestContext(ITestContext testContext, ExecutionContext? executionContext)
   {
      _testContext = testContext;
      _executionContext = executionContext;
   }

   internal static CapturedTestContext Capture() => new(TestContext.Current, ExecutionContext.Capture());

   /// <summary>Calls <paramref name="function"/> with the captured context, and returns what it returns.</summary>
   /// <remarks>
   /// When the <see cref="ExecutionContext"/> didn't flow to the thread that calls this, such as one that takes its work from a<br/>
   /// queue, this restores it. When it did, this leaves it alone, since the code it flowed through may have changed it, such as<br/>
   /// by setting the culture.
   /// </remarks>
   internal TResult Run<TResult>(Func<TResult> function)
   {
      if(_executionContext is null || IsCurrent) return function();

      TResult result = default!;
      ExecutionContext.Run(_executionContext, _ => result = function(), state: null);
      return result;
   }

   bool IsCurrent => ReferenceEquals(TestContext.Current, _testContext);
}
