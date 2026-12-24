using Compze.Internals.Contracts.Exceptions;
using static Compze.Must.MustActions;

namespace Compze.SystemBX.Specifications;

public class ToUniversalTimeRequiringKind_
{
   public class of_a_UTC_time
   {
      readonly DateTime _utcTime = new(2026, 12, 19, 14, 30, 0, DateTimeKind.Utc);
      readonly DateTime _converted;
      public of_a_UTC_time() => _converted = _utcTime.ToUniversalTimeRequiringKind();

      [XF] public void is_the_same_date_and_time() => _converted.Must().Be(_utcTime);
      [XF] public void is_of_UTC_kind() => _converted.Kind.Must().Be(DateTimeKind.Utc);
   }

   public class of_a_local_time
   {
      readonly DateTime _localTime = new(2026, 12, 19, 14, 30, 0, DateTimeKind.Local);
      readonly DateTime _converted;
      public of_a_local_time() => _converted = _localTime.ToUniversalTimeRequiringKind();

      [XF] public void is_the_same_instant() => new DateTimeOffset(_converted).Must().Be(new DateTimeOffset(_localTime));
      [XF] public void is_of_UTC_kind() => _converted.Kind.Must().Be(DateTimeKind.Utc);
   }

   [XF] public void of_a_time_of_unspecified_kind_throws_an_ArgumentAssertionFailedException() =>
      Invoking(() => new DateTime(2026, 12, 19, 14, 30, 0, DateTimeKind.Unspecified).ToUniversalTimeRequiringKind())
        .Must().Throw<ArgumentAssertionFailedException>();
}
