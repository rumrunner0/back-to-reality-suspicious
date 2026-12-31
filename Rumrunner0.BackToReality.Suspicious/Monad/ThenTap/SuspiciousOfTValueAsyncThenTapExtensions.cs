using System;
using System.Threading;
using System.Threading.Tasks;
using Rumrunner0.BackToReality.SharedExtensions.Exceptions;

namespace Rumrunner0.BackToReality.Suspicious.Monad;

/// <summary>Async ThenTap extensions for <see cref="Suspicious{TValue}" /> and <c>Task</c>-wrapped generic results.</summary>
/// <remarks>The name says both halves. Like <c>Then</c>, the effect is a step of the main flow, so its failure REPLACES the result; like <c>Tap</c>, the result stays, so on the effect's success the source flows through by reference, and whatever the effect produced is discarded. A side branch, whose outcome must not count, is <c>Tap</c>.</remarks>
public static class SuspiciousOfTValueAsyncThenTapExtensions
{
	/// <summary>Runs an async result-returning <paramref name="effect" /> against the value; its failure REPLACES the result, its success is discarded.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect; must not produce <c>null</c>.</param>
	/// <param name="cancellationToken">The cancellation token; checked before the <paramref name="effect" /> runs.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the effect's error, or this <see cref="Suspicious{TValue}" /> unchanged.</returns>
	/// <remarks>The <paramref name="effect" /> runs ONLY when a value is present; on its success this instance flows through, so the success kind is PRESERVED.</remarks>
	/// <exception cref="ArgumentNullException">Thrown if the <paramref name="effect" /> is <c>null</c> (synchronously), or if it produces <c>null</c> (in the returned task).</exception>
	public static Task<Suspicious<TValue>> ThenTap<TValue>
	(
		this Suspicious<TValue> source,
		Func<TValue, Task<Suspicious>> effect,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);

		if (!source.HasValue) return Task.FromResult(source);
		return Core(source, effect, cancellationToken);

