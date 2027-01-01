using System.Collections.Concurrent;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync;

/// <summary>
/// A thread that runs the work it is given one piece at a time, from a queue, and continues it there after an await, as a UI<br/>
/// thread does. As with a UI thread, the <see cref="ExecutionContext"/> flows with <see cref="Post"/>. It doesn't flow with<br/>
/// <see cref="RunAsync"/>, as it wouldn't to a thread that takes its work from a plain queue.
/// </summary>
/// <remarks>
/// As with Avalonia's <c>HeadlessUnitTestSession.Dispatch</c>, this is the thread's <see cref="SynchronizationContext"/> only while<br/>
/// a piece of work runs, and the task of <see cref="RunAsync"/> completes after that. So .NET runs what awaits that task on this<br/>
/// thread, at once: it wouldn't on a thread that has a <see cref="SynchronizationContext"/>.
/// </remarks>
sealed class DedicatedThread : SynchronizationContext
{
   public const string Name = "The dedicated thread";

   public static readonly DedicatedThread Instance = new();

   readonly BlockingCollection<Action> _queuedWork = [];
   readonly BlockingCollection<Action> _continuationsOfTheWork = [];

   DedicatedThread() => new Thread(RunQueuedWork) { Name = Name, IsBackground = true }.UnsafeStart();

   public static string? CurrentThreadName => Thread.CurrentThread.Name;

   public ValueTask RunAsync(Func<ValueTask> work)
   {
      var completion = new TaskCompletionSource();
      _queuedWork.Add(() => completion.SetFromTask(RunUntilCompleted(work)));
      return new ValueTask(completion.Task);
   }

   public override void Post(SendOrPostCallback d, object? state)
   {
      var executionContext = ExecutionContext.Capture()!;
      _continuationsOfTheWork.Add(() => ExecutionContext.Run(executionContext, d.Invoke, state));
   }

   void RunQueuedWork()
   {
      foreach(var work in _queuedWork.GetConsumingEnumerable()) work();
   }

   Task RunUntilCompleted(Func<ValueTask> work)
   {
      SetSynchronizationContext(this);
      try
      {
         var runningWork = work().AsTask();
         _ = runningWork.ContinueWith(_ => _continuationsOfTheWork.Add(() => {}), TaskScheduler.Default);
         while(!runningWork.IsCompleted) _continuationsOfTheWork.Take()();
         return runningWork;
      }
      finally
      {
         SetSynchronizationContext(null);
      }
   }
}
