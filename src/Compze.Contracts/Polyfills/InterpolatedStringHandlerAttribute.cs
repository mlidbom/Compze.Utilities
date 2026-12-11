// ReSharper disable once CheckNamespace — Must match the real attribute's namespace for the compiler to use it
namespace System.Runtime.CompilerServices;

/// <summary>Marks a type as an interpolated string handler, which the compiler builds an interpolated string <c>$"…"</c> into, piece by piece.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
sealed class InterpolatedStringHandlerAttribute : Attribute;
