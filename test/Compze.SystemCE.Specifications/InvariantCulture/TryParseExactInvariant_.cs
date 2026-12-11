using System.Globalization;
using static Compze.SystemCE.Specifications.InvariantCulture.ACultureThatFormatsUnlikeTheInvariantOne;

namespace Compze.SystemCE.Specifications.InvariantCulture;

public class TryParseExactInvariant_
{
   [XF] public void reads_a_DateTime_with_the_invariant_cultures_abbreviation_of_the_month_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (DateTime.TryParseExactInvariant("10 Dec 2026 14:30", "dd MMM yyyy HH:mm", out var value), value))
        .Must().Be((true, TheTenthOfDecember));

   [XF] public void reads_a_DateTimeOffset_with_the_invariant_cultures_abbreviation_of_the_month_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (DateTimeOffset.TryParseExactInvariant("10 Dec 2026 14:30 +01:00", "dd MMM yyyy HH:mm zzz", out var value), value))
        .Must().Be((true, new DateTimeOffset(TheTenthOfDecember, 1.Hours())));

   [XF] public void reads_a_DateOnly_with_the_invariant_cultures_abbreviation_of_the_month_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (DateOnly.TryParseExactInvariant("10 Dec 2026", "dd MMM yyyy", out var value), value))
        .Must().Be((true, new DateOnly(2026, 12, 10)));

   [XF] public void reads_a_TimeOnly_with_the_invariant_cultures_PM_designator_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (TimeOnly.TryParseExactInvariant("2:30 PM", "h:mm tt", out var value), value))
        .Must().Be((true, new TimeOnly(14, 30)));

   [XF] public void returns_false_without_throwing_for_a_DateTime_with_white_space_around_it() =>
      (DateTime.TryParseExactInvariant(" 10 Dec 2026 14:30 ", "dd MMM yyyy HH:mm", out var value), value).Must().Be((false, default(DateTime)));

   [XF] public void returns_false_without_throwing_for_a_DateTimeOffset_with_white_space_around_it() =>
      (DateTimeOffset.TryParseExactInvariant(" 10 Dec 2026 14:30 +01:00 ", "dd MMM yyyy HH:mm zzz", out var value), value)
        .Must().Be((false, default(DateTimeOffset)));

   [XF] public void returns_false_without_throwing_for_a_DateOnly_with_white_space_around_it() =>
      (DateOnly.TryParseExactInvariant(" 10 Dec 2026 ", "dd MMM yyyy", out var value), value).Must().Be((false, default(DateOnly)));

   [XF] public void returns_false_without_throwing_for_a_TimeOnly_with_white_space_around_it() =>
      (TimeOnly.TryParseExactInvariant(" 2:30 PM ", "h:mm tt", out var value), value).Must().Be((false, default(TimeOnly)));

   [XF] public void given_DateTimeStyles_AllowWhiteSpaces_reads_a_DateTime_with_white_space_around_it_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (DateTime.TryParseExactInvariant(" 10 Dec 2026 14:30 ", "dd MMM yyyy HH:mm", DateTimeStyles.AllowWhiteSpaces, out var value),
                                                        value))
        .Must().Be((true, TheTenthOfDecember));

   [XF] public void given_DateTimeStyles_AllowWhiteSpaces_reads_a_DateTimeOffset_with_white_space_around_it_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (DateTimeOffset.TryParseExactInvariant(" 10 Dec 2026 14:30 +01:00 ",
                                                                                              "dd MMM yyyy HH:mm zzz",
                                                                                              DateTimeStyles.AllowWhiteSpaces,
                                                                                              out var value),
                                                        value))
        .Must().Be((true, new DateTimeOffset(TheTenthOfDecember, 1.Hours())));

   [XF] public void given_DateTimeStyles_AllowWhiteSpaces_reads_a_DateOnly_with_white_space_around_it_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (DateOnly.TryParseExactInvariant(" 10 Dec 2026 ", "dd MMM yyyy", DateTimeStyles.AllowWhiteSpaces, out var value), value))
        .Must().Be((true, new DateOnly(2026, 12, 10)));

   [XF] public void given_DateTimeStyles_AllowWhiteSpaces_reads_a_TimeOnly_with_white_space_around_it_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => (TimeOnly.TryParseExactInvariant(" 2:30 PM ", "h:mm tt", DateTimeStyles.AllowWhiteSpaces, out var value), value))
        .Must().Be((true, new TimeOnly(14, 30)));

   [XF] public void returns_false_without_throwing_for_null_with_and_without_DateTimeStyles() =>
      new[]
      {
         DateTime.TryParseExactInvariant(null, "dd MMM yyyy HH:mm", out _),
         DateTime.TryParseExactInvariant(null, "dd MMM yyyy HH:mm", DateTimeStyles.None, out _),
         DateTimeOffset.TryParseExactInvariant(null, "dd MMM yyyy HH:mm zzz", out _),
         DateTimeOffset.TryParseExactInvariant(null, "dd MMM yyyy HH:mm zzz", DateTimeStyles.None, out _),
         DateOnly.TryParseExactInvariant(null, "dd MMM yyyy", out _),
         DateOnly.TryParseExactInvariant(null, "dd MMM yyyy", DateTimeStyles.None, out _),
         TimeOnly.TryParseExactInvariant(null, "h:mm tt", out _),
         TimeOnly.TryParseExactInvariant(null, "h:mm tt", DateTimeStyles.None, out _)
      }.Must().SequenceEqual([false, false, false, false, false, false, false, false]);
}
