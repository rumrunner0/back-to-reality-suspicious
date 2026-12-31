using System;
using Rumrunner0.BackToReality.SharedExtensions.Exceptions;

namespace Rumrunner0.BackToReality.Suspicious.Monad;

/// <summary>Tap extensions for <see cref="Suspicious{TValue}" /> — chain-preserving side effects.</summary>
/// <remarks>An effect here is a side branch. It observes, and nothing it returns can change the result. A result-returning effect is a step of the main flow, and that is <c>ThenTap</c>; for one release, handing one to <c>Tap</c> is a compile-time error (the transitional Tap guards).</remarks>
public static class SuspiciousOfTValueTapExtensions
{
	/// <summary>Runs an <paramref name="effect" /> against the value; this <see cref="Suspicious{TValue}" /> flows through unchanged.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>This <see cref="Suspicious{TValue}" />.</returns>
	/// <remarks>The <paramref name="effect" /> runs ONLY when a value is present; a valueless success and a failure skip it.</remarks>
	public static Suspicious<TValue> Tap<TValue>
	(
		this Suspicious<TValue> source,
		Action<TValue> effect
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);
		if (source.HasValue) effect(source.Value);

		return source;
	}

	/// <summary>Runs an <paramref name="effect" /> against the <see cref="Suspicious{TValue}.Error" /> of a failure; this <see cref="Suspicious{TValue}" /> flows through unchanged.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>This <see cref="Suspicious{TValue}" />.</returns>
	public static Suspicious<TValue> TapError<TValue>
	(
		this Suspicious<TValue> source,
		Action<Error> effect
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);
		if (source.Error is { } error) effect(error);

		return source;
	}
}