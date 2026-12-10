namespace Compze.SystemCE;

///<summary>A change that lasts until it is disposed: the change and its undoing written together, in place of a try/finally.</summary>
public static class ScopedChange
{
   ///<summary>Runs <paramref name="onEnter"/> at once, and returns an <see cref="IDisposable"/> that runs <paramref name="onDispose"/>, once,<br/>
   /// when it is disposed. Such as <c>using(ScopedChange.Enter(onEnter: () => _busy = true, onDispose: () => _busy = false))</c>: name the<br/>
   /// arguments, so the call reads as what it does.</summary>
   public static IDisposable Enter(Action onEnter, Action onDispose)
   {
      onEnter();
      return new Disposable(onDispose);
   }
}
