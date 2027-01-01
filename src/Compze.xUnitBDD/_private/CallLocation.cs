using System.Reflection;

namespace Compze.xUnitBDD._private;

/// <summary>
/// Identifies a step in a <see cref="SharedScenario"/> by the file and line of the call to<br/>
/// <see cref="ISharesOneScenario.BuildOnce{TPart}"/> or <see cref="ISharesOneScenario.RunOnce"/> and the method passed to it.
/// </summary>
/// <remarks>The method that builds the part tells two calls on one line apart, which the file and line alone can't.</remarks>
sealed class CallLocation(string file, int line, MethodInfo buildMethod) : IEquatable<CallLocation>
{
   readonly string _file = file;
   readonly int _line = line;
   readonly MethodInfo _buildMethod = buildMethod;

   public bool Equals(CallLocation? other) =>
      other is not null && _line == other._line && _file == other._file && _buildMethod.Equals(other._buildMethod);

   public override bool Equals(object? obj) => obj is CallLocation other && Equals(other);

   public override int GetHashCode() => HashCode.Combine(_file, _line, _buildMethod);
}
