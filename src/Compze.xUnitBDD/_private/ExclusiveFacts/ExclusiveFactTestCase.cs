using Compze.xUnit._internal;
using Xunit.Sdk;
using Xunit.v3;

namespace Compze.xUnitBDD._private.ExclusiveFacts;

/// <summary>A test whose <see cref="ExclusiveFactAttribute"/> runs it: see <see cref="ExclusiveFactAttribute.RunTestAsync"/>.</summary>
class ExclusiveFactTestCase : ConstructorArgumentForwardingTestCase, ISelfExecutingXunitTestCase
{
   [Obsolete("Called by deserializer")]
   // ReSharper disable once UnusedMember.Global
   public ExclusiveFactTestCase() {}

#pragma warning disable IDE0290
   // ReSharper disable once ConvertToPrimaryConstructor
   public ExclusiveFactTestCase(TestCaseDetails details, Dictionary<string, HashSet<string>> traits)
      : base(details, traits: traits) {}
#pragma warning restore IDE0290

   /// <summary>Runs the test case as xUnit runs one that doesn't run itself, but with <see cref="ExclusiveFactTestCaseRunner"/>.</summary>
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
      var tests = await aggregator.RunAsync(CreateTests, []).ConfigureAwait(true); // xUnit limits how many tests run in parallel with a SynchronizationContext, which the test must start in.
      if(aggregator.ToException() is {} testCreationFailure)
         return XunitRunnerHelper.FailTestCases(messageBus, cancellationTokenSource, [this], testCreationFailure);

      return await ExclusiveFactTestCaseRunner.Instance.Run(this,
                                                            tests,
                                                            messageBus,
                                                            aggregator,
                                                            cancellationTokenSource,
                                                            parallelMode,
                                                            scheduler,
                                                            TestCaseDisplayName,
                                                            SkipReason,
                                                            explicitOption,
                                                            constructorArguments,
                                                            methodFixtureMappings).ConfigureAwait(false);
   }
}