		static async Task<Suspicious<TValue>> Core(Suspicious<TValue> source, Func<TValue, Task<Suspicious>> effect, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var task = effect(source.Value);
			if (task is null) throw new ArgumentNullException(nameof(effect), "The effect produced null");

			var result = await task.ConfigureAwait(false);
			if (result is null) throw new ArgumentNullException(nameof(effect), "The effect produced null");

			return result.IsFailure ? result.AsFailure<TValue>() : source;
		}
	}

	/// <summary>Runs an async token-receiving result-returning <paramref name="effect" /> against the value; its failure REPLACES the result, its success is discarded.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect; receives the <paramref name="cancellationToken" />; must not produce <c>null</c>.</param>
	/// <param name="cancellationToken">The cancellation token; checked before the <paramref name="effect" /> runs and passed into it.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the effect's error, or this <see cref="Suspicious{TValue}" /> unchanged.</returns>
	public static Task<Suspicious<TValue>> ThenTap<TValue>
	(
		this Suspicious<TValue> source,
		Func<TValue, CancellationToken, Task<Suspicious>> effect,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(effect);
		return source.ThenTap(value => effect(value, cancellationToken), cancellationToken);
	}

	/// <summary>Runs an async <paramref name="effect" /> that returns a <see cref="Suspicious{TEffectValue}" /> against the value; its failure REPLACES the result, its success is discarded together with its value.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect; must not produce <c>null</c>.</param>
	/// <param name="cancellationToken">The cancellation token; checked before the <paramref name="effect" /> runs.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <typeparam name="TEffectValue">The value type of the effect's result; the value is discarded.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the effect's error, or this <see cref="Suspicious{TValue}" /> unchanged.</returns>
	/// <remarks>The <paramref name="effect" /> runs ONLY when a value is present; on its success this instance flows through, so the success kind is PRESERVED.</remarks>
	/// <exception cref="ArgumentNullException">Thrown if the <paramref name="effect" /> is <c>null</c> (synchronously), or if it produces <c>null</c> (in the returned task).</exception>
	public static Task<Suspicious<TValue>> ThenTap<TValue, TEffectValue>
	(
		this Suspicious<TValue> source,
		Func<TValue, Task<Suspicious<TEffectValue>>> effect,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	where TEffectValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);

		if (!source.HasValue) return Task.FromResult(source);
		return Core(source, effect, cancellationToken);

		static async Task<Suspicious<TValue>> Core(Suspicious<TValue> source, Func<TValue, Task<Suspicious<TEffectValue>>> effect, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var task = effect(source.Value);
			if (task is null) throw new ArgumentNullException(nameof(effect), "The effect produced null");

			var result = await task.ConfigureAwait(false);
			if (result is null) throw new ArgumentNullException(nameof(effect), "The effect produced null");

			return result.IsFailure ? result.AsFailure<TValue>() : source;
		}
	}

	/// <summary>Runs an async token-receiving <paramref name="effect" /> that returns a <see cref="Suspicious{TEffectValue}" /> against the value; its failure REPLACES the result, its success is discarded together with its value.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect; receives the <paramref name="cancellationToken" />; must not produce <c>null</c>.</param>
	/// <param name="cancellationToken">The cancellation token; checked before the <paramref name="effect" /> runs and passed into it.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <typeparam name="TEffectValue">The value type of the effect's result; the value is discarded.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the effect's error, or this <see cref="Suspicious{TValue}" /> unchanged.</returns>
	public static Task<Suspicious<TValue>> ThenTap<TValue, TEffectValue>
	(
		this Suspicious<TValue> source,
		Func<TValue, CancellationToken, Task<Suspicious<TEffectValue>>> effect,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	where TEffectValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(effect);
		return source.ThenTap(value => effect(value, cancellationToken), cancellationToken);
	}

	/// <summary>Awaits the <paramref name="source" /> and runs a sync result-returning <paramref name="effect" /> against the value; its failure REPLACES the result.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="effect">The effect; must not produce <c>null</c>.</param>
	/// <param name="cancellationToken">The cancellation token; checked after the <paramref name="source" /> completes.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the effect's error, or the unchanged result.</returns>
	public static Task<Suspicious<TValue>> ThenTap<TValue>
	(
		this Task<Suspicious<TValue>> source,
		Func<TValue, Suspicious> effect,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);

		return Core(source, effect, cancellationToken);

		static async Task<Suspicious<TValue>> Core(Task<Suspicious<TValue>> source, Func<TValue, Suspicious> effect, CancellationToken cancellationToken)
		{
			var result = await source.ConfigureAwait(false);
			cancellationToken.ThrowIfCancellationRequested();

			return result.ThenTap(effect);
		}
	}

	/// <summary>Awaits the <paramref name="source" /> and runs an async result-returning <paramref name="effect" /> against the value; its failure REPLACES the result.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="effect">The effect; must not produce <c>null</c>.</param>
	/// <param name="cancellationToken">The cancellation token; checked after the <paramref name="source" /> completes and before the <paramref name="effect" /> runs.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the effect's error, or the unchanged result.</returns>
	public static Task<Suspicious<TValue>> ThenTap<TValue>
	(
		this Task<Suspicious<TValue>> source,
		Func<TValue, Task<Suspicious>> effect,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);

		return Core(source, effect, cancellationToken);

		static async Task<Suspicious<TValue>> Core(Task<Suspicious<TValue>> source, Func<TValue, Task<Suspicious>> effect, CancellationToken cancellationToken)
		{
			var result = await source.ConfigureAwait(false);
			return await result.ThenTap(effect, cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>Awaits the <paramref name="source" /> and runs an async token-receiving result-returning <paramref name="effect" /> against the value; its failure REPLACES the result.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="effect">The effect; receives the <paramref name="cancellationToken" />; must not produce <c>null</c>.</param>
	/// <param name="cancellationToken">The cancellation token; checked after the <paramref name="source" /> completes, then before the <paramref name="effect" /> runs and passed into it.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the effect's error, or the unchanged result.</returns>
	public static Task<Suspicious<TValue>> ThenTap<TValue>
	(
		this Task<Suspicious<TValue>> source,
		Func<TValue, CancellationToken, Task<Suspicious>> effect,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(effect);
		return source.ThenTap(value => effect(value, cancellationToken), cancellationToken);
	}

	/// <summary>Awaits the <paramref name="source" /> and runs a sync <paramref name="effect" /> that returns a <see cref="Suspicious{TEffectValue}" /> against the value; its failure REPLACES the result.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="effect">The effect; must not produce <c>null</c>.</param>
	/// <param name="cancellationToken">The cancellation token; checked after the <paramref name="source" /> completes.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <typeparam name="TEffectValue">The value type of the effect's result; the value is discarded.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the effect's error, or the unchanged result.</returns>
	public static Task<Suspicious<TValue>> ThenTap<TValue, TEffectValue>
	(
		this Task<Suspicious<TValue>> source,
		Func<TValue, Suspicious<TEffectValue>> effect,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	where TEffectValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);

		return Core(source, effect, cancellationToken);

		static async Task<Suspicious<TValue>> Core(Task<Suspicious<TValue>> source, Func<TValue, Suspicious<TEffectValue>> effect, CancellationToken cancellationToken)
		{
			var result = await source.ConfigureAwait(false);
			cancellationToken.ThrowIfCancellationRequested();

			return result.ThenTap(effect);
		}
	}

	/// <summary>Awaits the <paramref name="source" /> and runs an async <paramref name="effect" /> that returns a <see cref="Suspicious{TEffectValue}" /> against the value; its failure REPLACES the result.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="effect">The effect; must not produce <c>null</c>.</param>
	/// <param name="cancellationToken">The cancellation token; checked after the <paramref name="source" /> completes and before the <paramref name="effect" /> runs.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <typeparam name="TEffectValue">The value type of the effect's result; the value is discarded.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the effect's error, or the unchanged result.</returns>
	public static Task<Suspicious<TValue>> ThenTap<TValue, TEffectValue>
	(
		this Task<Suspicious<TValue>> source,
		Func<TValue, Task<Suspicious<TEffectValue>>> effect,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	where TEffectValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(effect);

		return Core(source, effect, cancellationToken);

		static async Task<Suspicious<TValue>> Core(Task<Suspicious<TValue>> source, Func<TValue, Task<Suspicious<TEffectValue>>> effect, CancellationToken cancellationToken)
		{
			var result = await source.ConfigureAwait(false);
			return await result.ThenTap(effect, cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>Awaits the <paramref name="source" /> and runs an async token-receiving <paramref name="effect" /> that returns a <see cref="Suspicious{TEffectValue}" /> against the value; its failure REPLACES the result.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="effect">The effect; receives the <paramref name="cancellationToken" />; must not produce <c>null</c>.</param>
	/// <param name="cancellationToken">The cancellation token; checked after the <paramref name="source" /> completes, then before the <paramref name="effect" /> runs and passed into it.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <typeparam name="TEffectValue">The value type of the effect's result; the value is discarded.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the effect's error, or the unchanged result.</returns>
	public static Task<Suspicious<TValue>> ThenTap<TValue, TEffectValue>
	(
		this Task<Suspicious<TValue>> source,
		Func<TValue, CancellationToken, Task<Suspicious<TEffectValue>>> effect,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	where TEffectValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(effect);
		return source.ThenTap(value => effect(value, cancellationToken), cancellationToken);
	}
}