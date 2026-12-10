using Compze.SystemCE.ReactiveCE._private;

namespace Compze.SystemCE.ReactiveCE;

///<summary>Conveniences on <see cref="IObservable{T}"/>: subscribing with a lambda, with no <see cref="IObserver{T}"/> class written for it.</summary>
public static class ObservableCE
{
   ///<summary>Subscribes an observer that calls <paramref name="onNext"/> with each value, and rethrows an error it is given. Dispose what it<br/>
   /// returns to end the subscription.</summary>
   public static IDisposable Subscribe<T>(this IObservable<T> @this, Action<T> onNext) => @this.Subscribe(new SimpleObserver<T>(onNext: onNext));
}
