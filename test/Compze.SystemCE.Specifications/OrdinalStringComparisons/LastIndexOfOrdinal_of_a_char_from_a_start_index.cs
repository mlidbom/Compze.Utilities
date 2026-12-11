using static Compze.SystemCE.Specifications.OrdinalStringComparisons.WhereCultureSensitiveComparisonsDiffer;

namespace Compze.SystemCE.Specifications.OrdinalStringComparisons;

public class LastIndexOfOrdinal_of_a_char_from_a_start_index
{
   [XF] public void is_the_index_of_its_last_occurrence_before_the_start_index() =>
      "}a}b}".LastIndexOfOrdinal('}', 3).Must().Be(2);

   [XF] public void is_the_start_index_when_it_occurs_there() =>
      "}a}b}".LastIndexOfOrdinal('}', 2).Must().Be(2);

   [XF] public void is_minus_one_when_the_string_holds_it_only_after_the_start_index() =>
      "ab}c".LastIndexOfOrdinal('}', 1).Must().Be(-1);

   [XF] public void is_minus_one_when_the_string_holds_it_before_the_start_index_only_in_another_case() =>
      "TWO a".LastIndexOfOrdinal('t', 3).Must().Be(-1);

   [XF] public void is_minus_one_when_the_string_holds_it_before_the_start_index_only_as_an_e_followed_by_a_combining_acute_accent() =>
      $"cafe{CombiningAcuteAccent} {EWithAnAcuteAccent}".LastIndexOfOrdinal(EWithAnAcuteAccent, 4).Must().Be(-1);
}
