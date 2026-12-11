using System.Collections;

namespace Compze.Must.Specifications;

/// <summary>
/// A lazy sequence, as a LINQ query or an iterator method's sequence is: it makes its elements each time it is enumerated, and<br/>
/// counts how many times that is. It is no collection, so nothing can tell how many elements it has without enumerating it.
/// </summary>
/// <remarks>
/// Its elements may differ from one enumeration to the next, as those of a query over something that changes do: the first<br/>
/// enumeration yields <see cref="_elementsOfEachEnumeration"/>' first, the second its second, and every enumeration after its<br/>
/// last yields its last again.
/// </remarks>
sealed class LazySequence : IEnumerable<int>
{
   readonly IReadOnlyList<int[]> _elementsOfEachEnumeration;

   public LazySequence(int[] elementsOfTheFirstEnumeration, params int[][] elementsOfTheEnumerationsAfterIt) =>
      _elementsOfEachEnumeration = [elementsOfTheFirstEnumeration, ..elementsOfTheEnumerationsAfterIt];

   public int TimesEnumerated { get; private set; }

   public IEnumerator<int> GetEnumerator()
   {
      var elements = _elementsOfEachEnumeration[Math.Min(TimesEnumerated, _elementsOfEachEnumeration.Count - 1)];
      TimesEnumerated++;
      return Yield(elements);

      static IEnumerator<int> Yield(int[] elements)
      {
         foreach(var element in elements)
            yield return element;
      }
   }

   IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
