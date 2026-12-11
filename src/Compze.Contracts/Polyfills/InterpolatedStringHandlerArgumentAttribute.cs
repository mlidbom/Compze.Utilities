// ReSharper disable once CheckNamespace — Must match the real attribute's namespace for the compiler to use it
namespace System.Runtime.CompilerServices;

/// <summary>Names the other arguments of a call that the compiler passes to the constructor of the interpolated string handler this parameter takes.</summary>
[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
sealed class InterpolatedStringHandlerArgumentAttribute(params string[] arguments) : Attribute
{
   // ReSharper disable once UnusedMember.Global
   public string[] Arguments { get; } = arguments;
}
