using System;
using Rumrunner0.BackToReality.SharedExtensions.Exceptions;

namespace Rumrunner0.BackToReality.Suspicious.Monad;

/// <summary>ThenTap extensions for the unit <see cref="Suspicious" />. They run a step of the main flow and keep the result.</summary>
/// <remarks>The name says both halves. Like <c>Then</c>, the effect is a step of the main flow, so its failure REPLACES the result; like <c>Tap</c>, the result stays, so on the effect's success the source flows through by reference, and whatever the effect produced is discarded. A side branch, whose outcome must not count, is <c>Tap</c>.</remarks>
public static class SuspiciousThenTapExtensions
{
	/// <summary>Runs a result-returning <paramref name="effect" /> against a success; its failure REPLACES this result, its success is discarded.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect; must not produce <c>null</c>.</param>
	/// <returns>The failed result of the <paramref name="effect" />, or this <see cref="Suspicious" /> unchanged.</returns>
	/// <remarks>The <paramref name="effect" /> runs on ANY success; only its failure rail matters. The kind of its success is discarded and this instance flows through, so the original success kind is PRESERVED.</remarks>
	/// <exception cref="ArgumentNullException">Thrown if the <paramref name="effect" /> is <c>null</c>, or if it produces <c>null</c>.</exception>
	public static Suspicious ThenTap
	(
		this Suspicious source,
		Func<Suspicious> effect
	)
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);
		if (source.IsFailure) return source;

		var result = effect();
		if (result is null) throw new ArgumentNullException(nameof(effect), "The effect produced null");

		return result.IsFailure ? result : source;
	}

	/// <summary>Runs an <paramref name="effect" /> that returns a <see cref="Suspicious{TEffectValue}" /> against a success; its failure REPLACES this result, its success is discarded together with its value.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect; must not produce <c>null</c>.</param>
	/// <typeparam name="TEffectValue">The value type of the effect's result; the value is discarded.</typeparam>
	/// <returns>A failed <see cref="Suspicious" /> carrying the effect's error, or this <see cref="Suspicious" /> unchanged.</returns>
	/// <remarks>The <paramref name="effect" /> runs on ANY success; only its failure rail matters. Its success, valued or valueless, is discarded and this instance flows through, so the original success kind is PRESERVED.</remarks>
	/// <exception cref="ArgumentNullException">Thrown if the <paramref name="effect" /> is <c>null</c>, or if it produces <c>null</c>.</exception>
	public static Suspicious ThenTap<TEffectValue>
	(
		this Suspicious source,
		Func<Suspicious<TEffectValue>> effect
	)
	where TEffectValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);
		if (source.IsFailure) return source;

		var result = effect();
		if (result is null) throw new ArgumentNullException(nameof(effect), "The effect produced null");

		return result.IsFailure ? result.AsUnit() : source;
	}
}