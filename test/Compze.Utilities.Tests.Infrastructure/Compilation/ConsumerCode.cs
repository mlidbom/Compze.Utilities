using Microsoft.CodeAnalysis;

namespace Compze.Utilities.Tests.Infrastructure.Compilation;

/// <summary>Code that a <see cref="LibraryConsumer"/> has compiled, and what the compiler said about it.</summary>
public sealed class ConsumerCode
{
   readonly IReadOnlyList<Diagnostic> _warningsAndErrors;

   internal ConsumerCode(IReadOnlyList<Diagnostic> warningsAndErrors) => _warningsAndErrors = warningsAndErrors;

   /// <summary>The warnings and errors compiling the code gave, each as the compiler reports it: its location, id and message.</summary>
   public IReadOnlyList<string> WarningsAndErrors => [.._warningsAndErrors.Select(it => it.ToString())];

   /// <summary>The ids of the <see cref="WarningsAndErrors"/>, such as <c>CS8602</c>.</summary>
   public IReadOnlyList<string> WarningAndErrorIds => [.._warningsAndErrors.Select(it => it.Id)];
}
