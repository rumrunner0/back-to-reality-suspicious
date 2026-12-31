using System;
using Rumrunner0.BackToReality.SharedExtensions.Exceptions;

namespace Rumrunner0.BackToReality.Suspicious.Monad;

/// <summary>ThenTap extensions for <see cref="Suspicious{TValue}" />. They run a step of the main flow and keep the value.</summary>
/// <remarks>The name says both halves. Like <c>Then</c>, the effect is a step of the main flow, so its failure REPLACES the result; like <c>Tap</c>, the result stays, so on the effect's success the source flows through by reference, and whatever the effect produced is discarded. A side branch, whose outcome must not count, is <c>Tap</c>.</remarks>
public static class SuspiciousOfTValueThenTapExtensions
{
	/// <summary>Runs a result-returning <paramref name="effect" /> against the value; its failure REPLACES this result, its success is discarded.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect; must not produce <c>null</c>.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A failed <see cref="Suspicious{TValue}" /> carrying the effect's error, or this <see cref="Suspicious{TValue}" /> unchanged.</returns>
	/// <remarks>The <paramref name="effect" /> runs ONLY when a value is present; only its failure rail matters. On its success this instance flows through, so the success kind is PRESERVED (unlike <c>Then</c>, which normalizes it).</remarks>
	/// <exception cref="ArgumentNullException">Thrown if the <paramref name="effect" /> is <c>null</c>, or if it produces <c>null</c>.</exception>
	public static Suspicious<TValue> ThenTap<TValue>
	(
		this Suspicious<TValue> source,
		Func<TValue, Suspicious> effect
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);
		if (!source.HasValue) return source;

		var result = effect(source.Value);
		if (result is null) throw new ArgumentNullException(nameof(effect), "The effect produced null");

		return result.IsFailure ? result.AsFailure<TValue>() : source;
	}

	/// <summary>Runs an <paramref name="effect" /> that returns a <see cref="Suspicious{TEffectValue}" /> against the value; its failure REPLACES this result, its success is discarded together with its value.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect; must not produce <c>null</c>.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <typeparam name="TEffectValue">The value type of the effect's result; the value is discarded.</typeparam>
	/// <returns>A failed <see cref="Suspicious{TValue}" /> carrying the effect's error, or this <see cref="Suspicious{TValue}" /> unchanged.</returns>
	/// <remarks>The <paramref name="effect" /> runs ONLY when a value is present; only its failure rail matters. On its success this instance flows through, so the success kind is PRESERVED (unlike <c>Then</c>, which normalizes it).</remarks>
	/// <exception cref="ArgumentNullException">Thrown if the <paramref name="effect" /> is <c>null</c>, or if it produces <c>null</c>.</exception>
	public static Suspicious<TValue> ThenTap<TValue, TEffectValue>
	(
		this Suspicious<TValue> source,
		Func<TValue, Suspicious<TEffectValue>> effect
	)
	where TValue : notnull
	where TEffectValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);
		if (!source.HasValue) return source;

		var result = effect(source.Value);
		if (result is null) throw new ArgumentNullException(nameof(effect), "The effect produced null");

		return result.IsFailure ? result.AsFailure<TValue>() : source;
	}
}