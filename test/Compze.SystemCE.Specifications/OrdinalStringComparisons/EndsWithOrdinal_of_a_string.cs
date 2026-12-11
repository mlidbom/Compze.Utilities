using static Compze.SystemCE.Specifications.OrdinalStringComparisons.WhereCultureSensitiveComparisonsDiffer;

namespace Compze.SystemCE.Specifications.OrdinalStringComparisons;

public class EndsWithOrdinal_of_a_string
{
   [XF] public void is_true_for_the_ending_the_string_has() =>
      "readme.md".EndsWithOrdinal(".md").Must().BeTrue();

   [XF] public void is_false_for_an_ending_the_string_does_not_have() =>
      "readme.md".EndsWithOrdinal(".txt").Must().BeFalse();

   [XF] public void is_false_for_the_ending_the_string_has_in_another_case() =>
      "README.MD".EndsWithOrdinal(".md").Must().BeFalse();

   [XF] public void is_false_for_an_ending_the_string_has_only_with_a_culture_ignored_soft_hyphen_inside_it() =>
      $"readme.m{SoftHyphen}d".EndsWithOrdinal(".md").Must().BeFalse();
}
