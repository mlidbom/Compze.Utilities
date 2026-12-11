using static Compze.SystemCE.Specifications.OrdinalStringComparisons.WhereCultureSensitiveComparisonsDiffer;

namespace Compze.SystemCE.Specifications.OrdinalStringComparisons;

public class LastIndexOfOrdinal_of_a_string_from_a_start_index
{
   [XF] public void is_the_index_of_its_last_occurrence_that_ends_at_or_before_the_start_index() =>
      "two two one".LastIndexOfOrdinal("two", 8).Must().Be(4);

   [XF] public void is_the_index_of_the_occurrence_that_ends_at_the_start_index() =>
      "two two one".LastIndexOfOrdinal("two", 6).Must().Be(4);

   [XF] public void skips_an_occurrence_that_starts_at_or_before_the_start_index_and_ends_after_it() =>
      "two one two".LastIndexOfOrdinal("two", 9).Must().Be(0);

   [XF] public void is_minus_one_when_the_string_holds_it_only_after_the_start_index() =>
      "one two".LastIndexOfOrdinal("two", 2).Must().Be(-1);

   [XF] public void is_minus_one_when_the_string_holds_it_before_the_start_index_only_in_another_case() =>
      "TWO two".LastIndexOfOrdinal("two", 5).Must().Be(-1);

   [XF] public void is_minus_one_when_the_string_holds_it_before_the_start_index_only_with_a_culture_ignored_soft_hyphen_inside_it() =>
      $"tw{SoftHyphen}o two".LastIndexOfOrdinal("two", 5).Must().Be(-1);
}
