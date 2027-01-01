using System.Runtime.CompilerServices;

namespace Compze.xUnitBDD._private.ExclusiveFacts;

/// <summary>
/// One run of a test by its <see cref="ExclusiveFactAttribute"/>. It fails the test unless <see cref="ExclusiveFactAttribute.RunTestAsync"/><br/>
/// runs the test once, and is done only once the test is: otherwise a mistake in an override could let a test pass that never ran.
/// </summary>
sealed class ExclusiveFactTestRun
{
   const string RanTestMoreThanOnce = "ran the test more than once. It must call runTest only once.";

   readonly ExclusiveFactAttribute _attribute;
   readonly Func<ValueTask<TimeSpan>> _runTest;
   readonly CapturedTestContext _testContext = CapturedTestContext.Capture();

   State _state = State.NotStarted;
   TimeSpan _elapsedTime;
   volatile bool _wasStartedAgain;

   internal ExclusiveFactTestRun(ExclusiveFactAttribute attribute, Func<ValueTask<TimeSpan>> runTest)
   {
      _attribute = attribute;
      _runTest = runTest;
   }

   /// <summary>Has the attribute run the test, and returns how long the test itself took.</summary>
   /// <remarks>
   /// An attribute that runs the test on another thread, such as a UI thread, may be done on that thread. xUnit continues on the<br/>
   /// thread that this is done on: there it would run the tests that follow, and dispose the fixtures of the class. So this<br/>
   /// leaves the attribute's thread, unless the attribute is done as it returns, and so still on the thread that xUnit called this on.
   /// </remarks>
   internal async ValueTask<TimeSpan> RunAsync()
   {
      var attributeRun = RunAttributeAsync();
      var isOnXunitsThread = attributeRun.IsCompleted;
      try
      {
         await attributeRun.ConfigureAwait(false);
      }
      finally
      {
         if(!isOnXunitsThread) await SwitchToThreadPool();
      }

      return _elapsedTime;
   }

   async ValueTask RunAttributeAsync()
   {
      State stateBeforeEnd;
      try
      {
         await _attribute.RunTestAsync(RunTestAsync).ConfigureAwait(false);
      }
      finally
      {
         stateBeforeEnd = End();
      }

      AssertAttributeRanTestOnce(stateBeforeEnd);
   }

   /// <summary>Once awaited, continues on the thread pool, whatever the current <see cref="SynchronizationContext"/> is.</summary>
   /// <remarks>
   /// <see cref="ConfigureAwaitOptions.ForceYielding"/> only affects a task that is completed when it is awaited. So awaiting the<br/>
   /// attribute's own task with it could still continue on the attribute's thread.
   /// </remarks>
   static ConfiguredTaskAwaitable SwitchToThreadPool() => Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);

   async ValueTask RunTestAsync()
   {
      Start();
      _elapsedTime = await _testContext.Run(_runTest).ConfigureAwait(false);
      Finish();
   }

   void Start()
   {
      switch(Interlocked.CompareExchange(ref _state, State.Running, comparand: State.NotStarted))
      {
         case State.NotStarted: return;
         case State.Ended:      throw CreateMistakeException("ran the test after it was done itself. It must await what runTest returns.");
         default:
            _wasStartedAgain = true;
            throw CreateMistakeException(RanTestMoreThanOnce);
      }
   }

   /// <summary>Leaves a run that has <see cref="State.Ended"/> as it is: its attribute was done before the test was.</summary>
   void Finish() => Interlocked.CompareExchange(ref _state, State.Finished, comparand: State.Running);

   /// <summary>Ends the run, and returns the state it was in until then.</summary>
   State End() => Interlocked.Exchange(ref _state, State.Ended);

   void AssertAttributeRanTestOnce(State stateBeforeEnd)
   {
      switch(stateBeforeEnd)
      {
         case State.NotStarted:                     throw CreateMistakeException("never ran the test. It must call runTest, and await what it returns.");
         case State.Running:                        throw CreateMistakeException("was done before the test was. It must await what runTest returns.");
         case State.Finished when _wasStartedAgain: throw CreateMistakeException(RanTestMoreThanOnce);
      }
   }

   InvalidOperationException CreateMistakeException(string mistake) => new($"{_attribute.GetType()}.{nameof(ExclusiveFactAttribute.RunTestAsync)} {mistake}");

   enum State
   {
      NotStarted,
      Running,
      Finished,
      Ended
   }
}
