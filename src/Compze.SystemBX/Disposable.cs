using Compze.Internals.Contracts;

namespace Compze.SystemBX;

///<summary>An <see cref="IDisposable"/> that runs an action, once, when it is disposed: cleanup without a class of its own for each kind.</summary>
///<remarks>Disposing it again, or from several threads at once, runs the action no more than once.</remarks>
public sealed class Disposable : IDisposable
{
   int _ran = 0;
   readonly Action _onDispose;

   ///<summary>An instance that runs <paramref name="onDispose"/> when it is disposed.</summary>
   public Disposable(Action onDispose)
   {
      Argument.NotNull(onDispose);
      _onDispose = onDispose;
   }

   ///<summary>Runs the action given to the constructor, the first time it is called.</summary>
   public void Dispose()
   {
      if(_ran == 0 && Interlocked.CompareExchange(ref _ran, 1, 0) == 0)
      {
         _onDispose();
      }
   }
}
