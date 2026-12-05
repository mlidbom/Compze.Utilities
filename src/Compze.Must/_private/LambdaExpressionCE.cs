using System.Linq.Expressions;
using System.Reflection;

namespace Compze.Must._private;

/// <summary>
/// The member a lambda such as <c>it => it.Address.Street</c> ends by accessing. Taken from Compze.Internals.SystemCE, which
/// stays in Compze.
/// </summary>
static class LambdaExpressionCE
{
   extension(LambdaExpression @this)
   {
      internal MemberInfo ExtractFinalMemberInfo() =>
         (@this.Body is UnaryExpression unary ? unary.Operand : @this.Body) is MemberExpression memberAccess
            ? memberAccess.Member
            : throw new ArgumentException($"The expression must end with accessing a property or field: {@this}", nameof(@this));
   }
}
