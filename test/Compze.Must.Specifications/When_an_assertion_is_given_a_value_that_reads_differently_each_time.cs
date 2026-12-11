#pragma warning disable CA1861

namespace Compze.Must.Specifications;

public class When_an_assertion_is_given_a_value_that_reads_differently_each_time : UniversalTestBase
{
   static string MessageOf(Action failingAssertion) => Invoking(failingAssertion).Must().Throw<AssertionFailedException>().Which.Message;

   static int TimesEnumeratedByFailing(LazySequence sequence, Action assertion)
   {
      MessageOf(assertion);
      return sequence.TimesEnumerated;
   }

   static int TimesReadByFailing(ValueThatReadsDifferentlyEachTime value, Action assertion)
   {
      MessageOf(assertion);
      return value.TimesRead;
   }

   public class as_a_lazy_sequence_subject : When_an_assertion_is_given_a_value_that_reads_differently_each_time
   {
      readonly LazySequence _sequence = new([1, 2, 3]);
      IEnumerable<int> Subject => _sequence;

      public class it_is_enumerated_once_by_a_failing : as_a_lazy_sequence_subject
      {
         [XF] public void DeepEqual() => TimesEnumeratedByFailing(_sequence, () => Subject.Must().DeepEqual([1, 2])).Must().Be(1);
         [XF] public void DeepEqualPublic() => TimesEnumeratedByFailing(_sequence, () => Subject.Must().DeepEqualPublic([1, 2])).Must().Be(1);
         [XF] public void Be() => TimesEnumeratedByFailing(_sequence, () => Subject.Must().Be(new[] { 1, 2, 3 })).Must().Be(1);
         [XF] public void Satisfy() => TimesEnumeratedByFailing(_sequence, () => Subject.Must().Satisfy(it => it.Count() == 2)).Must().Be(1);

         [XF] public void Satisfy_with_a_failure_message() =>
            TimesEnumeratedByFailing(_sequence, () => Subject.Must().Satisfy(it => it.Count() == 2, failureMessage: it => $"It held {it.Count()} elements")).Must().Be(1);

         [XF] public void Must_with_a_predicate() => TimesEnumeratedByFailing(_sequence, () => Subject.Must(it => it.Count() == 2)).Must().Be(1);

         [XF] public void Must_with_a_predicate_and_a_failure_message() =>
            TimesEnumeratedByFailing(_sequence, () => Subject.Must(it => it.Count() == 2, failureMessage: it => $"It held {it.Count()} elements")).Must().Be(1);
      }

      public class and_Satisfy_assertions_chained_on_it_pass : as_a_lazy_sequence_subject
      {
         public and_Satisfy_assertions_chained_on_it_pass() =>
            Subject.Must().Satisfy(it => it.Count() == 3).Satisfy(it => it.Contains(2)).HaveCount(3);

         [XF] public void it_is_enumerated_once_between_them() => _sequence.TimesEnumerated.Must().Be(1);
      }

      public class and_Must_with_a_predicate_and_the_assertions_chained_on_it_pass : as_a_lazy_sequence_subject
      {
         public and_Must_with_a_predicate_and_the_assertions_chained_on_it_pass() =>
            Subject.Must(it => it.Count() == 3).Satisfy(it => it.Contains(2)).HaveCount(3);

         [XF] public void it_is_enumerated_once_between_them() => _sequence.TimesEnumerated.Must().Be(1);
      }
   }

   public class as_a_lazy_sequence_expected_value : When_an_assertion_is_given_a_value_that_reads_differently_each_time
   {
      readonly LazySequence _sequence = new([1, 2]);
      IEnumerable<int> Expected => _sequence;

      public class it_is_enumerated_once_by_a_failing : as_a_lazy_sequence_expected_value
      {
         [XF] public void DeepEqual() => TimesEnumeratedByFailing(_sequence, () => new[] { 1, 2, 3 }.AsEnumerable().Must().DeepEqual(Expected)).Must().Be(1);
         [XF] public void Be() => TimesEnumeratedByFailing(_sequence, () => new[] { 1, 2, 3 }.Must().Be(Expected)).Must().Be(1);
      }
   }

