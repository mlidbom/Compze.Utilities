using System.Runtime.CompilerServices;

namespace Compze.xUnitBDD._private.ExclusiveFacts;

static class TaskBX
{
   extension(Task @this)
   {
      /// <summary>
      /// Awaits the task, and then switches to the thread pool, also when the task failed: so what awaits this doesn't continue on<br/>
      /// the thread that completed the task, such as a UI thread. A task that is already completed causes no switch of threads.
      /// </summary>
      internal async ValueTask LeaveCompletingThreadAsync()
      {
         var isOnCallersThread = @this.IsCompleted;
         try
         {
            await @this.ConfigureAwait(false);
         }
         finally
         {
            if(!isOnCallersThread) await SwitchToThreadPool();
         }
      }
   }

   /// <summary>Once awaited, continues on the thread pool, whatever the current <see cref="SynchronizationContext"/> is.</summary>
   /// <remarks>
   /// <see cref="ConfigureAwaitOptions.ForceYielding"/> only affects a task that is completed when it is awaited. So awaiting any<br/>
   /// other task with it could still continue on the thread that completes that task.
   /// </remarks>
   static ConfiguredTaskAwaitable SwitchToThreadPool() => Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
}
