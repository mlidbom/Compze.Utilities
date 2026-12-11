using static Compze.SystemCE.Specifications.OrdinalStringComparisons.WhereCultureSensitiveComparisonsDiffer;

namespace Compze.SystemCE.Specifications.OrdinalStringComparisons;

public class LastIndexOfOrdinal_of_a_string
{
   [XF] public void is_the_index_of_its_last_occurrence() =>
      "two one two".LastIndexOfOrdinal("two").Must().Be(8);

   [XF] public void is_minus_one_when_the_string_does_not_hold_it() =>
      "one two".LastIndexOfOrdinal("three").Must().Be(-1);

   [XF] public void is_minus_one_when_the_string_holds_it_only_in_another_case() =>
      "one TWO".LastIndexOfOrdinal("two").Must().Be(-1);

   [XF] public void is_minus_one_when_the_string_holds_it_only_with_a_culture_ignored_soft_hyphen_inside_it() =>
      $"one tw{SoftHyphen}o".LastIndexOfOrdinal("two").Must().Be(-1);
}
