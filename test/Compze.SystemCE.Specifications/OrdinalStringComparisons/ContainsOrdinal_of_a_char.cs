using static Compze.SystemCE.Specifications.OrdinalStringComparisons.WhereCultureSensitiveComparisonsDiffer;

namespace Compze.SystemCE.Specifications.OrdinalStringComparisons;

public class ContainsOrdinal_of_a_char
{
   [XF] public void is_true_for_a_char_the_string_holds() =>
      "a}b".ContainsOrdinal('}').Must().BeTrue();

   [XF] public void is_false_for_a_char_the_string_does_not_hold() =>
      "a}b".ContainsOrdinal('{').Must().BeFalse();

   [XF] public void is_false_for_a_char_the_string_holds_only_in_another_case() =>
      "one TWO".ContainsOrdinal('t').Must().BeFalse();

   [XF] public void is_false_for_a_char_the_string_holds_only_as_an_e_followed_by_a_combining_acute_accent() =>
      $"cafe{CombiningAcuteAccent}".ContainsOrdinal(EWithAnAcuteAccent).Must().BeFalse();
}
