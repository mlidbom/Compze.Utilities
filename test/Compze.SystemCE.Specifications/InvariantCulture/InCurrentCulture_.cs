using static Compze.SystemCE.StringCE;
using static Compze.SystemCE.Specifications.InvariantCulture.ACultureThatFormatsUnlikeTheInvariantOne;

namespace Compze.SystemCE.Specifications.InvariantCulture;

public class InCurrentCulture_
{
   [XF] public void formats_each_value_in_the_interpolated_string_by_the_current_cultures_rules() =>
      InACultureThatFormatsUnlikeTheInvariantOne(() => InCurrentCulture($"{-1234.5:N1} at {TheTenthOfDecember}"))
        .Must().Be($"{MinusSign}1 234,5 at 10/12/2026 14:30:00");
}
