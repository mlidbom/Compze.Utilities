using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Compze.Internals.Contracts;

/// <summary>Boolean assertion extensions for <see cref="ContractAsserter"/>.</summary>
public static partial class ConditionAssertions
{
   extension(ContractAsserter @this)
   {
      ///<summary>Throws if <paramref name="value"/> is false, with <paramref name="message"/> as the exception's whole message, written as an<br/>
      /// interpolated string: <c>Assert(found, $"No user {userId}")</c>. The message is formatted only when the assertion fails, so a<br/>
      /// passing assertion allocates nothing, whatever values the message holds.</summary>
      ///<remarks>An interpolated string with no values, or only constant ones, is a constant string, which the compiler passes to<br/>
      /// <see cref="extension(ContractAsserter).Assert(bool, string)"/> as the asserted expression instead. Write such a message as a lambda, which costs nothing<br/>
      /// when it captures nothing: <c>Assert(found, () => "No such user")</c>.</remarks>
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      public ContractAsserter Assert([DoesNotReturnIf(false)] bool value,
                                     [InterpolatedStringHandlerArgument(nameof(value))] ref AssertInterpolatedStringHandler message)
      {
         //todo: with the next change to Compze.Contracts, name in the remarks above, and in README.md, the other messages that
         //   Assert(bool, string) takes as the asserted expression: a string variable, and parts joined with + of which one is
         //   not interpolated, as in $"…{x}" + "plain". Such a message is also formatted on every call. The cure is one
         //   interpolated string, a raw $""" one if it is long, or a lambda. Once ConditionOnly, in the todo on
         //   Assert(bool, string) below, is in, such messages don't compile, and the remarks above no longer apply.
         if(!value) @this.ThrowFailedWithMessage(message.FormattedMessage());
         return @this;
      }

      ///<summary>Throws if <paramref name="value"/> is false, with the message <paramref name="createMessage"/> produces as the exception's whole message.</summary>
      ///<remarks>A lambda that captures a value, such as <c>() => $"No user {userId}"</c>, costs a closure and a delegate on every call, also when<br/>
      /// the assertion holds: write a message that is no more than an interpolated string as one, which<br/>
      /// <see cref="extension(ContractAsserter).Assert(bool, ref AssertInterpolatedStringHandler)"/> formats only when the assertion fails.</remarks>
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      public ContractAsserter Assert([DoesNotReturnIf(false)] bool value,
                                     Func<string> createMessage)
      {
         if(!value) @this.ThrowFailedWithMessage(createMessage.Invoke());
         return @this;
      }

      ///<summary>Throws if the condition is false.</summary>
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      public ContractAsserter Assert([DoesNotReturnIf(false)] bool assert1,
                                     [CallerArgumentExpression(nameof(assert1))] string expression1 = "")
      {
         //todo: at the next breaking Contracts release, add `ConditionOnly _ = default` before expression1 here, and after the
         //   last condition of the overloads below: a public [EditorBrowsable(Never)] readonly struct ConditionOnly. A message
         //   that is a plain string, a variable or joined with + binds here today, as the condition's text; it then fails to
         //   compile, and a $"…" without values binds to the formatting overload. Magnus's go, 2026-12-20, on the topic
         //   "Compze.Contracts: a message built with + can bind to the wrong Assert" (cloyt:topic?id=6be8e2cb072f4b5fa1cb7d497a613ff7).
         if(!assert1) @this.ThrowFailed(expression1);
         return @this;
      }

      ///<summary>Throws if either condition is false.</summary>
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      public ContractAsserter Assert([DoesNotReturnIf(false)] bool assert1,
                                     [DoesNotReturnIf(false)] bool assert2,
                                     [CallerArgumentExpression(nameof(assert1))] string expression1 = "",
                                     [CallerArgumentExpression(nameof(assert2))] string expression2 = "")
      {
         if(!assert1) @this.ThrowFailed(expression1);
         if(!assert2) @this.ThrowFailed(expression2);
         return @this;
      }

      ///<summary>Throws if any condition is false.</summary>
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      public ContractAsserter Assert([DoesNotReturnIf(false)] bool assert1,
                                     [DoesNotReturnIf(false)] bool assert2,
                                     [DoesNotReturnIf(false)] bool assert3,
                                     [CallerArgumentExpression(nameof(assert1))] string expression1 = "",
                                     [CallerArgumentExpression(nameof(assert2))] string expression2 = "",
                                     [CallerArgumentExpression(nameof(assert3))] string expression3 = "")
      {
         if(!assert1) @this.ThrowFailed(expression1);
         if(!assert2) @this.ThrowFailed(expression2);
         if(!assert3) @this.ThrowFailed(expression3);
         return @this;
      }

