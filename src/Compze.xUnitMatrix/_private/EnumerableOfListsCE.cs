namespace Compze.xUnitMatrix._private;

static class EnumerableOfListsCE
{
   extension<T>(IEnumerable<IReadOnlyList<T>> @this)
   {
      /// <summary>
      /// Every combination that takes one item from each list, in the lists' order: [[A,B], [X,Y]] gives
      /// [[A,X], [A,Y], [B,X], [B,Y]].
      /// </summary>
      /// <remarks>
      /// Taken from Compze.Internals.SystemCE, Compze's own conveniences, so that this package depends on xUnit alone.
      /// </remarks>
      internal IReadOnlyList<IReadOnlyList<T>> CartesianProduct()
      {
         var lists = @this as IReadOnlyList<IReadOnlyList<T>> ?? @this.ToList();
         if(lists.Count == 0)
            return [[]];

         var combinationCount = lists.Aggregate(1, (product, list) => product * list.Count);
         var combinations = new List<IReadOnlyList<T>>(combinationCount);
         for(var combinationIndex = 0; combinationIndex < combinationCount; combinationIndex++)
            combinations.Add(CombinationAt(combinationIndex));

         return combinations;

         // The index read as a number whose digit at each position has the size of that position's list for its base.
         T[] CombinationAt(int combinationIndex)
         {
            var combination = new T[lists.Count];
            var remainingIndex = combinationIndex;
            for(var listPosition = lists.Count - 1; listPosition >= 0; listPosition--)
            {
               var list = lists[listPosition];
               combination[listPosition] = list[remainingIndex % list.Count];
               remainingIndex /= list.Count;
            }

            return combination;
         }
      }
   }
}
