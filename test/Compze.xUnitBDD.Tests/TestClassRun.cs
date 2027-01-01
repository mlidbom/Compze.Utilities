using System.Collections.Concurrent;
using Xunit.Sdk;
using Xunit.v3;

namespace Compze.xUnitBDD.Tests;

///<summary>
/// A class of facts that xUnit's own class runner ran, as a test run runs a class: what xUnit reported, and what the class's<br/>
/// code recorded as it ran (<see cref="Record"/>). For specifications of what happens as xUnit runs a class that its own<br/>
/// facts can't see, such as what ends after its last fact.
///</summary>
///<remarks>
/// The classes it runs are internal, so that xUnit's own discovery skips them: only the specifications that run them do.
///</remarks>
sealed class TestClassRun
{
   static readonly AsyncLocal<ConcurrentQueue<string>?> CurrentRecord = new();

   readonly IReadOnlyList<IMessageSinkMessage> _reported;

   TestClassRun(RunSummary summary, IReadOnlyList<IMessageSinkMessage> reported, IReadOnlyList<string> recorded)
   {
      Summary = summary;
      _reported = reported;
      Recorded = recorded;
   }

   /// <summary>How many of the class's facts ran, failed and were skipped.</summary>
   public RunSummary Summary { get; }

   /// <summary>What the class's code recorded with <see cref="Record"/> as it ran, in order.</summary>
   public IReadOnlyList<string> Recorded { get; }

   /// <summary>For each fact that failed, the messages of its exception and of the exceptions inside it, one per line.</summary>
   public IReadOnlyList<string> FactFailures => [.. _reported.OfType<ITestFailed>().Select(GetMessages)];

   /// <summary>The messages of the exception the class failed to clean up with, such as its fixture's disposal's, one per line.</summary>
   public IReadOnlyList<string> CleanupFailures => [.. _reported.OfType<ITestClassCleanupFailure>().Select(GetMessages)];

   /// <summary>
   /// Runs the facts of <paramref name="testClass"/> with xUnit's class runner: all of them, or only those named in<br/>
   /// <paramref name="includedFacts"/>, as a filtered run would. With <see cref="ParallelMode.All"/>, xUnit runs them in parallel:<br/>
   /// as many at once as it likes, or up to two with <paramref name="parallelAlgorithm"/>.
   /// </summary>
   public static async Task<TestClassRun> RunAsync(Type testClass,
                                                   ParallelMode parallelMode = ParallelMode.None,
                                                   IReadOnlyCollection<string>? includedFacts = null,
                                                   ParallelAlgorithm? parallelAlgorithm = null)
   {
      var xunitTestClass = XunitDiscovery.CreateTestClass(testClass);
      var testCases = (await XunitDiscovery.TestCases(xunitTestClass)).Where(IsIncluded).ToList();

      var recorded = new ConcurrentQueue<string>();
      CurrentRecord.Value = recorded;
      using var reported = new ReportedMessages();
      await using var scheduler = CreateScheduler(parallelAlgorithm);
      await using var collectionFixtures = new FixtureMappingManager("Collection");
      using var cancellation = new CancellationTokenSource();

      var summary = await XunitTestClassRunner.Instance.Run(xunitTestClass,
                                                            testCases,
                                                            ExplicitOption.Off,
                                                            reported,
                                                            ExceptionAggregator.Create(),
                                                            cancellation,
                                                            parallelMode,
                                                            scheduler,
                                                            collectionFixtures);

      return new TestClassRun(summary, [.. reported.Messages], [.. recorded]);

      bool IsIncluded(IXunitTestCase testCase) => includedFacts?.Contains(testCase.TestMethod.Method.Name) ?? true;
   }

   static ExecutionScheduler CreateScheduler(ParallelAlgorithm? parallelAlgorithm) =>
      parallelAlgorithm is {} algorithm
         ? ExecutionScheduler.Create(maxParallelThreads: 2, algorithm)
         : ExecutionScheduler.CreateUnlimited();

   /// <summary>Records <paramref name="entry"/> in the run that runs the calling code, as it happens.</summary>
   public static void Record(string entry) => GetCurrentRecord().Enqueue(entry);

   /// <summary>What has been recorded so far in the run that runs the calling code, in order.</summary>
   public static IReadOnlyList<string> RecordedSoFar => [.. GetCurrentRecord()];

   static ConcurrentQueue<string> GetCurrentRecord() =>
      CurrentRecord.Value ?? throw new InvalidOperationException($"No {nameof(TestClassRun)} runs the calling code.");

   static string GetMessages(IErrorMetadata error) => string.Join(Environment.NewLine, error.Messages);

   sealed class ReportedMessages : IMessageBus
   {
      public ConcurrentQueue<IMessageSinkMessage> Messages { get; } = new();

      public bool QueueMessage(IMessageSinkMessage message)
      {
         Messages.Enqueue(message);
         return true;
      }

      public void Dispose() {}
   }
}
