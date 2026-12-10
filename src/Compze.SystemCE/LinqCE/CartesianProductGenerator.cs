namespace Compze.SystemCE.LinqCE;

///<summary>The cartesian product of lists: every combination that takes one item from each.</summary>
public static class CartesianProductGenerator
{
   ///<summary>Every combination that takes one item from each of the lists, in their order: <c>[[A, B], [X, Y]]</c> gives<br/>
   /// <c>[[A, X], [A, Y], [B, X], [B, Y]]</c>, the last list varying fastest. No lists give one combination, the empty one, and an empty<br/>
   /// list among them gives none.</summary>
   public static IReadOnlyList<IReadOnlyList<T>> CartesianProduct<T>(this IEnumerable<IReadOnlyList<T>> enumerable)
   {
      var lists = (enumerable as IReadOnlyList<IReadOnlyList<T>>) ?? enumerable.ToList();

      if(lists.Count == 0)
         return [[]];

      // Calculate total combinations upfront: product of all list sizes
      var totalCombinations = 1;
      foreach(var list in lists)
      {
         totalCombinations *= list.Count;
      }

      var result = new List<IReadOnlyList<T>>(totalCombinations);

      // Generate each combination by treating the combination index like a mixed-radix number
      // where each position has a different "base" (the size of that list)
      for(int combinationIndex = 0; combinationIndex < totalCombinations; combinationIndex++)
      {
         var combination = new T[lists.Count];
         var remainingIndex = combinationIndex;

         for(int listPosition = lists.Count - 1; listPosition >= 0; listPosition--)
         {
            var currentList = lists[listPosition];
            var indexInCurrentList = remainingIndex % currentList.Count;
            combination[listPosition] = currentList[indexInCurrentList];
            remainingIndex /= currentList.Count;
         }

         result.Add(combination);
      }

      return result;
   }
}
