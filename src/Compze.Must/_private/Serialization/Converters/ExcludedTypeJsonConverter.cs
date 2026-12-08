using Newtonsoft.Json;

namespace Compze.Must._private.Serialization.Converters;

/// <summary>
/// The type rule of <see cref="ISerializationConfig{TValue}.ExcludeType"/> and <see cref="MustSerialization.ExcludeType"/>:
/// writes every value of the excluded type, or of a type derived from it, as a short marker naming the value's type,
/// instead of serializing it.
/// </summary>
/// <remarks>
/// An open generic type, such as <c>typeof(List&lt;&gt;)</c>, excludes every type constructed from it and every type derived from one.
/// </remarks>
/// <remarks>
/// It is a value, as the <see cref="Rules.SerializationRules"/> it is a rule of are: two that exclude one type are equal.
/// </remarks>
class ExcludedTypeJsonConverter(Type excluded) : WriteOnlyJsonConverter, IEquatable<ExcludedTypeJsonConverter>
{
   readonly Type _excluded = excluded;

   public bool Equals(ExcludedTypeJsonConverter? other) => other is not null && _excluded == other._excluded;
   public override bool Equals(object? obj) => Equals(obj as ExcludedTypeJsonConverter);
   public override int GetHashCode() => _excluded.GetHashCode();

   public override bool CanConvert(Type objectType) =>
      _excluded.IsAssignableFrom(objectType) || _excluded.IsGenericTypeDefinition && IsConstructedFromTheExcludedDefinition(objectType);

   public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
      writer.WriteValue($"(excluded {value!.GetType().GetFullNameCompilable()})");

   bool IsConstructedFromTheExcludedDefinition(Type objectType) =>
      _excluded.IsInterface
         ? objectType.ImplementsGenericInterface(_excluded)
         : objectType.ClassInheritanceChain().Any(it => it.IsGenericType && it.GetGenericTypeDefinition() == _excluded);
}
