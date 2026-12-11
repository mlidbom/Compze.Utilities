using Compze.Must._private.Serialization.Rules;

namespace Compze.Must._private.Serialization;

/// <summary>
/// One reading of a value, for an assertion to check and show: the value's <see cref="Serialized"/> JSON and its <see cref="ToStringResult"/>,<br/>
/// each taken once, the first time it is needed. Each part of a failure message that shows the value, and a <see cref="DeepEqualAssertions"/><br/>
/// comparison, then shows the same reading of it.
/// </summary>
/// <remarks>
/// Serializing a value reads each of its members, and enumerates a sequence. A value can read differently each time, as a lazy sequence<br/>
/// whose elements differ from one enumeration to the next does, or a getter that makes a new value each time: serialized again for each<br/>
/// part of a message, it could show other JSON than the comparison compared, and other JSON in its diff than below it.
/// </remarks>
sealed class ValueReading
{
   readonly MemberVisibility _visibility;
   readonly SerializationRules _rules;

   ValueReading(object? value, MemberVisibility visibility, SerializationRules rules)
   {
      Value = value;
      _visibility = visibility;
      _rules = rules;
   }

   /// <summary>A reading of <paramref name="value"/> as failure messages show values: every member, by <paramref name="rules"/>.</summary>
   public static ValueReading ForAFailureMessage(object? value, SerializationRules rules) => new(value, MemberVisibility.AllMembers, rules);

   /// <summary>
   /// A reading of <paramref name="value"/> as <see cref="DeepEqualAssertions"/>' assertions compare values: the members <paramref name="visibility"/><br/>
   /// includes, by <paramref name="rules"/>. Their failure messages show the value by this same reading.
   /// </summary>
   public static ValueReading ForAComparison(object? value, MemberVisibility visibility, SerializationRules rules) => new(value, visibility, rules);

   /// <summary>The value read.</summary>
   public object? Value { get; }

   /// <summary>The value serialized, the first time this is read, within every limit of the <see cref="LimitingJsonWriter"/>.</summary>
   public SerializedValue Serialized => field ??= SerializedValue.Of(Value, _visibility, _rules);

   /// <summary>The value's <c>ToString()</c>, called the first time this is read: empty for a <see langword="null"/> value, and for a <c>ToString()</c> that returns <see langword="null"/>.</summary>
   public string ToStringResult => field ??= Value?.ToString() ?? "";
}
