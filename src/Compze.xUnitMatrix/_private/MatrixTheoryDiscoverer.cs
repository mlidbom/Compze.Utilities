using Xunit;
using Xunit.Sdk;
using Xunit.v3;
using Compze.xUnit._internal;

namespace Compze.xUnitMatrix._private;

#pragma warning  disable CA1812 // Avoid uninstantiated internal classes # this is used by xUnit via reflection
class MatrixTheoryDiscoverer : TheoryDiscoverer
{
   public override async ValueTask<IReadOnlyCollection<IXunitTestCase>> Discover(
      ITestFrameworkDiscoveryOptions discoveryOptions,
      IXunitTestMethod testMethod,
      IFactAttribute factAttribute)
   {
      if(ExclusiveTest.FindInheritedTestCases(discoveryOptions, testMethod, factAttribute, isReplaceableByFact: false) is {} inheritedTestCases)
         return inheritedTestCases;

      if(GetConfigurationError((MatrixTheoryAttribute)factAttribute, testMethod) is {} configurationError)
         return [FailingTestCase.New(testMethod, factAttribute, discoveryOptions, message: configurationError)];

      var theoryTestCases = await base.Discover(new ReadOnlyDiscoveryOptionsWithTheoryPreEnumeration(discoveryOptions), testMethod, factAttribute).ConfigureAwait(false);
      return [..theoryTestCases.Select(ToMatrixTestCase)];
   }

   /// <summary>
   /// Why <paramref name="matrix"/> cannot run <paramref name="testMethod"/>, or <see langword="null"/> when it can.
   /// </summary>
   /// <remarks>
   /// Asked before xUnit's theory discovery reads the combinations, because that discovery hides why reading them failed: it
   /// falls back to a single test case, which <see cref="CreateUnexpandedCombinationsError"/> can only report as not expanded,
   /// and reports the exception only as a diagnostic message.
   /// </remarks>
   static string? GetConfigurationError(MatrixTheoryAttribute matrix, IXunitTestMethod testMethod)
   {
      try
      {
         _ = matrix.GetCombinationRows(testMethod.Method);
         return null;
      }
      catch(InvalidMatrixConfigurationException exception)
      {
         return exception.Message;
      }
#pragma warning disable CA1031 // Thrown out of Discover, an exception makes xUnit drop the rest of the test class's tests and say why only in a diagnostic message; a failing test is the one place it reaches the developer.
      catch(Exception exception)
#pragma warning restore CA1031
      {
         return $"Reading the matrix's configuration threw an exception:{Environment.NewLine}{exception}";
      }
   }

   static IXunitTestCase ToMatrixTestCase(IXunitTestCase theoryTestCase) => theoryTestCase switch
   {
      IXunitDelayEnumeratedTestCase unexpandedTestCase => CreateUnexpandedCombinationsError(unexpandedTestCase),
      XunitTestCase combinationTestCase => new MatrixCombinationTestCase(combinationTestCase),
      _ => theoryTestCase // ExecutionErrorTestCase and other special cases already carry their own outcome
   };

   /// <summary>
   /// xUnit can still decline to expand a theory into one test case per combination even though
   /// <see cref="ReadOnlyDiscoveryOptionsWithTheoryPreEnumeration"/> asks for it: when the attribute sets
   /// <see cref="TheoryAttribute.DisableDiscoveryEnumeration"/>, or when it falls back for a reason it reports only as a
   /// diagnostic message. Such a test cannot run as a matrix test, so it becomes a failing test saying so, instead of an
   /// obscure crash when it runs.
   /// </summary>
   static ExecutionErrorTestCase CreateUnexpandedCombinationsError(IXunitDelayEnumeratedTestCase theoryTestCase) =>
      new(theoryTestCase.TestMethod,
          theoryTestCase.TestCaseDisplayName,
          theoryTestCase.UniqueID,
          theoryTestCase.SourceFilePath,
          theoryTestCase.SourceLineNumber,
          "xUnit did not expand this matrix test into one test case per combination at discovery time, so it cannot run. "
        + $"If the matrix attribute sets {nameof(TheoryAttribute.DisableDiscoveryEnumeration)}, remove it. "
        + "Otherwise xUnit fell back for a reason it reports only as a diagnostic message: run with diagnostic messages enabled to see it.");
}
