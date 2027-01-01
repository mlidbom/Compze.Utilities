using System.Collections.Concurrent;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync;

/// <summary>
/// A thread that runs the work it is given one piece at a time, from a queue, and continues it there after an await, as a UI<br/>
/// thread does. The <see cref="ExecutionContext"/> doesn't flow with <see cref="RunAsync"/>, as it wouldn't to a thread that<br/>
/// takes its work from a plain queue.
/// </summary>
/// <remarks>
/// As with Avalonia's <c>HeadlessUnitTestSession.Dispatch</c>, the thread has a <see cref="SynchronizationContext"/> only while a<br/>
/// piece of work runs, and the task of <see cref="RunAsync"/> completes after that. So .NET runs what awaits that task on this<br/>
/// thread, at once: it wouldn't on a thread that has a <see cref="SynchronizationContext"/>.
/// </remarks>
sealed class DedicatedThread
{
   public const string Name = "The dedicated thread";

   public static readonly DedicatedThread Instance = new();

   readonly BlockingCollection<Action> _queuedWork = [];
   readonly SingleThreadSynchronizationContext _synchronizationContext = new();

   DedicatedThread() => new Thread(RunQueuedWork) { Name = Name, IsBackground = true }.UnsafeStart();

   public static string? CurrentThreadName => Thread.CurrentThread.Name;
   public static bool IsCurrent => CurrentThreadName == Name;

   public ValueTask RunAsync(Func<ValueTask> work)
   {
      var completion = new TaskCompletionSource();
      _queuedWork.Add(() => completion.SetFromTask(_synchronizationContext.RunUntilCompleted(work)));
      return new ValueTask(completion.Task);
   }

   void RunQueuedWork()
   {
      foreach(var work in _queuedWork.GetConsumingEnumerable()) work();
   }
}
