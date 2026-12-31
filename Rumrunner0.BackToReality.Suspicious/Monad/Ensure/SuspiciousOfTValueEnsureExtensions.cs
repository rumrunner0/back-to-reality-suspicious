using System;
using Rumrunner0.BackToReality.SharedExtensions.Exceptions;

namespace Rumrunner0.BackToReality.Suspicious.Monad;

/// <summary>Ensure extensions for <see cref="Suspicious{TValue}" />. They check a rule about the value and turn a broken rule into a failure.</summary>
/// <remarks><c>Ensure</c> is for a plain condition over the value. A check that produces a result of its own, such as a lookup, is a step of the main flow and belongs in <c>ThenTap</c>.</remarks>
public static class SuspiciousOfTValueEnsureExtensions
{
	/// <summary>Ensures a <paramref name="rule" /> about the value; a broken rule becomes a failure with the <paramref name="error" />.</summary>
	/// <param name="source">The source.</param>
	/// <param name="rule">The rule; it holds when it returns <c>true</c>.</param>
	/// <param name="error">The error of the failure.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A failed <see cref="Suspicious{TValue}" /> carrying the <paramref name="error" />, or this <see cref="Suspicious{TValue}" /> unchanged.</returns>
	/// <remarks>The <paramref name="rule" /> runs ONLY when a value is present; a valueless success and a failure skip it. When the rule holds this instance flows through, so the success kind is PRESERVED.</remarks>
	public static Suspicious<TValue> Ensure<TValue>
	(
		this Suspicious<TValue> source,
		Func<TValue, bool> rule,
		Error error
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(rule);
		ArgumentExceptionExtensions.ThrowIfNull(error);
		if (!source.HasValue) return source;

		return rule(source.Value) ? source : Suspicious<TValue>.CreateFailure(error);
	}
}