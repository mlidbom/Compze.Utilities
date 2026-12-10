using System.Runtime.ExceptionServices;

namespace Compze.SystemCE.ReactiveCE._private;

class SimpleObserver<T> : IObserver<T>
{
   readonly Action<T> _onNext;
   readonly Action<Exception> _onError;
   readonly Action _onCompleted;

   public SimpleObserver(Action<T>? onNext = null, Action<Exception>? onError = null, Action? onCompleted = null)
   {
      _onNext = onNext ?? (_ => { });
      _onError = onError ?? (exception => ExceptionDispatchInfo.Capture(exception).Throw());
      _onCompleted = onCompleted ?? (() => { });
   }

   public void OnNext(T value) => _onNext(value);
   public void OnError(Exception error) => _onError(error);
   public void OnCompleted() => _onCompleted();
}