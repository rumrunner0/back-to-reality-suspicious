using System;
using System.Threading;
using System.Threading.Tasks;

namespace Rumrunner0.BackToReality.Suspicious.Monad;

/// <summary>Async Tap guards for the unit <see cref="Suspicious" /> and <c>Task</c>-wrapped unit results.</summary>
/// <remarks>
/// <para>* These are NOT operators. A call to any of them does not compile, and that is their whole purpose. <c>Tap</c> only observes, so a result-returning effect handed to an observing overload would have its failure silently ignored. Each guard takes exactly such an effect, wins overload resolution over the observing overloads, and turns the call into an error that names <c>ThenTap</c>.</para>
/// <para>* The bodies forward to <c>ThenTap</c>, so a call that reaches a guard anyway (reflection, a compiler that does not enforce the attribute) still counts the effect.</para>
/// <para>* The guards are TRANSITIONAL. They ship with the one release that gives <c>Tap</c> its present meaning, so that code written when a <c>Tap</c> with a unit-result effect still counted fails to compile instead of silently changing its meaning. The release after it removes them; from then on <c>Tap</c> simply ignores whatever its effect returns.</para>
/// </remarks>
public static class SuspiciousAsyncTapGuardExtensions
{
	/// <summary>The compile-time error message of every guard.</summary>
	private const string _MESSAGE = "Use ThenTap. A result-returning effect is a step of the main flow, and Tap only observes, so it would ignore the failure of the effect.";

	/// <summary>Refuses an async result-returning <paramref name="effect" /> at compile time. <c>Tap</c> only observes; use <c>ThenTap</c>.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <returns>The result of the matching <c>ThenTap</c> overload.</returns>
	[Obsolete(_MESSAGE, error: true)]
	public static Task<Suspicious> Tap
	(
		this Suspicious source,
		Func<Task<Suspicious>> effect,
		CancellationToken cancellationToken = default
	)
	{
		return source.ThenTap(effect, cancellationToken);
	}

	/// <summary>Refuses an async token-receiving result-returning <paramref name="effect" /> at compile time. <c>Tap</c> only observes; use <c>ThenTap</c>.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <returns>The result of the matching <c>ThenTap</c> overload.</returns>
	[Obsolete(_MESSAGE, error: true)]
	public static Task<Suspicious> Tap
	(
		this Suspicious source,
		Func<CancellationToken, Task<Suspicious>> effect,
		CancellationToken cancellationToken = default
	)
	{
		return source.ThenTap(effect, cancellationToken);
	}

	/// <summary>Refuses an async <paramref name="effect" /> that returns a <see cref="Suspicious{TEffectValue}" /> at compile time. <c>Tap</c> only observes; use <c>ThenTap</c>.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <typeparam name="TEffectValue">The value type of the effect's result.</typeparam>
	/// <returns>The result of the matching <c>ThenTap</c> overload.</returns>
	[Obsolete(_MESSAGE, error: true)]
	public static Task<Suspicious> Tap<TEffectValue>
	(
		this Suspicious source,
		Func<Task<Suspicious<TEffectValue>>> effect,
		CancellationToken cancellationToken = default
	)
	where TEffectValue : notnull
	{
		return source.ThenTap(effect, cancellationToken);
	}

	/// <summary>Refuses an async token-receiving <paramref name="effect" /> that returns a <see cref="Suspicious{TEffectValue}" /> at compile time. <c>Tap</c> only observes; use <c>ThenTap</c>.</summary>
	/// <param name="source">The source.</param>
	/// <param name="effect">The effect.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <typeparam name="TEffectValue">The value type of the effect's result.</typeparam>
	/// <returns>The result of the matching <c>ThenTap</c> overload.</returns>
	[Obsolete(_MESSAGE, error: true)]
	public static Task<Suspicious> Tap<TEffectValue>
	(
		this Suspicious source,
		Func<CancellationToken, Task<Suspicious<TEffectValue>>> effect,
		CancellationToken cancellationToken = default
	)
	where TEffectValue : notnull
	{
		return source.ThenTap(effect, cancellationToken);
	}

