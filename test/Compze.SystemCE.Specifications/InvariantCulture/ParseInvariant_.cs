using System.Globalization;
using static Compze.Must.MustActions;
using static Compze.SystemCE.Specifications.InvariantCulture.ACultureThatFormatsUnlikeTheInvariantOne;

namespace Compze.SystemCE.Specifications.InvariantCulture;

public class ParseInvariant_
{
   [XF] public void throws_a_FormatException_for_a_negative_integer_written_with_the_current_cultures_minus_sign() =>
      Invoking(() => InACultureThatFormatsUnlikeTheInvariantOne(() => int.ParseInvariant($"{MinusSign}42"))).Must().Throw<FormatException>();

   [XF] public void reads_a_fraction_written_with_a_decimal_point_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => double.ParseInvariant("-1.5")).Must().Be(-1.5);

   [XF] public void reads_a_date_month_first_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => DateTime.ParseInvariant("12/10/2026 14:30:00")).Must().Be(TheTenthOfDecember);

   [XF] public void reads_a_long_a_uint_a_ushort_a_byte_a_float_and_a_decimal_too() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => new object[]
                                                       {
                                                          long.ParseInvariant("-3"),
                                                          uint.ParseInvariant("3"),
                                                          ushort.ParseInvariant("3"),
                                                          byte.ParseInvariant("255"),
                                                          float.ParseInvariant("-0.5"),
                                                          decimal.ParseInvariant("-0.5")
                                                       })
        .Must().SequenceEqual([-3L, 3u, (ushort)3, (byte)255, -0.5f, -0.5m]);

   [XF] public void throws_a_FormatException_for_text_that_holds_no_value_of_the_type() =>
      Invoking(() => int.ParseInvariant("forty-two")).Must().Throw<FormatException>();

   [XF] public void given_NumberStyles_HexNumber_reads_a_hexadecimal_number() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => int.ParseInvariant("ff", NumberStyles.HexNumber)).Must().Be(255);

   [XF] public void given_NumberStyles_Number_reads_digits_grouped_by_commas_with_a_decimal_point_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => decimal.ParseInvariant("-1,234.5", NumberStyles.Number)).Must().Be(-1234.5m);

   [XF] public void given_NumberStyles_Integer_throws_a_FormatException_for_a_hexadecimal_number() =>
      Invoking(() => int.ParseInvariant("ff", NumberStyles.Integer)).Must().Throw<FormatException>();

   [XF] public void the_culture_of_these_specifications_reads_a_negative_integer_written_with_its_minus_sign() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => int.Parse($"{MinusSign}42", CultureInfo.CurrentCulture)).Must().Be(-42);

   [XF] public void the_culture_of_these_specifications_reads_a_date_day_first() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => DateTime.Parse("12/10/2026 14:30:00", CultureInfo.CurrentCulture))
        .Must().Be(new DateTime(2026, 10, 12, 14, 30, 0, DateTimeKind.Unspecified));
}
