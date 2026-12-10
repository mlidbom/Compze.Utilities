namespace Compze.SystemCE.Specifications;

public class Join_
{
   static readonly string[] ABC = ["a", "b", "c"];

   [XF] public void with_no_separator_puts_the_strings_one_after_another() => ABC.Join().Must().Be("abc");

   [XF] public void with_a_separator_puts_it_between_each_two_strings() => ABC.Join(", ").Must().Be("a, b, c");

   [XF] public void of_no_strings_is_the_empty_string() => Array.Empty<string>().Join(", ").Must().Be("");
}
