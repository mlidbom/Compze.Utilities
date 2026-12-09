namespace Compze.Must.Specifications;

public class When_calling_Must_ContainExactlyInAnyOrder : UniversalTestBase
{
   public class it_does_not_throw_when_the_sequence_holds : When_calling_Must_ContainExactlyInAnyOrder
   {
      [XF] public void the_expected_elements_in_the_same_order() => new List<int> { 1, 2, 3 }.Must().ContainExactlyInAnyOrder([1, 2, 3]);
      [XF] public void the_expected_elements_in_another_order() => new List<int> { 3, 1, 2 }.Must().ContainExactlyInAnyOrder([1, 2, 3]);
      [XF] public void each_repeated_element_as_many_times_as_expected_in_another_order() => new List<int> { 1, 2, 1 }.Must().ContainExactlyInAnyOrder([1, 1, 2]);
      [XF] public void no_elements_and_none_are_expected() => Array.Empty<int>().Must().ContainExactlyInAnyOrder([]);
      [XF] public void null_elements_where_they_are_expected_in_another_order() => new List<string?> { null, "a" }.Must().ContainExactlyInAnyOrder(["a", null]);
      [XF] public void the_expected_elements_produced_lazily_in_another_order() => Enumerable.Range(1, 3).Reverse().Must().ContainExactlyInAnyOrder(Enumerable.Range(1, 3));

      [XF] public void elements_that_Equals_finds_equal_to_the_expected_ones_but_that_are_other_instances() =>
         new List<Amount> { new(2), new(1) }.Must().ContainExactlyInAnyOrder([new(1), new(2)]);
   }

   public class it_throws_AssertionFailedException_when_the_sequence : When_calling_Must_ContainExactlyInAnyOrder
   {
      [XF] public void lacks_an_expected_element() => Invoking(() => new List<int> { 2, 1 }.Must().ContainExactlyInAnyOrder([1, 2, 3])).Must().Throw<AssertionFailedException>();
      [XF] public void holds_an_element_that_is_not_expected() => Invoking(() => new List<int> { 3, 2, 1 }.Must().ContainExactlyInAnyOrder([1, 2])).Must().Throw<AssertionFailedException>();
      [XF] public void holds_a_repeated_element_fewer_times_than_expected() => Invoking(() => new List<int> { 2, 1 }.Must().ContainExactlyInAnyOrder([1, 1, 2])).Must().Throw<AssertionFailedException>();
      [XF] public void holds_a_repeated_element_more_times_than_expected() => Invoking(() => new List<int> { 1, 2, 1 }.Must().ContainExactlyInAnyOrder([1, 2])).Must().Throw<AssertionFailedException>();
      [XF] public void holds_a_null_element_where_none_is_expected() => Invoking(() => new List<string?> { "a", null }.Must().ContainExactlyInAnyOrder(["a"])).Must().Throw<AssertionFailedException>();

