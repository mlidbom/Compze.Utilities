using System.Reflection;
using System.Runtime.CompilerServices;
using Compze.Must;
using Compze.Utilities.Tests.CodePolicies.Infrastructure;
using Compze.xUnitBDD;

namespace Compze.Utilities.Tests.CodePolicies;

///<summary>Libraries that depend on Compze.Threading await through its <c>caf()</c> except for <see cref="ApprovedConfigureAwaitCalls"/>.<br/>
/// The policy covers every <c>ConfigureAwait</c> that <c>caf()</c> replaces, including those of<br/>
/// <see cref="Task"/>, <see cref="Task{TResult}"/>, <see cref="ValueTask"/> and<br/>
/// <see cref="ValueTask{TResult}"/>, every overload, the one for the <see cref="IAsyncDisposable"/> of an <c>await using</c>, and those<br/>
/// for what an <c>await foreach</c> enumerates: of an <see cref="IAsyncEnumerable{T}"/>, and of the<br/>
/// <see cref="System.Runtime.CompilerServices.ConfiguredCancelableAsyncEnumerable{T}"/> that its <c>WithCancellation</c> gives.</summary>
///<remarks>Which libraries: Compze.Must, the one library here built on Compze.Threading, <see cref="LibrariesThatAwaitThroughCaf"/>. The other libraries<br/>
/// must not depend on Compze.Threading, where caf lives, and await through <c>ConfigureAwait(false)</c> or not at all:<br/>
/// <see cref="LibrariesThatMustNotDependOnCompzeThreading"/>. Every library is in one of the two lists, or the policy fails.</remarks>
///<remarks>Why: <c>ConfigureAwait(false)</c> only declines to resume on a captured <see cref="SynchronizationContext"/>, so the code<br/>
/// after the await still runs on whatever thread completed the task, which may be a thread outside the thread pool whose owner never<br/>
/// meant to run it. caf resumes on the thread pool. CA2007 flags an await configured by nothing, but accepts<br/>
/// <c>ConfigureAwait(false)</c>, and without this policy the gap reopened once in Compze.</remarks>
///<remarks>The compiled IL identifies each call, including calls inside lambdas, local functions and async methods.<br/>
/// A call also counts when its awaitable is returned instead of awaited where the call is made.<br/>
/// Each approval covers one call in one member. An extra call in that same member also fails the policy.</remarks>
public static partial class AwaitThroughCafPolicy
{
   [XF] public static void Only_the_approved_calls_to_ConfigureAwait_occur_in_libraries_that_await_through_caf()
   {
      AssemblyLoader.EnsureTheAssembliesOfThisRepositoryAreLoaded();

      CallsToAConfigureAwaitThatCafReplacesIn(AppDomain.CurrentDomain.AllLibraryAssembliesOfThisRepository()
                                                       .Where(assembly => LibrariesThatAwaitThroughCaf.Contains(assembly.GetName().Name!))
                                                       .SelectMany(assembly => assembly.GetTypes()))
        .Must().SequenceEqual(ApprovedConfigureAwaitCalls);
   }

   ///<summary>Keeps a library from escaping the policy by being in neither list: each library added to this repository is either one that<br/>
   /// awaits through caf, and is scanned, or one that must not depend on Compze.Threading.</summary>
   [XF] public static void Every_library_either_awaits_through_caf_or_must_not_depend_on_Compze_Threading()
   {
      ThisRepository.LibraryProjectNames
                    .Where(library => !LibrariesThatAwaitThroughCaf.Contains(library) && !LibrariesThatMustNotDependOnCompzeThreading.Contains(library))
                    .Order(StringComparer.Ordinal)
                    .Must().SequenceEqual([]);
   }

