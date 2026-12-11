using static Compze.SystemCE.Specifications.OrdinalStringComparisons.WhereCultureSensitiveComparisonsDiffer;

namespace Compze.SystemCE.Specifications.OrdinalStringComparisons;

public class ContainsOrdinal_of_a_string
{
   [XF] public void is_true_for_a_value_the_string_holds() =>
      "my-readme.md".ContainsOrdinal("readme").Must().BeTrue();

   [XF] public void is_false_for_a_value_the_string_does_not_hold() =>
      "my-readme.md".ContainsOrdinal("reader").Must().BeFalse();

   [XF] public void is_false_for_a_value_the_string_holds_only_in_another_case() =>
      "my-readme.md".ContainsOrdinal("README").Must().BeFalse();

   [XF] public void is_false_for_a_value_the_string_holds_only_with_a_culture_ignored_soft_hyphen_inside_it() =>
      $"my-read{SoftHyphen}me.md".ContainsOrdinal("readme").Must().BeFalse();
}
