using System.Globalization;
using static Compze.SystemCE.Specifications.InvariantCulture.ACultureThatFormatsUnlikeTheInvariantOne;

namespace Compze.SystemCE.Specifications.InvariantCulture;

public class TryParseInvariant_
{
   [XF] public void reads_a_fraction_written_with_a_decimal_point_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (double.TryParseInvariant("-1.5", out var value), value)).Must().Be((true, -1.5));

   [XF] public void reads_a_date_month_first_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (DateTime.TryParseInvariant("12/10/2026 14:30:00", out var value), value))
        .Must().Be((true, TheTenthOfDecember));

   [XF] public void reads_a_time_span_in_its_invariant_format_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (TimeSpan.TryParseInvariant("1.02:03:04.5", out var value), value))
        .Must().Be((true, new TimeSpan(1, 2, 3, 4, 500)));

   [XF] public void reads_a_long_an_int_a_uint_a_ushort_a_byte_a_float_and_a_decimal_too() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => new object[]
                                                       {
                                                          long.TryParseInvariant("-3", out var aLong) ? aLong : "not read",
                                                          int.TryParseInvariant("-3", out var anInt) ? anInt : "not read",
                                                          uint.TryParseInvariant("3", out var aUint) ? aUint : "not read",
                                                          ushort.TryParseInvariant("3", out var aUshort) ? aUshort : "not read",
                                                          byte.TryParseInvariant("255", out var aByte) ? aByte : "not read",
                                                          float.TryParseInvariant("-0.5", out var aFloat) ? aFloat : "not read",
                                                          decimal.TryParseInvariant("-0.5", out var aDecimal) ? aDecimal : "not read"
                                                       })
        .Must().SequenceEqual([-3L, -3, 3u, (ushort)3, (byte)255, -0.5f, -0.5m]);

   [XF] public void returns_false_without_throwing_for_text_that_holds_no_value_of_the_type() =>
      (int.TryParseInvariant("forty-two", out var value), value).Must().Be((false, 0));

   [XF] public void returns_false_without_throwing_for_null() =>
      (int.TryParseInvariant(null, out var value), value).Must().Be((false, 0));

   [XF] public void given_NumberStyles_HexNumber_reads_a_hexadecimal_number() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (int.TryParseInvariant("ff", NumberStyles.HexNumber, out var value), value)).Must().Be((true, 255));

   [XF] public void given_NumberStyles_Number_reads_digits_grouped_by_commas_with_a_decimal_point_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (decimal.TryParseInvariant("-1,234.5", NumberStyles.Number, out var value), value))
        .Must().Be((true, -1234.5m));

   [XF] public void given_NumberStyles_Integer_returns_false_without_throwing_for_a_hexadecimal_number() =>
      (int.TryParseInvariant("ff", NumberStyles.Integer, out var value), value).Must().Be((false, 0));

   [XF] public void given_number_styles_returns_false_without_throwing_for_null() =>
      (int.TryParseInvariant(null, NumberStyles.Integer, out var value), value).Must().Be((false, 0));

   [XF] public void the_culture_of_these_specifications_reads_no_number_from_digits_grouped_by_commas_with_a_decimal_point() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (decimal.TryParse("-1,234.5", NumberStyles.Number, CultureInfo.CurrentCulture, out var value), value))
        .Must().Be((false, 0m));
}
