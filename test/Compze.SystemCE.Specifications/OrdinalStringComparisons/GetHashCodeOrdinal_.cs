namespace Compze.SystemCE.Specifications.OrdinalStringComparisons;

public class GetHashCodeOrdinal_
{
   [XF] public void is_the_hash_code_the_ordinal_string_comparer_gives_the_string() =>
      "two".GetHashCodeOrdinal().Must().Be(StringComparer.Ordinal.GetHashCode("two"));

   [XF] public void is_the_same_for_two_string_instances_with_the_same_chars() =>
      new string(['t', 'w', 'o']).GetHashCodeOrdinal().Must().Be(new string(['t', 'w', 'o']).GetHashCodeOrdinal());
}
