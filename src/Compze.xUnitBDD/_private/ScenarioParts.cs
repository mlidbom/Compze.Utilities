using System.Collections.Concurrent;
using Compze.xUnit._internal;
using Xunit.Sdk;

namespace Compze.xUnitBDD._private;

/// <summary>The parts of a <see cref="SharedScenario"/>: each is built once, and all that are disposable are disposed together, the last built first.</summary>
/// <remarks>It still references every part once it has disposed them: whoever disposes it must let go of it for them to be freed.</remarks>
sealed class ScenarioParts : IAsyncDisposable
{
   readonly ConcurrentDictionary<(CallLocation Location, TestCaseCombination? Combination), Lazy<object?>> _parts = new();
   readonly DisposalTracker _disposables = new();

   /// <summary>Disposes each part that is disposable, even when one disposed before it fails: then this throws, once all are disposed.</summary>
   public ValueTask DisposeAsync() => _disposables.DisposeAsync();

   /// <summary>
   /// The part that <paramref name="build"/> builds at <paramref name="location"/>, under the combination the fact that runs<br/>
   /// now runs under, if any: built by the first call, and the same for each call after it under that combination.
   /// </summary>
   internal TPart GetOrBuild<TPart>(CallLocation location, Func<TPart> build) =>
      (TPart)_parts.GetOrAdd((location, TestCaseCombination.Current),
                             _ => new Lazy<object?>(() => Build(build), LazyThreadSafetyMode.ExecutionAndPublication))
                   .Value!;

   object? Build<TPart>(Func<TPart> build)
   {
      var part = build();
      if(part is Task task) _disposables.AddAsyncAction(task.DisposeResultAsync);
      else _disposables.Add(part);
      return part;
   }
}
