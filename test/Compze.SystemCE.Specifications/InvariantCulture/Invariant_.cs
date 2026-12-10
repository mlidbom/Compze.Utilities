using static Compze.SystemCE.StringCE;
using static Compze.SystemCE.Specifications.InvariantCulture.ACultureThatFormatsUnlikeTheInvariantOne;

namespace Compze.SystemCE.Specifications.InvariantCulture;

public class Invariant_
{
   [XF] public void formats_each_value_in_the_interpolated_string_by_the_invariant_cultures_rules_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => Invariant($"{-1.5} at {TheTenthOfDecember}")).Must().Be("-1.5 at 12/10/2026 14:30:00");

   [XF] public void formats_a_value_with_its_alignment_and_its_format() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => Invariant($"[{1234.5,10:N1}]")).Must().Be("[   1,234.5]");

   [XF] public void takes_a_plus_of_several_interpolated_strings_as_one() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => Invariant($"{1.5}" + $" and {-2.5}")).Must().Be("1.5 and -2.5");

   [XF] public void formats_a_value_of_no_type_the_compiler_can_infer_by_the_invariant_cultures_rules_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => Invariant($"{(DateTime.UnixEpoch.Year > 0 ? -1.5 : "none")}")).Must().Be("-1.5");

   [XF] public void writes_a_string_a_span_of_chars_and_a_null_as_they_are() =>
      Invariant($"[{AString}|{AString.AsSpan(0, 2)}|{null}]").Must().Be("[text|te|]");

   const string AString = "text";
}