      ///<summary>Throws if any condition is false.</summary>
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      public ContractAsserter Assert([DoesNotReturnIf(false)] bool assert1,
                                     [DoesNotReturnIf(false)] bool assert2,
                                     [DoesNotReturnIf(false)] bool assert3,
                                     [DoesNotReturnIf(false)] bool assert4,
                                     [CallerArgumentExpression(nameof(assert1))] string expression1 = "",
                                     [CallerArgumentExpression(nameof(assert2))] string expression2 = "",
                                     [CallerArgumentExpression(nameof(assert3))] string expression3 = "",
                                     [CallerArgumentExpression(nameof(assert4))] string expression4 = "")
      {
         if(!assert1) @this.ThrowFailed(expression1);
         if(!assert2) @this.ThrowFailed(expression2);
         if(!assert3) @this.ThrowFailed(expression3);
         if(!assert4) @this.ThrowFailed(expression4);
         return @this;
      }

      ///<summary>Throws if any condition is false.</summary>
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      public ContractAsserter Assert([DoesNotReturnIf(false)] bool assert1,
                                     [DoesNotReturnIf(false)] bool assert2,
                                     [DoesNotReturnIf(false)] bool assert3,
                                     [DoesNotReturnIf(false)] bool assert4,
                                     [DoesNotReturnIf(false)] bool assert5,
                                     [CallerArgumentExpression(nameof(assert1))] string expression1 = "",
                                     [CallerArgumentExpression(nameof(assert2))] string expression2 = "",
                                     [CallerArgumentExpression(nameof(assert3))] string expression3 = "",
                                     [CallerArgumentExpression(nameof(assert4))] string expression4 = "",
                                     [CallerArgumentExpression(nameof(assert5))] string expression5 = "")
      {
         if(!assert1) @this.ThrowFailed(expression1);
         if(!assert2) @this.ThrowFailed(expression2);
         if(!assert3) @this.ThrowFailed(expression3);
         if(!assert4) @this.ThrowFailed(expression4);
         if(!assert5) @this.ThrowFailed(expression5);
         return @this;
      }

      ///<summary>Throws if any condition is false.</summary>
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      public ContractAsserter Assert([DoesNotReturnIf(false)] bool assert1,
                                     [DoesNotReturnIf(false)] bool assert2,
                                     [DoesNotReturnIf(false)] bool assert3,
                                     [DoesNotReturnIf(false)] bool assert4,
                                     [DoesNotReturnIf(false)] bool assert5,
                                     [DoesNotReturnIf(false)] bool assert6,
                                     [CallerArgumentExpression(nameof(assert1))] string expression1 = "",
                                     [CallerArgumentExpression(nameof(assert2))] string expression2 = "",
                                     [CallerArgumentExpression(nameof(assert3))] string expression3 = "",
                                     [CallerArgumentExpression(nameof(assert4))] string expression4 = "",
                                     [CallerArgumentExpression(nameof(assert5))] string expression5 = "",
                                     [CallerArgumentExpression(nameof(assert6))] string expression6 = "")
      {
         if(!assert1) @this.ThrowFailed(expression1);
         if(!assert2) @this.ThrowFailed(expression2);
         if(!assert3) @this.ThrowFailed(expression3);
         if(!assert4) @this.ThrowFailed(expression4);
         if(!assert5) @this.ThrowFailed(expression5);
         if(!assert6) @this.ThrowFailed(expression6);
         return @this;
      }

      ///<summary>Throws if any condition is false.</summary>
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      public ContractAsserter Assert([DoesNotReturnIf(false)] bool assert1,
                                     [DoesNotReturnIf(false)] bool assert2,
                                     [DoesNotReturnIf(false)] bool assert3,
                                     [DoesNotReturnIf(false)] bool assert4,
                                     [DoesNotReturnIf(false)] bool assert5,
                                     [DoesNotReturnIf(false)] bool assert6,
                                     [DoesNotReturnIf(false)] bool assert7,
                                     [CallerArgumentExpression(nameof(assert1))] string expression1 = "",
                                     [CallerArgumentExpression(nameof(assert2))] string expression2 = "",
                                     [CallerArgumentExpression(nameof(assert3))] string expression3 = "",
                                     [CallerArgumentExpression(nameof(assert4))] string expression4 = "",
                                     [CallerArgumentExpression(nameof(assert5))] string expression5 = "",
                                     [CallerArgumentExpression(nameof(assert6))] string expression6 = "",
                                     [CallerArgumentExpression(nameof(assert7))] string expression7 = "")
      {
         if(!assert1) @this.ThrowFailed(expression1);
         if(!assert2) @this.ThrowFailed(expression2);
         if(!assert3) @this.ThrowFailed(expression3);
         if(!assert4) @this.ThrowFailed(expression4);
         if(!assert5) @this.ThrowFailed(expression5);
         if(!assert6) @this.ThrowFailed(expression6);
         if(!assert7) @this.ThrowFailed(expression7);
         return @this;
      }

