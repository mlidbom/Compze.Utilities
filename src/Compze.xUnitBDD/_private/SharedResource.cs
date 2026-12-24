using System.Diagnostics.CodeAnalysis;

namespace Compze.xUnitBDD._private;

/// <summary>
/// Gives calls on any thread the use of a <typeparamref name="TResource"/> until <see cref="EndAsync"/>, which waits for the calls<br/>
/// in progress, and hands the resource over. After that no call gets the resource, and this doesn't reference it.
/// </summary>
sealed class SharedResource<TResource>(TResource resource) where TResource : class
{
   readonly CallsInProgress _callsInProgress = new();
   TResource? _resource = resource;

   /// <summary>Calls <paramref name="use"/> with the resource. False, without calling it, once the use of the resource has ended.</summary>
   internal bool TryUse<TResult>(Func<TResource, TResult> use, [MaybeNullWhen(false)] out TResult result)
   {
      if(!_callsInProgress.TryStart())
      {
         result = default;
         return false;
      }

      try
      {
         result = use(_resource!);
         return true;
      }
      finally
      {
         _callsInProgress.Finish();
      }
   }

   /// <summary>The resource, once no call uses it: from then on it belongs to the caller. Call it only once.</summary>
   internal async Task<TResource> EndAsync()
   {
      await _callsInProgress.EndAsync().ConfigureAwait(false);
      var resource = _resource!;
      _resource = null;
      return resource;
   }
}
