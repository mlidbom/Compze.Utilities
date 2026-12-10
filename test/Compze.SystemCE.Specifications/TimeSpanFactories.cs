namespace Compze.SystemCE.Specifications;

public class TimeSpanFactories
{
   [XF] public void Milliseconds_of_an_int_a_long_and_a_double() =>
      new[] { 1500.Milliseconds(), 1500L.Milliseconds(), 1500.0.Milliseconds() }.Must().SequenceEqual(Thrice(TimeSpan.FromMilliseconds(1500)));

   [XF] public void Seconds_of_an_int_a_long_and_a_double() =>
      new[] { 90.Seconds(), 90L.Seconds(), 90.0.Seconds() }.Must().SequenceEqual(Thrice(TimeSpan.FromSeconds(90)));

   [XF] public void Minutes_of_an_int_a_long_and_a_double() =>
      new[] { 90.Minutes(), 90L.Minutes(), 90.0.Minutes() }.Must().SequenceEqual(Thrice(TimeSpan.FromMinutes(90)));

   [XF] public void Hours_of_an_int_a_long_and_a_double() =>
      new[] { 36.Hours(), 36L.Hours(), 36.0.Hours() }.Must().SequenceEqual(Thrice(TimeSpan.FromHours(36)));

   [XF] public void Days_of_an_int_a_long_and_a_double() =>
      new[] { 3.Days(), 3L.Days(), 3.0.Days() }.Must().SequenceEqual(Thrice(TimeSpan.FromDays(3)));

   [XF] public void a_fraction_of_a_double_counts() => 1.5.Seconds().Must().Be(TimeSpan.FromMilliseconds(1500));

   static TimeSpan[] Thrice(TimeSpan timeSpan) => [timeSpan, timeSpan, timeSpan];
}
