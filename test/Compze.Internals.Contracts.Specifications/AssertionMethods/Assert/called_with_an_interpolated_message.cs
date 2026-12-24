using System.Globalization;
using Compze.Must;
using Compze.xUnitBDD;

namespace Compze.Internals.Contracts.Specifications.AssertionMethods.Assert;

public class called_with_an_interpolated_message : AssertionMethodsTest
{
   [XF] public void does_not_throw_if_the_condition_is_true()
   {
      var value = 42;
      Asserter.Assert(true, $"should not appear: {value}").Must().Be(Asserter);
   }

   [XF] public void formats_none_of_the_message_s_values_if_the_condition_is_true()
   {
      var value = new CountsItsFormatting();
      Asserter.Assert(true, $"should not appear: {value}");
      value.TimesFormatted.Must().Be(0);
   }

   [XF] public void throws_with_the_formatted_message_as_the_whole_message_if_the_condition_is_false()
   {
      var number = 42;
      var text = "abc";
      string? nothing = null;
      object boxed = 7;
      var found = false;
      MustThrowWithTheMessage(() => Asserter.Assert(false, $"number {number:D5}, [{text,5}] [{text,-5}] [{nothing}] [{nothing,2}] {boxed} {new CountsItsFormatting()} {(found ? number : "none")} [{null}]"),
                              "number 00042, [  abc] [abc  ] [] [  ] 7 formatted none []");
   }

   [XF] public void throws_with_a_message_that_holds_no_values_as_the_whole_message_if_the_condition_is_false() =>
      MustThrowWithTheMessage(() => Asserter.Assert(false, $"No such user"), "No such user");

   [XF] public void throws_with_interpolated_strings_joined_with_plus_as_the_whole_message_if_the_condition_is_false()
   {
      var id = 42;
      MustThrowWithTheMessage(() => Asserter.Assert(false, $"No user {id}. " + $"Create user {id} first."), "No user 42. Create user 42 first.");
   }

   [XF] public void formats_the_message_s_values_by_the_current_culture_s_rules()
   {
      var cultureBefore = CultureInfo.CurrentCulture;
      CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("sv-SE");
      try
      {
         var amount = 1.5;
         MustThrowWithTheMessage(() => Asserter.Assert(false, $"amount {amount}"), "amount 1,5");
      }
      finally
      {
         CultureInfo.CurrentCulture = cultureBefore;
      }
   }

   class CountsItsFormatting
   {
      public int TimesFormatted { get; private set; }

      public override string ToString()
      {
         TimesFormatted++;
         return "formatted";
      }
   }
}
