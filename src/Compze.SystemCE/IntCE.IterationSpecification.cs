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
}
