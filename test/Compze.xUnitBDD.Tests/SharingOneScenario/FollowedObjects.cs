using System.Collections.Concurrent;

namespace Compze.xUnitBDD.Tests.SharingOneScenario;

/// <summary>Objects that a specification follows by name, without keeping them in memory, to see whether they are freed.</summary>
sealed class FollowedObjects
{
   static readonly TimeSpan LongEnoughToBeFreed = TimeSpan.FromSeconds(2);
   readonly ConcurrentDictionary<string, WeakReference> _objects = new();

   /// <summary>Follows <paramref name="followed"/>, as <paramref name="name"/>, and returns it.</summary>
   public TObject Follow<TObject>(string name, TObject followed) where TObject : class
   {
      _objects[name] = new WeakReference(followed);
      return followed;
   }

   /// <summary>Whether the object followed as <paramref name="name"/> is in memory after a garbage collection.</summary>
   public bool IsInMemory(string name)
   {
      GC.Collect();
      GC.WaitForPendingFinalizers();
      GC.Collect();
      return _objects[name].IsAlive;
   }

   /// <summary>Whether the object followed as <paramref name="name"/> is freed, at once or soon: a thread that has just used it may reference it a moment longer.</summary>
   public async Task<bool> IsFreed(string name)
   {
      var giveUpAt = DateTime.UtcNow + LongEnoughToBeFreed;
      while(IsInMemory(name))
      {
         if(DateTime.UtcNow > giveUpAt) return false;
         await Task.Delay(TimeSpan.FromMilliseconds(20));
      }

      return true;
   }
}
