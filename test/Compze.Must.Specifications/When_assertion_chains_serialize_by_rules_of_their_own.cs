using Compze.Utilities.Tests.Infrastructure.Diagnostics;

namespace Compze.Must.Specifications;

///<summary>Each <see cref="MustExtensions.Must{T}(T, Func{ISerializationConfig{T}, ISerializationConfig{T}}, string)"/> call makes its assertion<br/>
/// chain's rules of its own anew.</summary>
public class When_assertion_chains_serialize_by_rules_of_their_own : UniversalTestBase
{
   public class that_are_equal : When_assertion_chains_serialize_by_rules_of_their_own
   {
      readonly long _bytesADeepEqualAllocatesOnAChainThatUsedTheRulesBefore;
      readonly long _bytesADeepEqualAllocatesOnANewChain;

      public that_are_equal()
      {
         var aChain = AChainWithRulesOfItsOwn();
         aChain.DeepEqual(AnOrder());
         _bytesADeepEqualAllocatesOnAChainThatUsedTheRulesBefore = ManagedAllocation.BytesAllocatedByOneCallOf(() => aChain.DeepEqual(AnOrder()));

         var aNewChain = AChainWithRulesOfItsOwn();
         _bytesADeepEqualAllocatesOnANewChain = ManagedAllocation.BytesAllocatedByOneCallOf(() => aNewChain.DeepEqual(AnOrder()));
      }

      ///<summary>The new chain shares what the first built to serialize each type by the rules. Had it built that again, its DeepEqual would<br/>
      /// allocate almost three times as much.</summary>
      [XF] public void a_DeepEqual_on_a_new_chain_allocates_no_more_than_one_on_a_chain_that_used_the_rules_before() =>
         _bytesADeepEqualAllocatesOnANewChain.Must().BeLessThanOrEqualTo(_bytesADeepEqualAllocatesOnAChainThatUsedTheRulesBefore);

      static IAssertionContext<Order> AChainWithRulesOfItsOwn() => AnOrder().Must(serialization: it => it.ExcludeType<Unrelated>());

      abstract class Unrelated;
   }

   public class that_exclude_different_members : When_assertion_chains_serialize_by_rules_of_their_own
   {
      readonly string _messageOfTheChainThatExcludesTheNumber = MessageOf(AnOrder().Must(serialization: it => it.ExcludeMember(order => order.Number)));
      readonly string _messageOfTheChainThatExcludesTheLines = MessageOf(AnOrder().Must(serialization: it => it.ExcludeMember(order => order.Lines)));

      [XF] public void the_chain_that_excludes_the_number_shows_the_lines() =>
         _messageOfTheChainThatExcludesTheNumber.Must().Satisfy(it => it.Contains("\"Lines\":", StringComparison.Ordinal) && !it.Contains("\"Number\":", StringComparison.Ordinal));

      [XF] public void the_chain_that_excludes_the_lines_shows_the_number() =>
         _messageOfTheChainThatExcludesTheLines.Must().Satisfy(it => it.Contains("\"Number\":", StringComparison.Ordinal) && !it.Contains("\"Lines\":", StringComparison.Ordinal));
   }

   public class whose_SerializeAs_replacements_captured_different_values : When_assertion_chains_serialize_by_rules_of_their_own
   {
      readonly string _messageOfTheFirst = MessageOfAChainThatWritesEachLineAfter("the first chain's");
      readonly string _messageOfTheSecond = MessageOfAChainThatWritesEachLineAfter("the second chain's");

      [XF] public void the_first_chain_serializes_by_its_own_replacement() => _messageOfTheFirst.Must().Contain("the first chain's 2 apple");
      [XF] public void the_second_chain_serializes_by_its_own_replacement() => _messageOfTheSecond.Must().Contain("the second chain's 2 apple");

      static string MessageOfAChainThatWritesEachLineAfter(string prefix) =>
         MessageOf(AnOrder().Must(serialization: it => it.SerializeAs<Line>(line => $"{prefix} {line.Quantity} {line.Product}")));
   }

   ///<summary>The message of a failing assertion on <paramref name="chain"/>, which shows its value serialized by the chain's rules.</summary>
   static string MessageOf(IAssertionContext<Order> chain) =>
      Invoking(() => chain.Satisfy(_ => false)).Must().Throw<AssertionFailedException>().Which.Message;

   static Order AnOrder() => new("A-1", [new Line("apple", 2), new Line("pear", 3)]);

   class Order(string number, IReadOnlyList<Line> lines)
   {
      public string Number { get; } = number;
      public IReadOnlyList<Line> Lines { get; } = lines;
   }

   class Line(string product, int quantity)
   {
      public string Product { get; } = product;
      public int Quantity { get; } = quantity;
   }
}
