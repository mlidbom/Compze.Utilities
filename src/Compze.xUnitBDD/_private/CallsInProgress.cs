namespace Compze.xUnitBDD._private;

/// <summary>
/// The calls that use a <see cref="SharedResource{TResource}"/> now. <see cref="EndAsync"/> waits for them, and once it has<br/>
/// completed no call can start: then nothing uses the resource, and nothing will.
/// </summary>
sealed class CallsInProgress
{
   /// <summary>The number of calls in progress, plus one until <see cref="EndAsync"/> is called: once it is 0, it stays 0.</summary>
   int _count = 1;
   readonly TaskCompletionSource _ended = new(TaskCreationOptions.RunContinuationsAsynchronously);

   /// <summary>Starts a call, which must then <see cref="Finish"/>. False once the calls have ended: then the call must not be made.</summary>
   internal bool TryStart()
   {
      var count = Volatile.Read(ref _count);
      while(count > 0)
      {
         var actualCount = Interlocked.CompareExchange(ref _count, count + 1, comparand: count);
         if(actualCount == count) return true;
         count = actualCount;
      }

      return false;
   }

   internal void Finish()
   {
      if(Interlocked.Decrement(ref _count) == 0) _ended.SetResult();
   }

   /// <summary>Completes once no call is in progress. Call it only once.</summary>
   internal Task EndAsync()
   {
      Finish();
      return _ended.Task;
   }
}
