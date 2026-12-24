using System.ComponentModel;

namespace Compze.Internals.Contracts;

///<summary>Never passed: it stands between the conditions of an <c>Assert</c> and the conditions' texts, which the compiler fills in,<br/>
/// so that a message can't take a text's place. A message goes to an overload that takes one, such as<br/>
/// <see cref="ConditionAssertions.extension(ContractAsserter).Assert(bool, ref ConditionAssertions.AssertInterpolatedStringHandler)"/>.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public readonly struct ConditionOnly;
