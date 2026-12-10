namespace Compze.SystemCE.Specifications.IntSequences;

public class Through_
{
   [XF] public void gives_the_integers_from_the_first_up_to_the_last_both_included() => 1.Through(4).Must().SequenceEqual([1, 2, 3, 4]);

   [XF] public void gives_just_the_first_when_the_last_is_the_first() => 7.Through(7).Must().SequenceEqual([7]);

   [XF] public void gives_nothing_when_the_last_is_less_than_the_first() => 5.Through(4).Must().SequenceEqual([]);

   [XF] public void ends_at_the_largest_int_instead_of_wrapping_around_to_the_smallest() =>
      (int.MaxValue - 2).Through(int.MaxValue).Must().SequenceEqual([int.MaxValue - 2, int.MaxValue - 1, int.MaxValue]);

   public class by_a_step : Through_
   {
      [XF] public void of_two_gives_every_second_integer_up_to_the_last() => 0.By(2).Through(6).Must().SequenceEqual([0, 2, 4, 6]);

      [XF] public void of_two_stops_before_the_last_when_it_steps_past_it() => 0.By(2).Through(5).Must().SequenceEqual([0, 2, 4]);

      [XF] public void that_is_negative_counts_down_to_the_last() => 10.By(-3).Through(4).Must().SequenceEqual([10, 7, 4]);

      [XF] public void that_is_negative_gives_nothing_when_the_last_is_greater_than_the_first() => 3.By(-1).Through(4).Must().SequenceEqual([]);

      [XF] public void ends_at_the_largest_int_instead_of_wrapping_around() =>
         (int.MaxValue - 3).By(2).Through(int.MaxValue).Must().SequenceEqual([int.MaxValue - 3, int.MaxValue - 1]);

      [XF] public void that_is_negative_ends_at_the_smallest_int_instead_of_wrapping_around() =>
         (int.MinValue + 3).By(-2).Through(int.MinValue).Must().SequenceEqual([int.MinValue + 3, int.MinValue + 1]);
   }
}