      ///<summary>Throws if any condition is false.</summary>
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      public ContractAsserter Assert([DoesNotReturnIf(false)] bool assert1,
                                     [DoesNotReturnIf(false)] bool assert2,
                                     [DoesNotReturnIf(false)] bool assert3,
                                     [DoesNotReturnIf(false)] bool assert4,
                                     [DoesNotReturnIf(false)] bool assert5,
                                     [DoesNotReturnIf(false)] bool assert6,
                                     [DoesNotReturnIf(false)] bool assert7,
                                     [DoesNotReturnIf(false)] bool assert8,
                                     [CallerArgumentExpression(nameof(assert1))] string expression1 = "",
                                     [CallerArgumentExpression(nameof(assert2))] string expression2 = "",
                                     [CallerArgumentExpression(nameof(assert3))] string expression3 = "",
                                     [CallerArgumentExpression(nameof(assert4))] string expression4 = "",
                                     [CallerArgumentExpression(nameof(assert5))] string expression5 = "",
                                     [CallerArgumentExpression(nameof(assert6))] string expression6 = "",
                                     [CallerArgumentExpression(nameof(assert7))] string expression7 = "",
                                     [CallerArgumentExpression(nameof(assert8))] string expression8 = "")
      {
         if(!assert1) @this.ThrowFailed(expression1);
         if(!assert2) @this.ThrowFailed(expression2);
         if(!assert3) @this.ThrowFailed(expression3);
         if(!assert4) @this.ThrowFailed(expression4);
         if(!assert5) @this.ThrowFailed(expression5);
         if(!assert6) @this.ThrowFailed(expression6);
         if(!assert7) @this.ThrowFailed(expression7);
         if(!assert8) @this.ThrowFailed(expression8);
         return @this;
      }

      ///<summary>Throws if any condition is false.</summary>
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      public ContractAsserter Assert([DoesNotReturnIf(false)] bool assert1,
                                     [DoesNotReturnIf(false)] bool assert2,
                                     [DoesNotReturnIf(false)] bool assert3,
                                     [DoesNotReturnIf(false)] bool assert4,
                                     [DoesNotReturnIf(false)] bool assert5,
                                     [DoesNotReturnIf(false)] bool assert6,
                                     [DoesNotReturnIf(false)] bool assert7,
                                     [DoesNotReturnIf(false)] bool assert8,
                                     [DoesNotReturnIf(false)] bool assert9,
                                     [CallerArgumentExpression(nameof(assert1))] string expression1 = "",
                                     [CallerArgumentExpression(nameof(assert2))] string expression2 = "",
                                     [CallerArgumentExpression(nameof(assert3))] string expression3 = "",
                                     [CallerArgumentExpression(nameof(assert4))] string expression4 = "",
                                     [CallerArgumentExpression(nameof(assert5))] string expression5 = "",
                                     [CallerArgumentExpression(nameof(assert6))] string expression6 = "",
                                     [CallerArgumentExpression(nameof(assert7))] string expression7 = "",
                                     [CallerArgumentExpression(nameof(assert8))] string expression8 = "",
                                     [CallerArgumentExpression(nameof(assert9))] string expression9 = "")
      {
         if(!assert1) @this.ThrowFailed(expression1);
         if(!assert2) @this.ThrowFailed(expression2);
         if(!assert3) @this.ThrowFailed(expression3);
         if(!assert4) @this.ThrowFailed(expression4);
         if(!assert5) @this.ThrowFailed(expression5);
         if(!assert6) @this.ThrowFailed(expression6);
         if(!assert7) @this.ThrowFailed(expression7);
         if(!assert8) @this.ThrowFailed(expression8);
         if(!assert9) @this.ThrowFailed(expression9);
         return @this;
      }
   }
}
