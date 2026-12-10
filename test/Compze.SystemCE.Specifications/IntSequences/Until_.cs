namespace Compze.SystemCE.Specifications.IntSequences;

public class Until_
{
   [XF] public void gives_the_integers_from_the_first_up_to_the_end_leaving_the_end_out() => 0.Until(3).Must().SequenceEqual([0, 1, 2]);

   [XF] public void gives_nothing_when_the_end_is_the_first() => 4.Until(4).Must().SequenceEqual([]);

   [XF] public void gives_nothing_when_the_end_is_the_smallest_int() => 0.Until(int.MinValue).Must().SequenceEqual([]);

   public class by_a_step : Until_
   {
      [XF] public void of_two_gives_every_second_integer_before_the_end() => 0.By(2).Until(6).Must().SequenceEqual([0, 2, 4]);

      [XF] public void that_is_negative_counts_down_to_the_end_leaving_the_end_out() => 10.By(-3).Until(4).Must().SequenceEqual([10, 7]);

      [XF] public void that_is_negative_gives_nothing_when_the_end_is_the_largest_int() => 0.By(-1).Until(int.MaxValue).Must().SequenceEqual([]);
   }
}
