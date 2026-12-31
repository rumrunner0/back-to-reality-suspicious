using System.Threading;
using System.Threading.Tasks;
using Rumrunner0.BackToReality.SharedExtensions.Exceptions;

namespace Rumrunner0.BackToReality.Suspicious.Monad;

/// <summary>Async Require extensions for <c>Task</c>-wrapped <see cref="Suspicious{TValue}" /> results.</summary>
public static class SuspiciousOfTValueAsyncRequireExtensions
{
	/// <summary>Awaits the <paramref name="source" /> and requires a value; a success without a value becomes a failure with the <paramref name="error" />.</summary>
	/// <param name="source">The source task.</param>
	/// <param name="error">The error of the failure.</param>
	/// <param name="cancellationToken">The cancellation token; checked after the <paramref name="source" /> completes.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A task with a failed <see cref="Suspicious{TValue}" /> carrying the <paramref name="error" />, or the unchanged result.</returns>
	public static Task<Suspicious<TValue>> Require<TValue>
	(
		this Task<Suspicious<TValue>> source,
		Error error,
		CancellationToken cancellationToken = default
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(error);

		return Core(source, error, cancellationToken);

		static async Task<Suspicious<TValue>> Core(Task<Suspicious<TValue>> source, Error error, CancellationToken cancellationToken)
		{
			var result = await source.ConfigureAwait(false);
			cancellationToken.ThrowIfCancellationRequested();

			return result.Require(error);
		}
	}
}