using System.Runtime.CompilerServices;

namespace Compze.xUnitBDD.Tests.OverridingRunTestAsync;

/// <summary>An <see cref="XFAttribute">[XF]</see> that runs on the <see cref="DedicatedThread"/>.</summary>
[AttributeUsage(AttributeTargets.Method)]
sealed class XFOnDedicatedThreadAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
   : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
{
   protected override ValueTask RunTestAsync(Func<ValueTask> runTest) => DedicatedThread.Instance.RunAsync(runTest);
}