      [XF] public void is_a_set_whose_comparer_finds_its_elements_equal_to_the_expected_ones_but_their_own_Equals_does_not() =>
         Invoking(() => new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "a" }.Must().ContainExactlyInAnyOrder(["A"])).Must().Throw<AssertionFailedException>();
   }

   public class the_failure_message_when_the_sequence : When_calling_Must_ContainExactlyInAnyOrder
   {
      public class lacks_an_expected_element_and_holds_one_that_is_not_expected : the_failure_message_when_the_sequence
      {
         readonly int[] _actual = [3, 1, 2];
         readonly int[] _expected = [2, 4, 1];

         [XF] public void shows_what_the_expected_elements_hold_that_the_sequence_lacks_then_what_the_sequence_holds_that_they_lack_then_both() =>
            Invoking(() => _actual.Must().ContainExactlyInAnyOrder(_expected)).Must().Throw<AssertionFailedException>().Which.Message.Must().Be(
               """

               --------------------------------------------------
               Failing assertion:
               --------------------------------------------------
               _actual.Must().ContainExactlyInAnyOrder(_expected)
               --------------------------------------------------
               What _expected holds and _actual lacks was a System.Int32[] with:
               --------------------------------------------------
               JSON:
               --------------------------------------------------
               {
                 "$type": "System.Int32[], System.Private.CoreLib",
                 "$values": [
                   4
                 ]
               }
               --------------------------------------------------
               What _actual holds and _expected lacks was a System.Int32[] with:
               --------------------------------------------------
               JSON:
               --------------------------------------------------
               {
                 "$type": "System.Int32[], System.Private.CoreLib",
                 "$values": [
                   3
                 ]
               }
               --------------------------------------------------
               _actual was a System.Int32[] with:
               --------------------------------------------------
               JSON:
               --------------------------------------------------
               {
                 "$type": "System.Int32[], System.Private.CoreLib",
                 "$values": [
                   3,
                   1,
                   2
                 ]
               }
               --------------------------------------------------
               _expected was a System.Int32[] with:
               --------------------------------------------------
               JSON:
               --------------------------------------------------
               {
                 "$type": "System.Int32[], System.Private.CoreLib",
                 "$values": [
                   2,
                   4,
                   1
                 ]
               }
               --------------------------------------------------
               """.ReplaceLineEndings());
      }

      public class lacks_expected_elements_and_holds_nothing_that_is_not_expected : the_failure_message_when_the_sequence
      {
         readonly int[] _actual = [2];
         readonly int[] _expected = [3, 2, 1];

         [XF] public void shows_what_the_expected_elements_hold_that_the_sequence_lacks_in_their_order_then_both() =>
            Invoking(() => _actual.Must().ContainExactlyInAnyOrder(_expected)).Must().Throw<AssertionFailedException>().Which.Message.Must().Be(
               """

               --------------------------------------------------
               Failing assertion:
               --------------------------------------------------
               _actual.Must().ContainExactlyInAnyOrder(_expected)
               --------------------------------------------------
               What _expected holds and _actual lacks was a System.Int32[] with:
               --------------------------------------------------
               JSON:
               --------------------------------------------------
               {
                 "$type": "System.Int32[], System.Private.CoreLib",
                 "$values": [
                   3,
                   1
                 ]
               }
               --------------------------------------------------
               _actual was a System.Int32[] with:
               --------------------------------------------------
               JSON:
               --------------------------------------------------
               {
                 "$type": "System.Int32[], System.Private.CoreLib",
                 "$values": [
                   2
                 ]
               }
               --------------------------------------------------
               _expected was a System.Int32[] with:
               --------------------------------------------------
               JSON:
               --------------------------------------------------
               {
                 "$type": "System.Int32[], System.Private.CoreLib",
                 "$values": [
                   3,
                   2,
                   1
                 ]
               }
               --------------------------------------------------
               """.ReplaceLineEndings());
      }

      public class holds_a_repeated_element_more_times_than_expected_and_lacks_nothing : the_failure_message_when_the_sequence
      {
         readonly int[] _actual = [1, 2, 1, 1];
         readonly int[] _expected = [2, 1];

         [XF] public void shows_the_occurrences_the_sequence_holds_beyond_those_expected_then_both() =>
            Invoking(() => _actual.Must().ContainExactlyInAnyOrder(_expected)).Must().Throw<AssertionFailedException>().Which.Message.Must().Be(
               """

               --------------------------------------------------
               Failing assertion:
               --------------------------------------------------
               _actual.Must().ContainExactlyInAnyOrder(_expected)
               --------------------------------------------------
               What _actual holds and _expected lacks was a System.Int32[] with:
               --------------------------------------------------
               JSON:
               --------------------------------------------------
               {
                 "$type": "System.Int32[], System.Private.CoreLib",
                 "$values": [
                   1,
                   1
                 ]
               }
               --------------------------------------------------
               _actual was a System.Int32[] with:
               --------------------------------------------------
               JSON:
               --------------------------------------------------
               {
                 "$type": "System.Int32[], System.Private.CoreLib",
                 "$values": [
                   1,
                   2,
                   1,
                   1
                 ]
               }
               --------------------------------------------------
               _expected was a System.Int32[] with:
               --------------------------------------------------
               JSON:
               --------------------------------------------------
               {
                 "$type": "System.Int32[], System.Private.CoreLib",
                 "$values": [
                   2,
                   1
                 ]
               }
               --------------------------------------------------
               """.ReplaceLineEndings());
      }
   }

   /// <summary>A value whose <see cref="Equals(object)"/> compares its amount, so that two instances can be equal.</summary>
   sealed class Amount : IEquatable<Amount>
   {
      readonly int _amount;
      public Amount(int amount) => _amount = amount;

      public bool Equals(Amount? other) => other is not null && other._amount == _amount;
      public override bool Equals(object? obj) => Equals(obj as Amount);
      public override int GetHashCode() => _amount;
   }
}
