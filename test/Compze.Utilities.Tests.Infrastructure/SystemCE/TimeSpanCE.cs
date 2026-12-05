using System.Globalization;

namespace Compze.Utilities.Tests.Infrastructure.SystemCE;

/// <summary>A collection of extensions to work with timespans</summary>
public static class TimeSpanCE
{
   static readonly TimeSpan OneMicrosecond = 1.Microseconds();
   static readonly TimeSpan OneMillisecond = 1.Milliseconds();

   const long TicksPerMillisecond = TimeSpan.TicksPerMillisecond; //10000
   const long TicksPerMicroSecond = TicksPerMillisecond / 1000;   //10
   const double MicrosecondsPerTick = 1.0 / TicksPerMicroSecond;  //0.1

   const double TicksPerNanosecond = TicksPerMicroSecond / 1000.0; //0.01
   const double NanosecondsPerTick = 1.0 / TicksPerNanosecond;     //100.0

   static TimeSpan Ticks(this long ticks) => TimeSpan.FromTicks(ticks);

   static double TotalNanoseconds(this TimeSpan @this) => @this.Ticks * NanosecondsPerTick;

   static double TotalMicroseconds(this TimeSpan self) => self.Ticks * MicrosecondsPerTick;

   static TimeSpan Microseconds(this int microseconds) => (microseconds * TicksPerMicroSecond).Ticks();

   /// <summary>Returns a TimeSpan <paramref name="this"/> milliseconds long.</summary>
   public static TimeSpan Milliseconds(this int @this) => TimeSpan.FromMilliseconds(@this);

   /// <summary>Returns a TimeSpan <paramref name="this"/> milliseconds long.</summary>
   public static TimeSpan Milliseconds(this long @this) => TimeSpan.FromMilliseconds(@this);

   /// <summary>Returns a TimeSpan <paramref name="this"/> milliseconds long.</summary>
   public static TimeSpan Milliseconds(this double @this) => TimeSpan.FromMilliseconds(@this);

   /// <summary>Returns a TimeSpan <paramref name="this"/> seconds long.</summary>
   public static TimeSpan Seconds(this int @this) => TimeSpan.FromSeconds(@this);

   /// <summary>Returns a TimeSpan <paramref name="this"/> seconds long.</summary>
   public static TimeSpan Seconds(this long @this) => TimeSpan.FromSeconds(@this);

   /// <summary>Returns a TimeSpan <paramref name="this"/> seconds long.</summary>
   public static TimeSpan Seconds(this double @this) => TimeSpan.FromSeconds(@this);

   internal static TimeSpan MultiplyBy(this TimeSpan @this, double times) => TimeSpan.FromTicks((long)(@this.Ticks * times));

   static string ToStringInvariant(this TimeSpan @this, string format) => @this.ToString(format, CultureInfo.InvariantCulture);

   internal static string FormatReadable(this TimeSpan? time) => time == null ? "" : time.Value.FormatReadable();

   internal static string FormatReadable(this TimeSpan time)
   {
      if(time >= OneMillisecond)
      {
         var defaultFormattedWith7SecondDecimalPoints = time.ToStringInvariant(@"ss\.fffffff");

         var parts = defaultFormattedWith7SecondDecimalPoints.Split('.');
         var (integer, decimalPart) = (parts[0], parts[1]);

         // ReSharper disable once ReplaceSubstringWithRangeIndexer
         var d1 = decimalPart.Substring(0, 3);
         var d2 = decimalPart.Substring(3, 3);
         var d3 = decimalPart.Substring(6, 1);

         return $"{integer}.{d1}_{d2}_{d3}";
      }

      return time >= OneMicrosecond ? $"{time.TotalMicroseconds()} microseconds" : $"{time.TotalNanoseconds()} nanoseconds";
   }

   ///<summary>Returns the smallest timespans</summary>
   internal static TimeSpan Min(this IEnumerable<TimeSpan> @this) => @this.Min(currentTimeSpan => currentTimeSpan.TotalMilliseconds).Milliseconds();

   ///<summary>Returns the largest timespans</summary>
   internal static TimeSpan Max(this IEnumerable<TimeSpan> @this) => @this.Max(currentTimeSpan => currentTimeSpan.TotalMilliseconds).Milliseconds();

   ///<summary>Returns the sum of the timespans</summary>
   internal static TimeSpan Sum(this IEnumerable<TimeSpan> @this) => @this.Sum(currentTimeSpan => currentTimeSpan.TotalMilliseconds).Milliseconds();

   ///<summary>Returns the average of the timespans</summary>
   internal static TimeSpan Average(this IEnumerable<TimeSpan> @this) => @this.Average(currentTimeSpan => currentTimeSpan.TotalMilliseconds).Milliseconds();
}
