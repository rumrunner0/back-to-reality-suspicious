using Rumrunner0.BackToReality.SharedExtensions.Exceptions;

namespace Rumrunner0.BackToReality.Suspicious.Monad;

/// <summary>Require extensions for <see cref="Suspicious{TValue}" />. They turn a success without a value into a failure.</summary>
/// <remarks>A producer answers a miss as a success without a value when it cannot know what absence means to its caller. <c>Require</c> is where the caller says that here a value must be present.</remarks>
public static class SuspiciousOfTValueRequireExtensions
{
	/// <summary>Requires a value; a success without a value becomes a failure with the <paramref name="error" />.</summary>
	/// <param name="source">The source.</param>
	/// <param name="error">The error of the failure.</param>
	/// <typeparam name="TValue">The value type.</typeparam>
	/// <returns>A failed <see cref="Suspicious{TValue}" /> carrying the <paramref name="error" />, or this <see cref="Suspicious{TValue}" /> unchanged.</returns>
	/// <remarks>A result with a value and a failure flow through by reference. ANY success without a value is replaced, whatever its kind.</remarks>
	public static Suspicious<TValue> Require<TValue>
	(
		this Suspicious<TValue> source,
		Error error
	)
	where TValue : notnull
	{
		ArgumentExceptionExtensions.ThrowIfNull(source);
		ArgumentExceptionExtensions.ThrowIfNull(error);

		return source.HasValue || source.IsFailure ? source : Suspicious<TValue>.CreateFailure(error);
	}
}