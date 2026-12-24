using Compze.Internals.Contracts;

namespace Compze.SystemBX.CollectionsBX.GenericBX;

///<summary>Conveniences on <see cref="IDictionary{TKey,TValue}"/>: the value of a key, added first when the dictionary has none, as<br/>
/// <c>ConcurrentDictionary</c>'s <c>GetOrAdd</c> does for a concurrent one.</summary>
///<remarks>Not for a dictionary shared between threads: it looks the key up and adds it in two steps, which another thread may come<br/>
/// between.</remarks>
public static class DictionaryBX
{
   ///<summary>The value of <paramref name="key"/> in <paramref name="me"/>. When it has none, the value <paramref name="constructor"/><br/>
   /// returns, added to <paramref name="me"/> first.</summary>
   public static TValue GetOrAdd<TKey, TValue>(this IDictionary<TKey, TValue> me, TKey key, Func<TValue> constructor) where TKey : notnull
   {
      Argument.NotNull3(me, key, constructor);

      if(me.TryGetValue(key, out var value))
      {
         return value;
      }

      value = constructor();
      me.Add(key, value);
      return value;
   }

   ///<summary>The value of <paramref name="key"/> in <paramref name="me"/>. When it has none, a new <typeparamref name="TValue"/> made by<br/>
   /// its parameterless constructor, added to <paramref name="me"/> first.</summary>
   public static TValue GetOrAddNewValue<TKey, TValue>(this IDictionary<TKey, TValue> me, TKey key) where TValue : new()
                                                                                               where TKey : notnull
   {
      //review-naming: GetOrAddNewValue, was GetOrAddDefault, which read as adding default(TValue), a null for a class (2026-12-10).
      Argument.NotNull2(me, key);
      //Not GetOrAdd with a lambda: the lambda costs enough to matter in tight loops.
      if(me.TryGetValue(key, out var value))
      {
         return value;
      }

      value = new TValue();
      me.Add(key, value);
      return value;
   }
}
