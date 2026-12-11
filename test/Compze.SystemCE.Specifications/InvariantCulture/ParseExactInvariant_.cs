using System.Globalization;
using static Compze.Must.MustActions;
using static Compze.SystemCE.Specifications.InvariantCulture.ACultureThatFormatsUnlikeTheInvariantOne;

namespace Compze.SystemCE.Specifications.InvariantCulture;

public class ParseExactInvariant_
{
   [XF] public void reads_a_DateTime_with_the_invariant_cultures_abbreviation_of_the_month_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => DateTime.ParseExactInvariant("10 Dec 2026 14:30", "dd MMM yyyy HH:mm")).Must().Be(TheTenthOfDecember);

   [XF] public void reads_a_DateTimeOffset_with_the_invariant_cultures_abbreviation_of_the_month_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => DateTimeOffset.ParseExactInvariant("10 Dec 2026 14:30 +01:00", "dd MMM yyyy HH:mm zzz"))
        .Must().Be(new DateTimeOffset(TheTenthOfDecember, 1.Hours()));

   [XF] public void reads_a_DateOnly_with_the_invariant_cultures_abbreviation_of_the_month_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => DateOnly.ParseExactInvariant("10 Dec 2026", "dd MMM yyyy")).Must().Be(new DateOnly(2026, 12, 10));

   [XF] public void reads_a_TimeOnly_with_the_invariant_cultures_PM_designator_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => TimeOnly.ParseExactInvariant("2:30 PM", "h:mm tt")).Must().Be(new TimeOnly(14, 30));

   [XF] public void throws_a_FormatException_for_a_DateTime_with_white_space_around_it() =>
      Invoking(() => DateTime.ParseExactInvariant(" 10 Dec 2026 14:30 ", "dd MMM yyyy HH:mm")).Must().Throw<FormatException>();

   [XF] public void throws_a_FormatException_for_a_DateTimeOffset_with_white_space_around_it() =>
      Invoking(() => DateTimeOffset.ParseExactInvariant(" 10 Dec 2026 14:30 +01:00 ", "dd MMM yyyy HH:mm zzz")).Must().Throw<FormatException>();

   [XF] public void throws_a_FormatException_for_a_DateOnly_with_white_space_around_it() =>
      Invoking(() => DateOnly.ParseExactInvariant(" 10 Dec 2026 ", "dd MMM yyyy")).Must().Throw<FormatException>();

   [XF] public void throws_a_FormatException_for_a_TimeOnly_with_white_space_around_it() =>
      Invoking(() => TimeOnly.ParseExactInvariant(" 2:30 PM ", "h:mm tt")).Must().Throw<FormatException>();

   [XF] public void given_DateTimeStyles_AllowWhiteSpaces_reads_a_DateTime_with_white_space_around_it_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => DateTime.ParseExactInvariant(" 10 Dec 2026 14:30 ", "dd MMM yyyy HH:mm", DateTimeStyles.AllowWhiteSpaces))
        .Must().Be(TheTenthOfDecember);

   [XF] public void given_DateTimeStyles_AllowWhiteSpaces_reads_a_DateTimeOffset_with_white_space_around_it_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => DateTimeOffset.ParseExactInvariant(" 10 Dec 2026 14:30 +01:00 ", "dd MMM yyyy HH:mm zzz", DateTimeStyles.AllowWhiteSpaces))
        .Must().Be(new DateTimeOffset(TheTenthOfDecember, 1.Hours()));

   [XF] public void given_DateTimeStyles_AllowWhiteSpaces_reads_a_DateOnly_with_white_space_around_it_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => DateOnly.ParseExactInvariant(" 10 Dec 2026 ", "dd MMM yyyy", DateTimeStyles.AllowWhiteSpaces))
        .Must().Be(new DateOnly(2026, 12, 10));

   [XF] public void given_DateTimeStyles_AllowWhiteSpaces_reads_a_TimeOnly_with_white_space_around_it_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => TimeOnly.ParseExactInvariant(" 2:30 PM ", "h:mm tt", DateTimeStyles.AllowWhiteSpaces))
        .Must().Be(new TimeOnly(14, 30));

   [XF] public void the_culture_of_these_specifications_reads_no_date_with_the_invariant_cultures_abbreviation_of_the_month() =>
      Invoking(() => InACultureThatFormatsUnlikeTheInvariantOne(() => DateTime.ParseExact("10 Dec 2026 14:30", "dd MMM yyyy HH:mm", CultureInfo.CurrentCulture)))
        .Must().Throw<FormatException>();

   [XF] public void the_culture_of_these_specifications_reads_no_time_with_the_invariant_cultures_PM_designator() =>
      Invoking(() => InACultureThatFormatsUnlikeTheInvariantOne(() => TimeOnly.ParseExact("2:30 PM", "h:mm tt", CultureInfo.CurrentCulture)))
        .Must().Throw<FormatException>();
}
