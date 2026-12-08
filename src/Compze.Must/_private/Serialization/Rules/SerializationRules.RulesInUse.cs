using System.Collections.Concurrent;

namespace Compze.Must._private.Serialization.Rules;

partial class SerializationRules
{
   /// <summary>
   /// The rules assertion chains with rules of their own use, one instance of each: so that chains with equal rules share the settings
   /// built for them, and the contracts Newtonsoft builds with those settings, once per type.
   /// </summary>
   /// <remarks>
   /// Rules with a <see cref="ISerializationConfig{TValue}.SerializeAs{TReplaced}"/> replacement that captures a value, such as a lambda
   /// over a local variable, equal no rules made by another call, since the replacement equals no other. So that such rules can't pile up,
   /// it starts over once it holds <see cref="MostKept"/> of them: the rules in use then are built again as they are next used.
   /// </remarks>
   static class RulesInUse
   {
      const int MostKept = 1_000;
      static readonly ConcurrentDictionary<SerializationRules, SerializationRules> TheRules = new();

      public static SerializationRules TheOneEqualTo(SerializationRules rules)
      {
         if(TheRules.TryGetValue(rules, out var inUse)) return inUse;
         if(TheRules.Count >= MostKept) TheRules.Clear();
         return TheRules.GetOrAdd(rules, rules);
      }
   }
}
