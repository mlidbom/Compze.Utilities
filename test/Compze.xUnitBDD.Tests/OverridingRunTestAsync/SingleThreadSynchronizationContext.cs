using System.Collections.Concurrent;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync;

/// <summary>
/// The <see cref="SynchronizationContext"/> of a thread while it runs a piece of work, and only then: it continues the work on that<br/>
/// thread after an await, as that of a UI thread does. As with a UI thread, the <see cref="ExecutionContext"/> flows with <see cref="Post"/>.
/// </summary>
sealed class SingleThreadSynchronizationContext : SynchronizationContext
{
   readonly BlockingCollection<Action> _continuations = [];

   /// <summary>Runs all of <paramref name="work"/> on the calling thread, and returns its task once that is completed.</summary>
   public Task RunUntilCompleted(Func<ValueTask> work)
   {
      SetSynchronizationContext(this);
      try
      {
         var runningWork = work().AsTask();
         RunContinuationsUntilCompleted(runningWork);
         return runningWork;
      }
      finally
      {
         SetSynchronizationContext(null);
      }
   }

   public override void Post(SendOrPostCallback d, object? state)
   {
      var executionContext = ExecutionContext.Capture()!;
      _continuations.Add(() => ExecutionContext.Run(executionContext, d.Invoke, state));
   }

   void RunContinuationsUntilCompleted(Task work)
   {
      _ = work.ContinueWith(_ => StopWaitingForContinuation(), TaskScheduler.Default);
      while(!work.IsCompleted) _continuations.Take()();

      void StopWaitingForContinuation() => _continuations.Add(() => {});
   }
}
