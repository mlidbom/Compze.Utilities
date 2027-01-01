using Xunit;

namespace Compze.xUnitBDD._private.ExclusiveFacts;

/// <summary>
/// One run of a test by its <see cref="ExclusiveFactAttribute"/>. It fails the test unless <see cref="ExclusiveFactAttribute.RunTestAsync"/><br/>
/// runs the test once, and is done only once the test is: otherwise a mistake in an override could let a test pass that never ran.
/// </summary>
sealed class ExclusiveFactTestRun
{
   readonly ExclusiveFactAttribute _attribute;
   readonly Func<ValueTask<TimeSpan>> _runTest;
   readonly ITestContext _testContext = TestContext.Current;
   readonly ExecutionContext? _executionContext = ExecutionContext.Capture();

   State _state = State.NotStarted;
   TimeSpan _elapsedTime;
   volatile bool _wasStartedAgain;

   internal ExclusiveFactTestRun(ExclusiveFactAttribute attribute, Func<ValueTask<TimeSpan>> runTest)
   {
      _attribute = attribute;
      _runTest = runTest;
   }

   /// <summary>Has the attribute run the test, and returns how long the test itself took.</summary>
   internal async ValueTask<TimeSpan> RunAsync()
   {
      State stateWhenAttributeWasDone;
      try
      {
         await _attribute.RunTestAsync(RunTestAsync).ConfigureAwait(false);
      }
      finally
      {
         stateWhenAttributeWasDone = Interlocked.Exchange(ref _state, State.Ended);
      }

      return stateWhenAttributeWasDone switch
      {
         State.NotStarted                     => throw MistakeInAttribute("never ran the test. It must call runTest, and await what it returns."),
         State.Running                        => throw MistakeInAttribute("was done before the test was. It must await what runTest returns."),
         State.Finished when _wasStartedAgain => throw MistakeInAttribute("ran the test more than once. It must call runTest only once."),
         _                                    => _elapsedTime
      };
   }

   async ValueTask RunTestAsync()
   {
      switch(Interlocked.CompareExchange(ref _state, State.Running, comparand: State.NotStarted))
      {
         case State.NotStarted: break;
         case State.Ended:      throw MistakeInAttribute("ran the test after it was done itself. It must await what runTest returns.");
         default:
            _wasStartedAgain = true;
            throw MistakeInAttribute("ran the test more than once. It must call runTest only once.");
      }

      _elapsedTime = await RunTestInItsTestContextAsync().ConfigureAwait(false);
      Interlocked.CompareExchange(ref _state, State.Finished, comparand: State.Running);
   }

   /// <summary>
   /// Runs the test with the <see cref="TestContext"/> that xUnit made for it, which flows with the <see cref="ExecutionContext"/>.<br/>
   /// When that didn't flow to the thread that the attribute runs the test on, such as one that takes its work from a queue, this<br/>
   /// restores it. When it did, this leaves it alone, since the attribute may have changed it, such as by setting the culture.
   /// </summary>
   ValueTask<TimeSpan> RunTestInItsTestContextAsync()
   {
      if(_executionContext is null || ReferenceEquals(TestContext.Current, _testContext)) return _runTest();

      ValueTask<TimeSpan> run = default;
      ExecutionContext.Run(_executionContext, _ => run = _runTest(), state: null);
      return run;
   }

   InvalidOperationException MistakeInAttribute(string mistake) => new($"{_attribute.GetType()}.{nameof(ExclusiveFactAttribute.RunTestAsync)} {mistake}");

   enum State
   {
      NotStarted,
      Running,
      Finished,
      Ended
   }
}
