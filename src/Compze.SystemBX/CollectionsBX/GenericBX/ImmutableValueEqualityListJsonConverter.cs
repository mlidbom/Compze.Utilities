using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Compze.Internals.Contracts;

namespace Compze.SystemBX.CollectionsBX.GenericBX;

///<summary>Lets <see cref="JsonSerializer"/> read and write an <see cref="ImmutableValueEqualityList{T}"/> as a JSON array.<br/>
/// The list already declares this converter. It is public so a source-generated <see cref="JsonSerializerContext"/> can create it.</summary>
public sealed class ImmutableValueEqualityListJsonConverter : JsonConverterFactory
{
   //review-naming: Does ImmutableValueEqualityListJsonConverter read as clearly as JsonStringEnumConverter for a factory?
   static readonly MethodInfo CreateForItemsOfType =
      typeof(ImmutableValueEqualityListJsonConverter).GetMethod(nameof(ForItemsOfType), BindingFlags.Static | BindingFlags.NonPublic)!;

   ///<summary>Whether <paramref name="typeToConvert"/> is an <see cref="ImmutableValueEqualityList{T}"/>.</summary>
   public override bool CanConvert(Type typeToConvert) =>
      typeToConvert.IsConstructedGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(ImmutableValueEqualityList<>);

   ///<summary>Creates the converter for a list of the requested item type.</summary>
   public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
   {
      Argument.Assert(CanConvert(typeToConvert));
      return (JsonConverter)CreateForItemsOfType.MakeGenericMethod(typeToConvert.GetGenericArguments()).Invoke(null, [options])!;
   }

   static JsonConverter ForItemsOfType<T>(JsonSerializerOptions options) => new Converter<T>(options);

   sealed class Converter<T>(JsonSerializerOptions options) : JsonConverter<ImmutableValueEqualityList<T>>
   {
      //review: Microsoft documents this API for generated code. Supplying the immutable collection metadata here lets
      //   System.Text.Json handle the whole array at once, keeping shared item references and array indexes in errors.
      readonly JsonTypeInfo<ImmutableValueEqualityList<T>> _list =
         JsonMetadataServices.CreateImmutableEnumerableInfo<ImmutableValueEqualityList<T>, T>(
            options, new() { NumberHandling = options.NumberHandling }, it => it.ToImmutableValueEqualityList());

      public override ImmutableValueEqualityList<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
      {
         if(reader.TokenType != JsonTokenType.StartArray) throw new JsonException();
         return JsonSerializer.Deserialize(ref reader, _list)!;
      }

      public override void Write(Utf8JsonWriter writer, ImmutableValueEqualityList<T> value, JsonSerializerOptions options) =>
         JsonSerializer.Serialize(writer, value, _list);
   }
}
