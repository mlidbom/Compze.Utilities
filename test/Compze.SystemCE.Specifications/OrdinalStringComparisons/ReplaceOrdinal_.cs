using static Compze.SystemCE.Specifications.OrdinalStringComparisons.WhereCultureSensitiveComparisonsDiffer;

namespace Compze.SystemCE.Specifications.OrdinalStringComparisons;

public class ReplaceOrdinal_
{
   [XF] public void replaces_each_occurrence_of_the_old_value_with_the_new_value() =>
      "one two two".ReplaceOrdinal("two", "2").Must().Be("one 2 2");

   [XF] public void is_the_string_unchanged_when_it_does_not_hold_the_old_value() =>
      "one two".ReplaceOrdinal("three", "3").Must().Be("one two");

   [XF] public void leaves_the_old_value_in_another_case() =>
      "one TWO".ReplaceOrdinal("two", "2").Must().Be("one TWO");

   [XF] public void leaves_the_old_value_with_a_culture_ignored_soft_hyphen_inside_it() =>
      $"one tw{SoftHyphen}o".ReplaceOrdinal("two", "2").Must().Be($"one tw{SoftHyphen}o");
}