   public class as_a_lazy_sequence_whose_elements_differ_at_each_enumeration : When_an_assertion_is_given_a_value_that_reads_differently_each_time
   {
      readonly IEnumerable<int> _actual = new LazySequence([1, 2, 3], [1, 2]);
      readonly IEnumerable<int> _expected = new LazySequence([1, 2], [1, 2, 3]);

      public class the_failure_message_shows_the_elements_of_the_enumeration_that_was_checked_by : as_a_lazy_sequence_whose_elements_differ_at_each_enumeration
      {
         [XF] public void DeepEqual() => MessageOf(() => _actual.Must().DeepEqual(_expected)).Must().Be(
            """

            --------------------------------------------------
            Failing assertion:
            --------------------------------------------------
            _actual.Must().DeepEqual(_expected)
            --------------------------------------------------
            Diff:
            --------------------------------------------------
            --- expected
            +++ actual
            @@ -2,6 +2,7 @@
               "$type": "Compze.Must.Specifications.LazySequence, Compze.Must.Specifications",
               "$values": [
                 1,
            -    2
            +    2,
            +    3
               ]
             }

            --------------------------------------------------
            _actual was a Compze.Must.Specifications.LazySequence with:
            --------------------------------------------------
            JSON:
            --------------------------------------------------
            {
              "$type": "Compze.Must.Specifications.LazySequence, Compze.Must.Specifications",
              "$values": [
                1,
                2,
                3
              ]
            }
            --------------------------------------------------
            _expected was a Compze.Must.Specifications.LazySequence with:
            --------------------------------------------------
            JSON:
            --------------------------------------------------
            {
              "$type": "Compze.Must.Specifications.LazySequence, Compze.Must.Specifications",
              "$values": [
                1,
                2
              ]
            }
            --------------------------------------------------
            """.ReplaceLineEndings());

         [XF] public void Must_with_a_predicate() => MessageOf(() => _actual.Must(it => it.Count() == 2, failureMessage: it => $"It held {it.Count()} elements")).Must().Be(
            """

            --------------------------------------------------
            Failing assertion:
            --------------------------------------------------
            _actual.Must(it => it.Count() == 2)
            --------------------------------------------------
            It held 3 elements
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
            """.ReplaceLineEndings());

         [XF] public void Satisfy() => MessageOf(() => _actual.Must().Satisfy(it => it.Count() == 2, failureMessage: it => $"It held {it.Count()} elements")).Must().Be(
            """

            --------------------------------------------------
            Failing assertion:
            --------------------------------------------------
            _actual.Must().Satisfy(it => it.Count() == 2)
            --------------------------------------------------
            It held 3 elements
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
            """.ReplaceLineEndings());
      }
   }

   public class as_a_value_whose_members_read_differently_each_time : When_an_assertion_is_given_a_value_that_reads_differently_each_time
   {
      readonly ValueThatReadsDifferentlyEachTime _value = new(firstReading: 1);
      readonly ValueThatReadsDifferentlyEachTime _anotherValue = new(firstReading: 10);

      public class it_is_read_once_by_a_failing : as_a_value_whose_members_read_differently_each_time
      {
         [XF] public void DeepEqual() => TimesReadByFailing(_value, () => _value.Must().DeepEqual(_anotherValue)).Must().Be(1);
         [XF] public void DeepEqualPublic() => TimesReadByFailing(_value, () => _value.Must().DeepEqualPublic(_anotherValue)).Must().Be(1);
         [XF] public void Be() => TimesReadByFailing(_value, () => _value.Must().Be(_anotherValue)).Must().Be(1);
         [XF] public void SequenceEqual_of_a_collection_that_holds_it() => TimesReadByFailing(_value, () => new[] { _value }.Must().SequenceEqual([_anotherValue])).Must().Be(1);
      }

      public class as_both_the_subject_and_the_unexpected_value : as_a_value_whose_members_read_differently_each_time
      {
         [XF] public void a_failing_NotBe_reads_it_once_as_each() => TimesReadByFailing(_value, () => _value.Must().NotBe(_value)).Must().Be(2);
      }
   }
}
