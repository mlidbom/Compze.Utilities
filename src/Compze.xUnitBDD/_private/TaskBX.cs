using System.Runtime.CompilerServices;

namespace Compze.xUnitBDD._private;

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

      /// <summary>
      /// Disposes what the task completes with, once it has, if that is disposable: never the task itself, which can't be<br/>
      /// disposed before it completes. A task that fails, or is canceled, completes with nothing to dispose.
      /// </summary>
      internal async ValueTask DisposeWhatItCompletesWithAsync()
      {
         await @this.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
         switch(@this.IsCompletedSuccessfully ? @this.WhatItCompletedWith : null)
         {
            case IAsyncDisposable asyncDisposable: await asyncDisposable.DisposeAsync().ConfigureAwait(false); break;
            case IDisposable disposable: disposable.Dispose(); break;
         }
      }

      /// <summary>The <see cref="Task{TResult}.Result"/> of a task that has one, once it has completed: null for a task that has none.</summary>
      object? WhatItCompletedWith => @this.GetType().GetProperty(nameof(Task<>.Result))?.GetValue(@this);
   }

   /// <summary>Once awaited, continues on the thread pool, whatever the current <see cref="SynchronizationContext"/> is.</summary>
   /// <remarks>
   /// <see cref="ConfigureAwaitOptions.ForceYielding"/> only affects a task that is completed when it is awaited. So awaiting any<br/>
   /// other task with it could still continue on the thread that completes that task.
   /// </remarks>
   static ConfiguredTaskAwaitable SwitchToThreadPool() => Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
}
