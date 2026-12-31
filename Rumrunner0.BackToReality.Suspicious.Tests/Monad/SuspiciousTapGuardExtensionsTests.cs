namespace Rumrunner0.BackToReality.Suspicious.Tests.Monad;

using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Rumrunner0.BackToReality.Suspicious.Monad;
using Xunit;

/// <summary>Tests for the <c>Tap</c> guards, the overloads that turn a result-returning effect handed to <c>Tap</c> into a compile-time error.</summary>
/// <remarks>That such a call does not compile is a fact of the compiler, out of reach of a compiled test; these tests pin what the guards consist of, and what they do when reflection reaches them anyway. The guards are transitional and live for one release, and this class goes with them.</remarks>
public sealed class SuspiciousTapGuardExtensionsTests
{
	#region Shape

	/// <summary>Ensures that every <c>ThenTap</c> overload has a guard, a <c>Tap</c> with the same signature that is marked as a compile-time error and names <c>ThenTap</c>.</summary>
	[Fact]
	public void Guards_MirrorEveryThenTapOverload_AndAreCompileTimeErrors()
	{
		var total = 0;

		foreach (var (thenTaps, guards, _) in _families)
		{
			var steps = Methods(thenTaps, "ThenTap");
			var refusals = Methods(guards, "Tap");

			Assert.Equal(steps.Select(Signature).Order(), refusals.Select(Signature).Order());

			foreach (var refusal in refusals)
			{
				var obsolete = refusal.GetCustomAttribute<ObsoleteAttribute>();

				Assert.NotNull(obsolete);
				Assert.True(obsolete.IsError);
				Assert.Contains("ThenTap", obsolete.Message);
			}

			total += refusals.Length;
		}

		Assert.Equal(24, total);
	}

	/// <summary>Ensures that no <c>Tap</c> operator takes a result-returning effect, because the operators only observe.</summary>
	[Fact]
	public void Tap_Operators_TakeNoResultReturningEffect()
	{
		foreach (var (_, _, taps) in _families)
		{
			foreach (var tap in Methods(taps, "Tap"))
			{
				var produced = tap.GetParameters()[1].ParameterType.GetMethod("Invoke")!.ReturnType;

				Assert.True(produced == typeof(void) || produced == typeof(Task), $"{tap} takes an effect that returns {produced}");
			}
		}
	}

	#endregion

	#region Forwarding

	/// <summary>Ensures that a guard reached by reflection forwards to <c>ThenTap</c>. A failed effect replaces the result, and a successful one lets the source flow through.</summary>
	[Fact]
	public async Task Guards_ReachedByReflection_ForwardToThenTap()
	{
		var error = Error.Conflict("Entity already exists");

		foreach (var (_, guards, _) in _families)
		{
			foreach (var guard in Methods(guards, "Tap").Select(Close))
			{
				var (source, awaited) = Source(guard.GetParameters()[0].ParameterType);

				Assert.Same(error, ErrorOf(await Invoke(guard, source, error)));
				Assert.Same(awaited, await Invoke(guard, source, error: null));
			}
		}
	}

	#endregion

	#region Utilities

	/// <summary>The <c>ThenTap</c> classes, each with its guard class and the <c>Tap</c> class the guards stand beside.</summary>
	private static readonly (Type ThenTaps, Type Guards, Type Taps)[] _families =
	[
		(typeof(SuspiciousThenTapExtensions), typeof(SuspiciousTapGuardExtensions), typeof(SuspiciousTapExtensions)),
		(typeof(SuspiciousOfTValueThenTapExtensions), typeof(SuspiciousOfTValueTapGuardExtensions), typeof(SuspiciousOfTValueTapExtensions)),
		(typeof(SuspiciousAsyncThenTapExtensions), typeof(SuspiciousAsyncTapGuardExtensions), typeof(SuspiciousAsyncTapExtensions)),
		(typeof(SuspiciousOfTValueAsyncThenTapExtensions), typeof(SuspiciousOfTValueAsyncTapGuardExtensions), typeof(SuspiciousOfTValueAsyncTapExtensions))
	];

	/// <summary>Gets the public overloads of a method.</summary>
	/// <param name="type">The declaring type.</param>
	/// <param name="name">The method name.</param>
	/// <returns>The overloads.</returns>
	private static MethodInfo[] Methods(Type type, string name)
	{
		return type.GetMethods(BindingFlags.Public | BindingFlags.Static).Where(method => method.Name == name).ToArray();
	}

