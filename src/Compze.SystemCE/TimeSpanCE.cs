namespace Compze.SystemCE;

///<summary>Conveniences for <see cref="TimeSpan"/>: a time span from a number of a unit that reads as it would be said, such as<br/>
/// <c>5.Seconds()</c> for <c>TimeSpan.FromSeconds(5)</c>.</summary>
public static class TimeSpanCE
{
   extension(int @this)
   {
      ///<summary>A <see cref="TimeSpan"/> this many milliseconds long.</summary>
      public TimeSpan Milliseconds() => TimeSpan.FromMilliseconds(@this);

      ///<summary>A <see cref="TimeSpan"/> this many seconds long.</summary>
      public TimeSpan Seconds() => TimeSpan.FromSeconds(@this);

      ///<summary>A <see cref="TimeSpan"/> this many minutes long.</summary>
      public TimeSpan Minutes() => TimeSpan.FromMinutes(@this);

      ///<summary>A <see cref="TimeSpan"/> this many hours long.</summary>
      public TimeSpan Hours() => TimeSpan.FromHours(@this);

      ///<summary>A <see cref="TimeSpan"/> this many days long.</summary>
      public TimeSpan Days() => TimeSpan.FromDays(@this);
   }

   extension(long @this)
   {
      ///<summary>A <see cref="TimeSpan"/> this many milliseconds long.</summary>
      public TimeSpan Milliseconds() => TimeSpan.FromMilliseconds(@this);

      ///<summary>A <see cref="TimeSpan"/> this many seconds long.</summary>
      public TimeSpan Seconds() => TimeSpan.FromSeconds(@this);

      ///<summary>A <see cref="TimeSpan"/> this many minutes long.</summary>
      public TimeSpan Minutes() => TimeSpan.FromMinutes(@this);

      ///<summary>A <see cref="TimeSpan"/> this many hours long.</summary>
      public TimeSpan Hours() => TimeSpan.FromHours(@this);

      ///<summary>A <see cref="TimeSpan"/> this many days long.</summary>
      public TimeSpan Days() => TimeSpan.FromDays(@this);
   }

   extension(double @this)
   {
      ///<summary>A <see cref="TimeSpan"/> this many milliseconds long.</summary>
      public TimeSpan Milliseconds() => TimeSpan.FromMilliseconds(@this);

      ///<summary>A <see cref="TimeSpan"/> this many seconds long.</summary>
      public TimeSpan Seconds() => TimeSpan.FromSeconds(@this);

      ///<summary>A <see cref="TimeSpan"/> this many minutes long.</summary>
      public TimeSpan Minutes() => TimeSpan.FromMinutes(@this);

      ///<summary>A <see cref="TimeSpan"/> this many hours long.</summary>
      public TimeSpan Hours() => TimeSpan.FromHours(@this);

      ///<summary>A <see cref="TimeSpan"/> this many days long.</summary>
      public TimeSpan Days() => TimeSpan.FromDays(@this);
   }
}
