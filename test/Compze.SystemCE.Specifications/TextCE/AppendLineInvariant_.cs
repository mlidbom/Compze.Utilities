using System.Text;
using Compze.SystemCE.TextCE;
using static Compze.SystemCE.Specifications.InvariantCulture.ACultureThatFormatsUnlikeTheInvariantOne;

namespace Compze.SystemCE.Specifications.TextCE;

public class AppendLineInvariant_
{
   [XF] public void appends_the_interpolated_string_with_each_value_formatted_by_the_invariant_cultures_rules_then_a_line_terminator_whatever_the_current_culture() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => new StringBuilder().AppendLineInvariant($"{-1.5}").AppendLineInvariant($"{TheTenthOfDecember}").ToString())
        .Must().Be($"-1.5{Environment.NewLine}12/10/2026 14:30:00{Environment.NewLine}");

   [XF] public void returns_the_builder_it_appended_to() =>
      new StringBuilder().Must().Satisfy(builder => ReferenceEquals(builder.AppendLineInvariant($"{1}"), builder));
}
