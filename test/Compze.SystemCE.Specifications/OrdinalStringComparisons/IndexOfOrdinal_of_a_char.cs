using static Compze.SystemCE.Specifications.OrdinalStringComparisons.WhereCultureSensitiveComparisonsDiffer;

namespace Compze.SystemCE.Specifications.OrdinalStringComparisons;

public class IndexOfOrdinal_of_a_char
{
   [XF] public void is_the_index_of_its_first_occurrence() =>
      "a}b}".IndexOfOrdinal('}').Must().Be(1);

   [XF] public void is_minus_one_when_the_string_does_not_hold_it() =>
      "a}b}".IndexOfOrdinal('{').Must().Be(-1);

   [XF] public void is_minus_one_when_the_string_holds_it_only_in_another_case() =>
      "one TWO".IndexOfOrdinal('t').Must().Be(-1);

   [XF] public void is_minus_one_when_the_string_holds_it_only_as_an_e_followed_by_a_combining_acute_accent() =>
      $"cafe{CombiningAcuteAccent}".IndexOfOrdinal(EWithAnAcuteAccent).Must().Be(-1);
}
