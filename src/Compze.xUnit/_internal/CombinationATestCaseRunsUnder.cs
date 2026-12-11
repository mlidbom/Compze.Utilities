namespace Compze.xUnit._internal;

/// <summary>
/// The combination of values that a test case runs under, such as the matrix combination of Compze.xUnitMatrix's that it runs<br/>
/// against: two are equal when they hold equal values, in the same order.
/// </summary>
/// <remarks>
/// Compze.xUnitMatrix runs each of its test cases under one, which <see cref="OfTheTestCaseThatRunsNow"/> gives as it runs.<br/>
/// Compze.xUnitBDD keeps a scenario apart for each, which the facts of a class that run under it share, since the class's<br/>
/// constructors may build the scenario from the combination.
/// </remarks>
sealed class CombinationATestCaseRunsUnder : IEquatable<CombinationATestCaseRunsUnder>
{
   static readonly AsyncLocal<CombinationATestCaseRunsUnder?> TheOneThatRunsNow = new();

   readonly IReadOnlyList<object> _values;

   internal CombinationATestCaseRunsUnder(IEnumerable<object> values) => _values = [.. values];

   /// <summary>The combination that the test case that runs now runs under: null when it runs under none.</summary>
   internal static CombinationATestCaseRunsUnder? OfTheTestCaseThatRunsNow => TheOneThatRunsNow.Value;

   /// <summary>Runs <paramref name="testCase"/>, whose <see cref="OfTheTestCaseThatRunsNow"/> is this combination.</summary>
   internal async Task<TResult> RunUnderItAsync<TResult>(Func<Task<TResult>> testCase)
   {
      TheOneThatRunsNow.Value = this;
      try
      {
         return await testCase().ConfigureAwait(false);
      }
      finally
      {
         TheOneThatRunsNow.Value = null;
      }
   }

   public bool Equals(CombinationATestCaseRunsUnder? other) => other is not null && _values.SequenceEqual(other._values);

   public override bool Equals(object? obj) => obj is CombinationATestCaseRunsUnder other && Equals(other);

   public override int GetHashCode()
   {
      var hash = new HashCode();
      foreach(var value in _values) hash.Add(value);
      return hash.ToHashCode();
   }
}
