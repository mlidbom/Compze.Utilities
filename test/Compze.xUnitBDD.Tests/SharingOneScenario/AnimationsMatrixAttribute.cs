using System.Runtime.CompilerServices;
using Compze.xUnitMatrix;

namespace Compze.xUnitBDD.Tests.SharingOneScenario;

/// <summary>Runs a fact once with <see cref="Animations"/> on and once with them off, as a Compze.xUnitMatrix matrix theory.</summary>
sealed class AnimationsMatrixAttribute(
   [CallerFilePath] string? sourceFilePath = null,
   [CallerLineNumber] int sourceLineNumber = -1)
   : MatrixTheoryAttribute<Animations>(configurationFileName: null, sourceFilePath: sourceFilePath, sourceLineNumber: sourceLineNumber)
{
   /// <summary>Whether animations are on in the combination that the fact that runs now runs under.</summary>
   public static Animations Animations => CurrentDimensionValue1;
}
