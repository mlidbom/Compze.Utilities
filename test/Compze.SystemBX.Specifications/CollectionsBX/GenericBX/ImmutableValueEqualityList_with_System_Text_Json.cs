using System.Text.Json;
using System.Text.Json.Serialization;
using Compze.SystemBX.CollectionsBX.GenericBX;
using static Compze.Must.MustActions;

namespace Compze.SystemBX.Specifications.CollectionsBX.GenericBX;

public partial class ImmutableValueEqualityList_with_System_Text_Json
{
   readonly Palette _palette = new(["red", null, "green", "red"]);
   readonly ImmutableValueEqualityList<ImmutableValueEqualityList<int>> _lists = [[1, 2], [], [3]];
   readonly ImmutableValueEqualityList<byte> _bytes = [0, 255];

   [XF] public void writes_a_plain_array() =>
      JsonSerializer.Serialize(_palette.Colours).Must().Be("""["red",null,"green","red"]""");

   [XF] public void reads_back_the_same_items_in_order_including_nulls_and_duplicates() =>
      RoundTrip(_palette.Colours).Must().Be(_palette.Colours);

   [XF] public void a_record_holding_the_list_reads_back_equal() =>
      RoundTrip(_palette).Must().Be(_palette);

   [XF] public void a_source_generated_context_covering_the_record_and_item_type_round_trips_the_record() =>
      JsonSerializer.Deserialize(JsonSerializer.Serialize(_palette, PaletteJson.Default.Palette), PaletteJson.Default.Palette).Must().Be(_palette);

   [XF] public void reads_back_a_list_of_lists() =>
      RoundTrip(_lists).Must().Be(_lists);

   [XF] public void reads_null_as_null() =>
      JsonSerializer.Deserialize<ImmutableValueEqualityList<int>>("null").Must().BeNull();

   [XF] public void reads_an_empty_array_as_an_empty_list() =>
      JsonSerializer.Deserialize<ImmutableValueEqualityList<int>>("[]").Must().BeEmpty();

   [XF] public void rejects_an_object_where_an_array_is_expected() =>
      Invoking(() => JsonSerializer.Deserialize<ImmutableValueEqualityList<int>>("{}")).Must().Throw<JsonException>();

   [XF] public void an_item_error_identifies_the_array_index_and_property() =>
      Invoking(() => JsonSerializer.Deserialize<ImmutableValueEqualityList<Palette>>("""[{"Colours":[]},{"Colours":42}]"""))
        .Must().Throw<JsonException>().Which.Path.Must().Be("$[1].Colours");

   [XF] public void an_invalid_number_is_reported_at_its_index() =>
      Invoking(() => JsonSerializer.Deserialize<ImmutableValueEqualityList<int>>("""[1,2,"three"]"""))
        .Must().Throw<JsonException>().Which.Path.Must().Be("$[2]");

   [XF] public void reads_bytes_as_numbers_in_an_array() =>
      JsonSerializer.Deserialize<ImmutableValueEqualityList<byte>>("[0,255]").Must().Be(_bytes);

   [XF] public void writes_bytes_as_numbers_in_an_array() =>
      JsonSerializer.Serialize(_bytes).Must().Be("[0,255]");

   static T? RoundTrip<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value));

   sealed record Palette(ImmutableValueEqualityList<string?> Colours);

   [JsonSerializable(typeof(Palette))]
   [JsonSerializable(typeof(string))]
   sealed partial class PaletteJson : JsonSerializerContext;

   public class with_reference_preservation
   {
      static readonly JsonSerializerOptions Options = new() { ReferenceHandler = ReferenceHandler.Preserve };
      readonly ImmutableValueEqualityList<List<string>> _readBack;

      public with_reference_preservation()
      {
         var shared = new List<string> { "red" };
         ImmutableValueEqualityList<List<string>> lists = [shared, shared];
         _readBack = JsonSerializer.Deserialize<ImmutableValueEqualityList<List<string>>>(JsonSerializer.Serialize(lists, Options), Options)!;
      }

      [XF] public void two_references_to_one_item_still_refer_to_one_item() =>
         _readBack[0].Must().ReferenceEqual(_readBack[1]);
   }

   public class with_the_callers_options
   {
      static readonly JsonSerializerOptions Options = new()
                                                      {
                                                         PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                                                         NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString,
                                                         Converters = { new JsonStringEnumConverter<DayOfWeek>() }
                                                      };

      readonly ImmutableValueEqualityList<Palette> _palettes = [new(["red"])];
      readonly ImmutableValueEqualityList<DayOfWeek> _days = [DayOfWeek.Monday];
      const string PalettesJson = """[{"colours":["red"]}]""";

      [XF] public void writes_item_properties_with_the_naming_policy() =>
         JsonSerializer.Serialize(_palettes, Options).Must().Be(PalettesJson);

      [XF] public void reads_item_properties_with_the_naming_policy() =>
         JsonSerializer.Deserialize<ImmutableValueEqualityList<Palette>>(PalettesJson, Options).Must().Be(_palettes);

      [XF] public void writes_items_with_the_registered_converter() =>
         JsonSerializer.Serialize(_days, Options).Must().Be("""["Monday"]""");

      [XF] public void reads_items_with_the_registered_converter() =>
         JsonSerializer.Deserialize<ImmutableValueEqualityList<DayOfWeek>>("""["Monday"]""", Options).Must().Be(_days);

      [XF] public void writes_numbers_as_strings_when_requested() =>
         JsonSerializer.Serialize<ImmutableValueEqualityList<int>>([42], Options).Must().Be("""["42"]""");

      [XF] public void reads_numbers_from_strings_when_requested() =>
         JsonSerializer.Deserialize<ImmutableValueEqualityList<int>>("""["42"]""", Options).Must().SequenceEqual([42]);
   }
}