	/// <summary>Describes a method by its return type and its parameter types, without its name.</summary>
	/// <param name="method">The method.</param>
	/// <returns>The description.</returns>
	private static string Signature(MethodInfo method)
	{
		return $"{method.ReturnType} ({string.Join(", ", method.GetParameters().Select(static parameter => parameter.ParameterType))})";
	}

	/// <summary>Closes a generic guard over <see cref="int" /> for the chain's value and <see cref="string" /> for the effect's value.</summary>
	/// <param name="guard">The guard.</param>
	/// <returns>The closed guard, or the guard itself when it is not generic.</returns>
	private static MethodInfo Close(MethodInfo guard)
	{
		if (!guard.IsGenericMethodDefinition) return guard;
		return guard.MakeGenericMethod(guard.GetGenericArguments().Select(static argument => argument.Name == "TValue" ? typeof(int) : typeof(string)).ToArray());
	}

	/// <summary>Creates a successful source of the type a guard takes.</summary>
	/// <param name="type">The type of the guard's source parameter.</param>
	/// <returns>The source, and the result it holds (the source itself when it is not a task).</returns>
	private static (object Source, object Awaited) Source(Type type)
	{
		var plain = Unwrap(type);
		object result = plain == typeof(Suspicious) ? Suspicious.Ok() : Suspicious.Ok(42);

		return (plain == type ? result : Wrap(plain, result), result);
	}

	/// <summary>Creates an effect of the type a guard takes.</summary>
	/// <param name="type">The delegate type of the guard's effect parameter.</param>
	/// <param name="error">The error the effect fails with, or <c>null</c> for an effect that succeeds.</param>
	/// <returns>The effect.</returns>
	private static Delegate Effect(Type type, Error? error)
	{
		var invoke = type.GetMethod("Invoke")!;
		var plain = Unwrap(invoke.ReturnType);

		object result;
		if (plain == typeof(Suspicious)) result = error is null ? Suspicious.Ok() : Suspicious.Fail(error);
		else result = error is null ? Suspicious.Ok("stored") : Suspicious.Fail<string>(error);

		var body = Expression.Constant(plain == invoke.ReturnType ? result : Wrap(plain, result), invoke.ReturnType);
		return Expression.Lambda(type, body, invoke.GetParameters().Select(static parameter => Expression.Parameter(parameter.ParameterType))).Compile();
	}

	/// <summary>Invokes a guard with a source and an effect, and awaits what it returns.</summary>
	/// <param name="guard">The guard.</param>
	/// <param name="source">The source.</param>
	/// <param name="error">The error the effect fails with, or <c>null</c> for an effect that succeeds.</param>
	/// <returns>A task with the result.</returns>
	private static async Task<object> Invoke(MethodInfo guard, object source, Error? error)
	{
		var parameters = guard.GetParameters();
		var effect = Effect(parameters[1].ParameterType, error);

		object[] arguments = parameters.Length == 3 ? [source, effect, CancellationToken.None] : [source, effect];
		var produced = guard.Invoke(obj: null, arguments)!;
		if (produced is not Task task) return produced;

		await task;
		return task.GetType().GetProperty(nameof(Task<object>.Result))!.GetValue(task)!;
	}

	/// <summary>Gets the error of a result of either type.</summary>
	/// <param name="result">The result.</param>
	/// <returns>The error, or <c>null</c>.</returns>
	private static Error? ErrorOf(object result)
	{
		return result is Suspicious unit ? unit.Error : ((Suspicious<int>)result).Error;
	}

	/// <summary>Gets the type a task holds.</summary>
	/// <param name="type">The type.</param>
	/// <returns>The type the task holds, or the type itself when it is not a task.</returns>
	private static Type Unwrap(Type type)
	{
		return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Task<>) ? type.GetGenericArguments()[0] : type;
	}

	/// <summary>Wraps a value into a completed task of a given type.</summary>
	/// <param name="type">The type the task holds.</param>
	/// <param name="value">The value.</param>
	/// <returns>The task.</returns>
	private static object Wrap(Type type, object value)
	{
		return typeof(Task).GetMethod(nameof(Task.FromResult))!.MakeGenericMethod(type).Invoke(obj: null, [value])!;
	}

	#endregion
}