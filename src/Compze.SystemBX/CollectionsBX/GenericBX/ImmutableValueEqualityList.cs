using System.Collections;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Compze.SystemBX.CollectionsBX.GenericBX;

///<summary>Makes an <see cref="ImmutableValueEqualityList{T}"/>: from a collection expression, such as <c>["red", "green"]</c>, or from<br/>
/// any sequence, with <see cref="extension{T}(IEnumerable{T}).ToImmutableValueEqualityList"/>.</summary>
public static class ImmutableValueEqualityList
{
   ///<summary>A list holding a copy of <paramref name="items"/>, in their order. A collection expression whose target is an<br/>
   /// <see cref="ImmutableValueEqualityList{T}"/> calls this.</summary>
   public static ImmutableValueEqualityList<T> Create<T>(ReadOnlySpan<T> items) => new([..items]);

   extension<T>(IEnumerable<T> @this)
   {
      ///<summary>An <see cref="ImmutableValueEqualityList{T}"/> holding the items of this sequence, in the order it gives them.</summary>
      public ImmutableValueEqualityList<T> ToImmutableValueEqualityList() => new([..@this]);
   }
}

///<summary>An immutable list that equals any other such list holding equal items in the same order, with a hash code to match.<br/>
/// A record compares members declared as this type by their items without a hand-written <c>Equals</c>.<br/>
/// System.Text.Json's <see cref="JsonSerializer"/> reads and writes the list as a JSON array, using the caller's options for its items.</summary>
///<remarks>When using a source-generated <see cref="JsonSerializerContext"/>, include <typeparamref name="T"/> in the context.<br/>
/// If it occurs only in the list, add <c>[JsonSerializable(typeof(string))]</c> for a list of strings, for example.<br/>
/// <see cref="ImmutableValueEqualityListJsonConverter"/> creates the converter for each item type at run time and requires dynamic code.</remarks>
///<remarks>Made with a collection expression, such as <c>["red", "green"]</c>, or from any sequence, with<br/>
/// <see cref="ImmutableValueEqualityList.extension{T}(IEnumerable{T}).ToImmutableValueEqualityList"/>.<br/>
/// Declare a member as this type itself, never as an <see cref="IReadOnlyList{T}"/> or another interface it implements, and never rely<br/>
/// on its equality through one: an interface says nothing about equality, so nothing keeps a <see cref="List{T}"/> out of such a member,<br/>
/// silently breaking the value equality of what holds it.</remarks>
///<remarks>It copies the items it is made from, so a change to the source afterwards changes nothing in it. Items are compared with<br/>
/// <see cref="EqualityComparer{T}.Default"/>. The hash code is computed once, as the list is made, from each item's: as with a<br/>
/// dictionary's keys, an item's hash code must not change while the list holds it.</remarks>
[CollectionBuilder(typeof(ImmutableValueEqualityList), nameof(ImmutableValueEqualityList.Create))]
[JsonConverter(typeof(ImmutableValueEqualityListJsonConverter))]
public sealed class ImmutableValueEqualityList<T> : IReadOnlyList<T>, IEquatable<ImmutableValueEqualityList<T>>
{
   readonly T[] _items;
   readonly int _hashCode;

   internal ImmutableValueEqualityList(T[] items)
   {
      _items = items;
      _hashCode = HashCodeOf(items);
   }

   ///<summary>How many items it holds.</summary>
   public int Count => _items.Length;

   ///<summary>The item at <paramref name="index"/>, counted from zero.</summary>
   public T this[int index] => _items[index];

   ///<summary>Enumerates the items, in their order.</summary>
   public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)_items).GetEnumerator();
   IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

   ///<summary>Whether <paramref name="other"/> holds as many items as this list, each equal to the item at the same index in this list.</summary>
   public bool Equals(ImmutableValueEqualityList<T>? other) =>
      other is not null && (ReferenceEquals(this, other) || _hashCode == other._hashCode && _items.SequenceEqual(other._items));

   ///<summary>Whether <paramref name="obj"/> is an <see cref="ImmutableValueEqualityList{T}"/> equal to this one, as<br/>
   /// <see cref="Equals(ImmutableValueEqualityList{T})"/> compares them.</summary>
   public override bool Equals(object? obj) => Equals(obj as ImmutableValueEqualityList<T>);

   ///<summary>A hash code of the items, in their order, the same for equal lists: computed once, as the list was made.</summary>
   public override int GetHashCode() => _hashCode;

   ///<summary>Whether the two lists are equal, as <see cref="Equals(ImmutableValueEqualityList{T})"/> compares them: two nulls are.</summary>
   public static bool operator ==(ImmutableValueEqualityList<T>? left, ImmutableValueEqualityList<T>? right) => Equals(left, right);

   ///<summary>Whether the two lists differ, as <see cref="Equals(ImmutableValueEqualityList{T})"/> compares them.</summary>
   public static bool operator !=(ImmutableValueEqualityList<T>? left, ImmutableValueEqualityList<T>? right) => !Equals(left, right);

   ///<summary>Combines the items' hash codes in their order, so that lists of equal items in another order almost always differ in theirs.</summary>
   static int HashCodeOf(T[] items)
   {
      var hashCode = new HashCode();
      foreach(var item in items) hashCode.Add(item);
      return hashCode.ToHashCode();
   }
}
