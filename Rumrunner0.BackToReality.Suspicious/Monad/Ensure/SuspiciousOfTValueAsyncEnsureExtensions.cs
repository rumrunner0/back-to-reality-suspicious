using System;
using System.Threading;
using System.Threading.Tasks;
using Rumrunner0.BackToReality.SharedExtensions.Exceptions;

namespace Rumrunner0.BackToReality.Suspicious.Monad;

/// <summary>Async Ensure extensions for <see cref="Suspicious{TValue}" /> and <c>Task</c>-wrapped generic results.</summary>
public static class SuspiciousOfTValueAsyncEnsureExtensions
{
	/// <summary>Ensures an async <paramref name="rule" /> about the value; a broken rule becomes a failure with the <paramref name="error" />.</summary>
	/// <param name="source">The source.</param>
	/// <param name="rule">The rule; it holds when it produces <c>true</c>; must not produce <c>null</c>.</param>
	/// <param name="error">The error of the failure.</param>
	/// <param name="cancellationToken">The cancellation token; checked before the <paramref name="rule" /> runs.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the <paramref name="error" />, or this <see cref="Suspicious{TValue}" /> unchanged.</returns>
	/// <remarks>The <paramref name="rule" /> runs ONLY when a value is present; a valueless success and a failure skip it. When the rule holds this instance flows through, so the success kind is PRESERVED.</remarks>
	/// <exception cref="ArgumentNullException">Thrown if the <paramref name="rule" /> is <c>null</c> (synchronously), or if it produces <c>null</c> (in the returned task).</exception>
	public static Task<Suspicious<TValue>> Ensure<TValue>
	(
		this Suspicious<TValue> source,
		Func<TValue, Task<bool>> rule,
		Error error,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(rule);
		ArgumentExceptionExtensions.ThrowIfNull(error);

		if (!source.HasValue) return Task.FromResult(source);
		return Core(source, rule, error, cancellationToken);

		static async Task<Suspicious<TValue>> Core(Suspicious<TValue> source, Func<TValue, Task<bool>> rule, Error error, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var task = rule(source.Value);
			if (task is null) throw new ArgumentNullException(nameof(rule), "The rule produced null");

			return await task.ConfigureAwait(false) ? source : Suspicious<TValue>.CreateFailure(error);
		}
	}

	/// <summary>Ensures an async token-receiving <paramref name="rule" /> about the value; a broken rule becomes a failure with the <paramref name="error" />.</summary>
	/// <param name="source">The source.</param>
	/// <param name="rule">The rule; receives the <paramref name="cancellationToken" />; it holds when it produces <c>true</c>; must not produce <c>null</c>.</param>
	/// <param name="error">The error of the failure.</param>
	/// <param name="cancellationToken">The cancellation token; checked before the <paramref name="rule" /> runs and passed into it.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the <paramref name="error" />, or this <see cref="Suspicious{TValue}" /> unchanged.</returns>
	public static Task<Suspicious<TValue>> Ensure<TValue>
	(
		this Suspicious<TValue> source,
		Func<TValue, CancellationToken, Task<bool>> rule,
		Error error,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(rule);
		return source.Ensure(value => rule(value, cancellationToken), error, cancellationToken);
	}

	/// <summary>Awaits the <paramref name="source" /> and ensures a sync <paramref name="rule" /> about the value; a broken rule becomes a failure with the <paramref name="error" />.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="rule">The rule; it holds when it returns <c>true</c>.</param>
	/// <param name="error">The error of the failure.</param>
	/// <param name="cancellationToken">The cancellation token; checked after the <paramref name="source" /> completes.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the <paramref name="error" />, or the unchanged result.</returns>
	public static Task<Suspicious<TValue>> Ensure<TValue>
	(
		this Task<Suspicious<TValue>> source,
		Func<TValue, bool> rule,
		Error error,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(rule);
		ArgumentExceptionExtensions.ThrowIfNull(error);

		return Core(source, rule, error, cancellationToken);

		static async Task<Suspicious<TValue>> Core(Task<Suspicious<TValue>> source, Func<TValue, bool> rule, Error error, CancellationToken cancellationToken)
		{
			var result = await source.ConfigureAwait(false);
			cancellationToken.ThrowIfCancellationRequested();

			return result.Ensure(rule, error);
		}
	}

	/// <summary>Awaits the <paramref name="source" /> and ensures an async <paramref name="rule" /> about the value; a broken rule becomes a failure with the <paramref name="error" />.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="rule">The rule; it holds when it produces <c>true</c>; must not produce <c>null</c>.</param>
	/// <param name="error">The error of the failure.</param>
	/// <param name="cancellationToken">The cancellation token; checked after the <paramref name="source" /> completes and before the <paramref name="rule" /> runs.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the <paramref name="error" />, or the unchanged result.</returns>
	public static Task<Suspicious<TValue>> Ensure<TValue>
	(
		this Task<Suspicious<TValue>> source,
		Func<TValue, Task<bool>> rule,
		Error error,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(rule);
		ArgumentExceptionExtensions.ThrowIfNull(error);

		return Core(source, rule, error, cancellationToken);

		static async Task<Suspicious<TValue>> Core(Task<Suspicious<TValue>> source, Func<TValue, Task<bool>> rule, Error error, CancellationToken cancellationToken)
		{
			var result = await source.ConfigureAwait(false);
			return await result.Ensure(rule, error, cancellationToken).ConfigureAwait(false);
		}
	}

	/// <summary>Awaits the <paramref name="source" /> and ensures an async token-receiving <paramref name="rule" /> about the value; a broken rule becomes a failure with the <paramref name="error" />.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="rule">The rule; receives the <paramref name="cancellationToken" />; it holds when it produces <c>true</c>; must not produce <c>null</c>.</param>
	/// <param name="error">The error of the failure.</param>
	/// <param name="cancellationToken">The cancellation token; checked after the <paramref name="source" /> completes, then before the <paramref name="rule" /> runs and passed into it.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the <paramref name="error" />, or the unchanged result.</returns>
	public static Task<Suspicious<TValue>> Ensure<TValue>
	(
		this Task<Suspicious<TValue>> source,
		Func<TValue, CancellationToken, Task<bool>> rule,
		Error error,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(rule);
		return source.Ensure(value => rule(value, cancellationToken), error, cancellationToken);
	}
}