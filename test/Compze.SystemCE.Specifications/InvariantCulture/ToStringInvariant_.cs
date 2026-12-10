using static Compze.SystemCE.Specifications.InvariantCulture.ACultureThatFormatsUnlikeTheInvariantOne;

namespace Compze.SystemCE.Specifications.InvariantCulture;

public class ToStringInvariant_
{
   [XF] public void writes_a_negative_integer_with_the_hyphen_minus_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (-42).ToStringInvariant()).Must().Be("-42");

   [XF] public void writes_a_fraction_with_a_decimal_point_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (-1.5).ToStringInvariant()).Must().Be("-1.5");

   [XF] public void writes_a_date_month_first_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => TheTenthOfDecember.ToStringInvariant()).Must().Be("12/10/2026 14:30:00");

   [XF] public void writes_in_the_format_given_with_the_invariant_cultures_separators_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => 1234.5.ToStringInvariant("N2")).Must().Be("1,234.50");

   [XF] public void writes_a_long_a_uint_a_ushort_a_byte_a_float_a_decimal_and_a_TimeSpan_too() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => new[]
                                                       {
                                                          (-3L).ToStringInvariant(),
                                                          3u.ToStringInvariant(),
                                                          ((ushort)3).ToStringInvariant(),
                                                          ((byte)255).ToStringInvariant("X2"),
                                                          (-0.5f).ToStringInvariant(),
                                                          (-0.5m).ToStringInvariant(),
                                                          TimeSpan.FromMilliseconds(-1500).ToStringInvariant("g")
                                                       })
        .Must().SequenceEqual(["-3", "3", "3", "FF", "-0.5", "-0.5", "-0:00:01.5"]);
}
