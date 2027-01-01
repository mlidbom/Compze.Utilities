using Xunit.Sdk;
using Xunit.v3;
using Compze.xUnit._internal;

namespace Compze.xUnitMatrix._private;

class MatrixCombinationTestCase : ConstructorArgumentForwardingTestCase, ISelfExecutingXunitTestCase
{
   static readonly IReadOnlyList<string> HiddenArgumentNames = ["components", "???"]; //the ???: is Xunit being confused because we have no arguments declared on the test methods.

   static string ReplaceArgumentNames(string testMethodName) =>
      HiddenArgumentNames.Aggregate(testMethodName, (current, hidden) => current.Replace($"{hidden}: ", "", StringComparison.Ordinal));

   // ReSharper disable once UnusedMember.Global
   [Obsolete("Called by deserializer", error: true)]
   public MatrixCombinationTestCase() {}

   public MatrixCombinationTestCase(XunitTestCase testCase)
      : base(testCase, testCaseDisplayName: ReplaceArgumentNames(testCase.TestCaseDisplayName))
   {}

   /// <summary>
   /// The combination this test case runs against: none for a matrix theory skipped as a whole, which xUnit discovers as one<br/>
   /// test case with no arguments, and runs only to report it skipped.
   /// </summary>
   MatrixCombination? Combination => TestMethodArguments.Length == 0 ? null : (MatrixCombination)TestMethodArguments[0]!;

   public async ValueTask<RunSummary> Run(
      ExplicitOption explicitOption,
      IMessageBus messageBus,
      object?[] constructorArguments,
      ExceptionAggregator aggregator,
      CancellationTokenSource cancellationTokenSource,
      ParallelMode parallelMode,
      ExecutionScheduler scheduler,
      FixtureMappingManager methodFixtureMappings)
   {
      return Combination is {} combination
                ? await combination.RunTestCaseAsync(RunWithoutArgumentsAsync).ConfigureAwait(false)
                : await RunWithoutArgumentsAsync().ConfigureAwait(false);

      async Task<RunSummary> RunWithoutArgumentsAsync()
      {
         var withoutArguments = new ArgumentDiscardingTestCase(this);
         await using(withoutArguments.ConfigureAwait(false))
            return await XunitRunnerHelper.RunXunitTestCase(withoutArguments,
                                                            messageBus,
                                                            cancellationTokenSource,
                                                            parallelMode,
                                                            scheduler,
                                                            aggregator,
                                                            explicitOption,
                                                            constructorArguments,
                                                            methodFixtureMappings).ConfigureAwait(false);
      }
   }
}
