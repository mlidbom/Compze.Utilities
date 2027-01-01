using Xunit.Sdk;
using Xunit.v3;

namespace Compze.xUnit._internal;

/// <summary>
/// A test case that fails with a message saying why, which a discoverer gives xUnit in place of a test that cannot run as
/// its author declared it.
/// </summary>
/// <remarks>
/// The test runner lists it under the test's name and source location, and it fails when run, so the author sees why.<br/>
/// An exception thrown out of discovery instead would reach no one: xUnit reports it only as a diagnostic message.
/// </remarks>
static class FailingTestCase
{
   /// <summary>
   /// A test case of <paramref name="testMethod"/>, declared with <paramref name="testAttribute"/>, that fails with<br/>
   /// <paramref name="message"/>, which says why.
   /// </summary>
   public static ExecutionErrorTestCase New(
      IXunitTestMethod testMethod,
      IFactAttribute testAttribute,
      ITestFrameworkDiscoveryOptions discoveryOptions,
      string message)
   {
      var details = TestIntrospectionHelper.GetTestCaseDetails(discoveryOptions, testMethod, testAttribute);
      return new ExecutionErrorTestCase(details.ResolvedTestMethod,
                                        details.TestCaseDisplayName,
                                        details.UniqueID,
                                        details.SourceFilePath,
                                        details.SourceLineNumber,
                                        message);
   }
}