	/// <summary>Refuses a sync result-returning <paramref name="effect" /> at compile time. <c>Tap</c> only observes; use <c>ThenTap</c>.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="effect">The effect.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <returns>The result of the matching <c>ThenTap</c> overload.</returns>
	[Obsolete(_MESSAGE, error: true)]
	public static Task<Suspicious> Tap
	(
		this Task<Suspicious> source,
		Func<Suspicious> effect,
		CancellationToken cancellationToken = default
	)
	{
		return source.ThenTap(effect, cancellationToken);
	}

	/// <summary>Refuses an async result-returning <paramref name="effect" /> at compile time. <c>Tap</c> only observes; use <c>ThenTap</c>.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="effect">The effect.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <returns>The result of the matching <c>ThenTap</c> overload.</returns>
	[Obsolete(_MESSAGE, error: true)]
	public static Task<Suspicious> Tap
	(
		this Task<Suspicious> source,
		Func<Task<Suspicious>> effect,
		CancellationToken cancellationToken = default
	)
	{
		return source.ThenTap(effect, cancellationToken);
	}

	/// <summary>Refuses an async token-receiving result-returning <paramref name="effect" /> at compile time. <c>Tap</c> only observes; use <c>ThenTap</c>.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="effect">The effect.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <returns>The result of the matching <c>ThenTap</c> overload.</returns>
	[Obsolete(_MESSAGE, error: true)]
	public static Task<Suspicious> Tap
	(
		this Task<Suspicious> source,
		Func<CancellationToken, Task<Suspicious>> effect,
		CancellationToken cancellationToken = default
	)
	{
		return source.ThenTap(effect, cancellationToken);
	}

	/// <summary>Refuses a sync <paramref name="effect" /> that returns a <see cref="Suspicious{TEffectValue}" /> at compile time. <c>Tap</c> only observes; use <c>ThenTap</c>.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="effect">The effect.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <typeparam name="TEffectValue">The value type of the effect's result.</typeparam>
	/// <returns>The result of the matching <c>ThenTap</c> overload.</returns>
	[Obsolete(_MESSAGE, error: true)]
	public static Task<Suspicious> Tap<TEffectValue>
	(
		this Task<Suspicious> source,
		Func<Suspicious<TEffectValue>> effect,
		CancellationToken cancellationToken = default
	)
	where TEffectValue : notnull
	{
		return source.ThenTap(effect, cancellationToken);
	}

	/// <summary>Refuses an async <paramref name="effect" /> that returns a <see cref="Suspicious{TEffectValue}" /> at compile time. <c>Tap</c> only observes; use <c>ThenTap</c>.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="effect">The effect.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <typeparam name="TEffectValue">The value type of the effect's result.</typeparam>
	/// <returns>The result of the matching <c>ThenTap</c> overload.</returns>
	[Obsolete(_MESSAGE, error: true)]
	public static Task<Suspicious> Tap<TEffectValue>
	(
		this Task<Suspicious> source,
		Func<Task<Suspicious<TEffectValue>>> effect,
		CancellationToken cancellationToken = default
	)
	where TEffectValue : notnull
	{
		return source.ThenTap(effect, cancellationToken);
	}

	/// <summary>Refuses an async token-receiving <paramref name="effect" /> that returns a <see cref="Suspicious{TEffectValue}" /> at compile time. <c>Tap</c> only observes; use <c>ThenTap</c>.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="effect">The effect.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	/// <typeparam name="TEffectValue">The value type of the effect's result.</typeparam>
	/// <returns>The result of the matching <c>ThenTap</c> overload.</returns>
	[Obsolete(_MESSAGE, error: true)]
	public static Task<Suspicious> Tap<TEffectValue>
	(
		this Task<Suspicious> source,
		Func<CancellationToken, Task<Suspicious<TEffectValue>>> effect,
		CancellationToken cancellationToken = default
	)
	where TEffectValue : notnull
	{
		return source.ThenTap(effect, cancellationToken);
	}
}