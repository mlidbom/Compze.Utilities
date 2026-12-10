using System.Text;
using Compze.SystemCE.TextCE;
using static Compze.SystemCE.Specifications.InvariantCulture.ACultureThatFormatsUnlikeTheInvariantOne;

namespace Compze.SystemCE.Specifications.TextCE;

public class AppendInvariant_
{
   [XF] public void appends_the_interpolated_string_with_each_value_formatted_by_the_invariant_cultures_rules_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => new StringBuilder("Took ").AppendInvariant($"{-1.5:F2} s on {TheTenthOfDecember}").ToString())
        .Must().Be("Took -1.50 s on 12/10/2026 14:30:00");

   [XF] public void returns_the_builder_it_appended_to() =>
      new StringBuilder().Must().Satisfy(builder => ReferenceEquals(builder.AppendInvariant($"{1}"), builder));
}