   ///<summary>What the policy reaches: each of those ConfigureAwait methods, wherever the compiler puts the code that calls it, awaited<br/>
   /// or not. Without this, a change to how the compiler emits awaits could blind the policy, and it would pass having found nothing.</summary>
   [XF] public static void It_finds_each_call_to_a_ConfigureAwait_that_caf_replaces_in_any_member_whether_awaited_or_not()
   {
      var member = typeof(CodeThatCallsEachConfigureAwaitThatCafReplaces).FullName;
      CallsToAConfigureAwaitThatCafReplacesIn(typeof(CodeThatCallsEachConfigureAwaitThatCafReplaces).AndTheTypesNestedInIt())
        .Must().SequenceEqual([
            $"{member}.{nameof(CodeThatCallsEachConfigureAwaitThatCafReplaces.AwaitsATaskConfiguredByOptions)} calls Task.ConfigureAwait(ConfigureAwaitOptions)",
            $"{member}.{nameof(CodeThatCallsEachConfigureAwaitThatCafReplaces.AwaitsATaskOfAResultConfiguredByOptions)} calls Task<Int32>.ConfigureAwait(ConfigureAwaitOptions)",
            $"{member}.{nameof(CodeThatCallsEachConfigureAwaitThatCafReplaces.AwaitsATaskOfAnAsyncMethod)} calls Task.ConfigureAwait(Boolean)",
            $"{member}.{nameof(CodeThatCallsEachConfigureAwaitThatCafReplaces.AwaitsAValueTask)} calls ValueTask.ConfigureAwait(Boolean)",
            $"{member}.{nameof(CodeThatCallsEachConfigureAwaitThatCafReplaces.AwaitsAValueTaskOfAResult)} calls ValueTask<Int32>.ConfigureAwait(Boolean)",
            $"{member}.{nameof(CodeThatCallsEachConfigureAwaitThatCafReplaces.AwaitsInALambda)} calls Task.ConfigureAwait(Boolean)",
            $"{member}.{nameof(CodeThatCallsEachConfigureAwaitThatCafReplaces.AwaitsInALocalFunction)} calls Task.ConfigureAwait(Boolean)",
            $"{member}.{nameof(CodeThatCallsEachConfigureAwaitThatCafReplaces.DisposesInAnAwaitUsing)} calls TaskAsyncEnumerableExtensions.ConfigureAwait(IAsyncDisposable, Boolean)",
            $"{member}.{nameof(CodeThatCallsEachConfigureAwaitThatCafReplaces.EnumeratesInAnAwaitForeach)} calls TaskAsyncEnumerableExtensions.ConfigureAwait(IAsyncEnumerable<Int32>, Boolean)",
            $"{member}.{nameof(CodeThatCallsEachConfigureAwaitThatCafReplaces.EnumeratesWithACancellationTokenInAnAwaitForeach)} calls ConfiguredCancelableAsyncEnumerable<Int32>.ConfigureAwait(Boolean)",
            $"{member}.{nameof(CodeThatCallsEachConfigureAwaitThatCafReplaces.ReturnsATaskConfiguredButNotAwaited)} calls Task.ConfigureAwait(Boolean)"
         ]);
   }

   ///<summary>The libraries that await through caf: those built on Compze.Threading, where it lives, in its own repository.</summary>
   static readonly IReadOnlySet<string> LibrariesThatAwaitThroughCaf = new HashSet<string>(StringComparer.Ordinal)
   {
      "Compze.Must"
   };

   ///<summary>The libraries that must not depend on Compze.Threading, so caf can't reach them: they await through the BCL's<br/>
   /// <c>ConfigureAwait(false)</c>, or not at all. The netstandard2.0 libraries, Compze.Internals.Contracts, Compze.Unit and Compze.Underscore,<br/>
   /// can't reference Compze.Threading, which targets .NET 11; their awaits use <c>ConfigureAwait(false)</c>, each with Magnus's<br/>
   /// approval of 2026-11-28 where it is written. The xUnit family stays off Compze.Threading as well.<br/>
   /// Compze.SystemBX, conveniences over the BCL, stays below Compze.Threading, so that every library here may use it.<br/>
   /// Compze.CodePolicies.Analyzers runs in the compiler, with no dependencies.</summary>
   static readonly IReadOnlySet<string> LibrariesThatMustNotDependOnCompzeThreading = new HashSet<string>(StringComparer.Ordinal)
   {
      "Compze.CodePolicies.Analyzers", "Compze.Internals.Contracts", "Compze.Unit", "Compze.Underscore", "Compze.SystemBX", "Compze.xUnit", "Compze.xUnitBDD", "Compze.xUnitMatrix"
   };

   static readonly IReadOnlyList<string> ApprovedConfigureAwaitCalls =
   [
      $"{typeof(MustActions).FullName}.{nameof(MustActions.ThrowAsync)} calls Task.ConfigureAwait(Boolean)"
   ];

   ///<summary>The types whose ConfigureAwait methods caf replaces, each of them: the tasks', the one of what <c>WithCancellation</c><br/>
   /// gives an <c>await foreach</c>, and <see cref="TaskAsyncEnumerableExtensions"/>' for an <c>await using</c> and an<br/>
   /// <c>await foreach</c>.</summary>
   static readonly IReadOnlySet<Type> TypesWhoseConfigureAwaitCafReplaces = new HashSet<Type>
   {
      typeof(Task), typeof(Task<>), typeof(ValueTask), typeof(ValueTask<>), typeof(ConfiguredCancelableAsyncEnumerable<>), typeof(TaskAsyncEnumerableExtensions)
   };

   const BindingFlags DeclaredByTheType = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

   static List<string> CallsToAConfigureAwaitThatCafReplacesIn(IEnumerable<Type> types) =>
   [
      .. types.SelectMany(type => type.GetMethods(DeclaredByTheType).Concat<MethodBase>(type.GetConstructors(DeclaredByTheType)))
              .SelectMany(method => method.MethodsItsBodyCalls()
                                          .Where(IsAConfigureAwaitThatCafReplaces)
                                          .Select(configureAwait => $"{method.TypeAndMemberItWasWrittenIn()} calls {configureAwait.ReadableSignature()}"))
              .Order(StringComparer.Ordinal)
   ];

   static bool IsAConfigureAwaitThatCafReplaces(MethodBase method) =>
      method.Name == nameof(Task.ConfigureAwait) && TypesWhoseConfigureAwaitCafReplaces.Contains(GenericTypeDefinitionOf(method.DeclaringType!));

   static Type GenericTypeDefinitionOf(Type type) => type.IsGenericType ? type.GetGenericTypeDefinition() : type;
}
