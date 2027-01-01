using System.Collections.Concurrent;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync;

/// <summary>
/// A thread that runs the work it is given one piece at a time, from a queue, and continues it there after an await, as a UI<br/>
/// thread does. As with a UI thread, the <see cref="ExecutionContext"/> flows with <see cref="Post"/>. It doesn't flow with<br/>
/// <see cref="RunAsync"/>, as it wouldn't to a thread that takes its work from a plain queue.
/// </summary>
sealed class DedicatedThread : SynchronizationContext
{
   public const string Name = "The dedicated thread";

   public static readonly DedicatedThread Instance = new();

   readonly BlockingCollection<Action> _queue = [];

   DedicatedThread() => new Thread(RunWhatIsQueued) { Name = Name, IsBackground = true }.UnsafeStart();

   public static string? NameOfTheThreadThatRunsNow => Thread.CurrentThread.Name;

   public async ValueTask RunAsync(Func<ValueTask> work)
   {
      Task<Task> queuedWork;
      using(ExecutionContext.SuppressFlow()) queuedWork = new Task<Task>(() => work().AsTask());

      _queue.Add(() => queuedWork.RunSynchronously(TaskScheduler.Default));
      await queuedWork.Unwrap();
   }

   public override void Post(SendOrPostCallback d, object? state)
   {
      var executionContext = ExecutionContext.Capture()!;
      _queue.Add(() => ExecutionContext.Run(executionContext, d.Invoke, state));
   }

   void RunWhatIsQueued()
   {
      SetSynchronizationContext(this);
      foreach(var work in _queue.GetConsumingEnumerable()) work();
   }
}
