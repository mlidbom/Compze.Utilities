using Newtonsoft.Json;

namespace Compze.Must._private.Serialization.Converters;

/// <summary>
/// The type rule of <see cref="ISerializationConfig{TValue}.SerializeAs{TReplaced}"/> and <see cref="MustSerialization.SerializeAs{TReplaced}"/>:
/// serializes, in place of every value of <typeparamref name="TReplaced"/>, the value the replacement returns for it.
/// </summary>
/// <remarks>
/// It is a value, as the <see cref="Rules.SerializationRules"/> it is a rule of are: two whose replacements are equal delegates, the same
/// method on the same target, are equal. A lambda that captures nothing is such a delegate each time its code runs; one that
/// captures a value, such as a local variable, is a delegate equal to no other.
/// </remarks>
class SerializeAsJsonConverter<TReplaced>(Func<TReplaced, object?> replacement) : WriteOnlyJsonConverter, IEquatable<SerializeAsJsonConverter<TReplaced>>
{
   readonly Func<TReplaced, object?> _replacement = replacement;

   public bool Equals(SerializeAsJsonConverter<TReplaced>? other) => other is not null && _replacement.Equals(other._replacement);
   public override bool Equals(object? obj) => Equals(obj as SerializeAsJsonConverter<TReplaced>);
   public override int GetHashCode() => _replacement.GetHashCode();

   public override bool CanConvert(Type objectType) => typeof(TReplaced).IsAssignableFrom(objectType);

   public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
      serializer.Serialize(writer, _replacement((TReplaced)value!));
}
