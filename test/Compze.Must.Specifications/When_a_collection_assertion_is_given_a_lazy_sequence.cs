#pragma warning disable CA1861

namespace Compze.Must.Specifications;

public class When_a_collection_assertion_is_given_a_lazy_sequence : UniversalTestBase
{
   static string MessageOf(Action failingAssertion) => Invoking(failingAssertion).Must().Throw<AssertionFailedException>().Which.Message;

   static int TimesEnumeratedByFailing(LazySequence sequence, Action assertion)
   {
      MessageOf(assertion);
      return sequence.TimesEnumerated;
   }

   public class as_the_subject : When_a_collection_assertion_is_given_a_lazy_sequence
   {
      public class that_holds_elements : as_the_subject
      {
         readonly LazySequence _subject = new([1, 2, 3]);

         public class it_is_enumerated_once_by_a_failing : that_holds_elements
         {
            [XF] public void HaveCount() => TimesEnumeratedByFailing(_subject, () => _subject.Must().HaveCount(2)).Must().Be(1);
            [XF] public void BeEmpty() => TimesEnumeratedByFailing(_subject, () => _subject.Must().BeEmpty()).Must().Be(1);
            [XF] public void Contain() => TimesEnumeratedByFailing(_subject, () => _subject.Must().Contain(4)).Must().Be(1);
            [XF] public void SequenceEqual() => TimesEnumeratedByFailing(_subject, () => _subject.Must().SequenceEqual([1, 2])).Must().Be(1);
            [XF] public void ContainExactlyInAnyOrder() => TimesEnumeratedByFailing(_subject, () => _subject.Must().ContainExactlyInAnyOrder([1, 2])).Must().Be(1);
         }

         public class and_assertions_chained_on_it_pass : that_holds_elements
         {
            public and_assertions_chained_on_it_pass() =>
               _subject.Must().NotBeEmpty().HaveCount(3).Contain(2).SequenceEqual([1, 2, 3]).ContainExactlyInAnyOrder([3, 2, 1]);

            [XF] public void it_is_enumerated_once_between_them() => _subject.TimesEnumerated.Must().Be(1);
         }
      }

      public class that_is_empty : as_the_subject
      {
         readonly LazySequence _subject = new([]);

         public class it_is_enumerated_once_by_a_failing : that_is_empty
         {
            [XF] public void NotBeEmpty() => TimesEnumeratedByFailing(_subject, () => _subject.Must().NotBeEmpty()).Must().Be(1);
         }
      }
   }

   public class as_the_expected_elements : When_a_collection_assertion_is_given_a_lazy_sequence
   {
      readonly LazySequence _expected = new([1, 2]);

      public class it_is_enumerated_once_by_a_failing : as_the_expected_elements
      {
         [XF] public void SequenceEqual() => TimesEnumeratedByFailing(_expected, () => new[] { 1, 2, 3 }.Must().SequenceEqual(_expected)).Must().Be(1);
         [XF] public void ContainExactlyInAnyOrder() => TimesEnumeratedByFailing(_expected, () => new[] { 1, 2, 3 }.Must().ContainExactlyInAnyOrder(_expected)).Must().Be(1);
      }
   }

   public class whose_elements_differ_at_each_enumeration : When_a_collection_assertion_is_given_a_lazy_sequence
   {
      readonly LazySequence _actual = new([1, 2, 3], [1, 2]);
      readonly LazySequence _expected = new([1, 2], [1, 2, 3]);

      public class the_failure_message_shows_the_elements_of_the_enumeration_that_was_checked_by : whose_elements_differ_at_each_enumeration
      {
         [XF] public void HaveCount() => MessageOf(() => _actual.Must().HaveCount(2)).Must().Be(
            """

            --------------------------------------------------
            Failing assertion:
            --------------------------------------------------
            _actual.Must().HaveCount(2)
            --------------------------------------------------
            Expected count to be 2 but it was 3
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
                3
              ]
            }
            --------------------------------------------------
            2 was a System.Int32
            --------------------------------------------------
            """.ReplaceLineEndings());

         [XF] public void SequenceEqual() => MessageOf(() => _actual.Must().SequenceEqual(_expected)).Must().Be(
            """

            --------------------------------------------------
            Failing assertion:
            --------------------------------------------------
            _actual.Must().SequenceEqual(_expected)
            --------------------------------------------------
            Diff:
            --------------------------------------------------
            --- expected
            +++ actual
            @@ -2,6 +2,7 @@
               "$type": "System.Int32[], System.Private.CoreLib",
               "$values": [
                 1,
            -    2
            +    2,
            +    3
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
                3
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
                1,
                2
              ]
            }
            --------------------------------------------------
            """.ReplaceLineEndings());

         [XF] public void ContainExactlyInAnyOrder() => MessageOf(() => _actual.Must().ContainExactlyInAnyOrder(_expected)).Must().Be(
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
                1,
                2,
                3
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
                1,
                2
              ]
            }
            --------------------------------------------------
            """.ReplaceLineEndings());
      }
   }
}
