using Compze.Contracts;

namespace Compze.SystemCE;

public static partial class IntCE
{
   ///<summary>Where a sequence of integers starts, and the step from each to the next: what <see cref="IntCE.extension(int).By(int)"/> returns, for<br/>
   /// <see cref="IntCE.extension(IterationSpecification).Through(int)"/> or <see cref="IntCE.extension(IterationSpecification).Until(int)"/> to end, such as<br/>
   /// <c>0.By(2).Through(10)</c>.</summary>
   public readonly struct IterationSpecification : IEquatable<IterationSpecification>
   {
      internal IterationSpecification(int startValue, int stepSize)
      {
         StartValue = startValue;
         StepSize = stepSize;
      }

      internal int StartValue { get; }

      internal int StepSize { get; }

      ///<summary>Whether <paramref name="other"/> starts at the same integer, with the same step.</summary>
      public bool Equals(IterationSpecification other) => StartValue == other.StartValue && StepSize == other.StepSize;
      ///<summary>Whether <paramref name="obj"/> is an <see cref="IterationSpecification"/> that starts at the same integer, with the same step.</summary>
      public override bool Equals(object? obj) => obj is IterationSpecification other && Equals(other);

      ///<summary>A hash code of the start and the step, the same for equal specifications.</summary>
      public override int GetHashCode() => HashCode.Combine(StartValue, StepSize);

      ///<summary>Whether the two start at the same integer, with the same step.</summary>
      public static bool operator ==(IterationSpecification left, IterationSpecification right) => left.Equals(right);

      ///<summary>Whether the two differ in their start or their step.</summary>
      public static bool operator !=(IterationSpecification left, IterationSpecification right) => !left.Equals(right);
   }

   extension(int @this)
   {
      ///<summary>A sequence that starts at this integer and goes up by <paramref name="stepSize"/>, or down when it is negative: end it with<br/>
      /// <see cref="IntCE.extension(IterationSpecification).Through(int)"/> or <see cref="IntCE.extension(IterationSpecification).Until(int)"/>.</summary>
      ///<param name="stepSize">The step from each integer to the next. Not zero: a sequence that never moves never ends.</param>
      public IterationSpecification By(int stepSize)
      {
         Argument.Assert(stepSize != 0);
         return new IterationSpecification(@this, stepSize);
      }

      ///<summary>The integers from this one up to <paramref name="last"/>, both included: <c>1.Through(3)</c> is 1, 2, 3.<br/>
      /// Empty when <paramref name="last"/> is less than this integer.</summary>
      public IEnumerable<int> Through(int last) => @this.By(1).Through(last);

      ///<summary>The integers from this one up to <paramref name="end"/>, which is left out: <c>0.Until(3)</c> is 0, 1, 2.<br/>
      /// Empty when <paramref name="end"/> is not greater than this integer.</summary>
      public IEnumerable<int> Until(int end) => @this.By(1).Until(end);
   }

   extension(IterationSpecification @this)
   {
      ///<summary>The integers of the sequence up to <paramref name="last"/>, included when the sequence reaches it, or down to it for a<br/>
      /// negative step: <c>10.By(-3).Through(4)</c> is 10, 7, 4. Empty when the sequence starts past <paramref name="last"/>.</summary>
      public IEnumerable<int> Through(int last) => @this.While(current => @this.StepSize > 0 ? current <= last : current >= last);

      ///<summary>The integers of the sequence up to <paramref name="end"/>, which is left out, or down to it for a negative step:<br/>
      /// <c>10.By(-3).Until(4)</c> is 10, 7. Empty when the sequence starts at or past <paramref name="end"/>.</summary>
      public IEnumerable<int> Until(int end) => @this.While(current => @this.StepSize > 0 ? current < end : current > end);

      ///<summary>The integers of the sequence for as long as <paramref name="condition"/> holds. Counted in a <see cref="long"/>, so that a<br/>
      /// step past <see cref="int.MaxValue"/> or <see cref="int.MinValue"/> ends the sequence instead of wrapping around to the other end.</summary>
      IEnumerable<int> While(Func<long, bool> condition)
      {
         for(long current = @this.StartValue; condition(current); current += @this.StepSize)
         {
            yield return (int)current;
         }
      }
   }
}
