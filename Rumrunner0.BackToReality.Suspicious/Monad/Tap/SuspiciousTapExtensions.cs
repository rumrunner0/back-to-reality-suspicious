using System;
using Rumrunner0.BackToReality.SharedExtensions.Exceptions;

namespace Rumrunner0.BackToReality.Suspicious.Monad;

/// <summary>Tap extensions for the unit <see cref="Suspicious" /> — chain-preserving side effects.</summary>
/// <remarks>An effect here is a side branch. It observes, and nothing it returns can change the result. A result-returning effect is a step of the main flow, and that is <c>ThenTap</c>; for one release, handing one to <c>Tap</c> is a compile-time error (the transitional Tap guards).</remarks>
public static class SuspiciousTapExtensions
{
	/// <summary>Runs an <paramref name="effect" /> against a success; this <see cref="Suspicious" /> flows through unchanged.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect.</param>
	/// <returns>This <see cref="Suspicious" />.</returns>
	/// <remarks>The <paramref name="effect" /> runs on ANY success.</remarks>
	public static Suspicious Tap
	(
		this Suspicious source,
		Action effect
	)
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);
		if (source.IsSuccess) effect();

		return source;
	}

	/// <summary>Runs an <paramref name="effect" /> against the error of a failure; this <see cref="Suspicious" /> flows through unchanged.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect.</param>
	/// <returns>This <see cref="Suspicious" />.</returns>
	public static Suspicious TapError
	(
		this Suspicious source,
		Action<Error> effect
	)
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);
		if (source.Error is { } error) effect(error);

		return source;
	}
}