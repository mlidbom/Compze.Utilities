using System.Reflection;

namespace Compze.Must._private.Serialization.Rules;

/// <summary>
/// A member Must leaves out when it serializes a value: the member named <paramref name="name"/> on <paramref name="declaringType"/>,
/// and on every type derived from it.
/// </summary>
class ExcludedMember(Type declaringType, string name) : IEquatable<ExcludedMember>
{
   readonly Type _declaringType = declaringType;
   readonly string _name = name;

   public static ExcludedMember Of(MemberInfo member) => new(member.DeclaringType._assert().NotNull(), member.Name);

   public bool Matches(Type objectType, MemberInfo member) => member.Name == _name && _declaringType.IsAssignableFrom(objectType);

   public bool Equals(ExcludedMember? other) => other is not null && _declaringType == other._declaringType && _name == other._name;
   public override bool Equals(object? obj) => Equals(obj as ExcludedMember);
   public override int GetHashCode() => HashCode.Combine(_declaringType, _name);
}
