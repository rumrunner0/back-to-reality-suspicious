# TODO

The order of work for this package and the changes that are decided but not written yet.

## `ThenTap`: a name of its own for the step that counts

Decided 2026-12-29, written 2026-12-30, committed and released 2026-12-31 (`0.15.0`).

### The problem

`Tap` means two different things today, and overload resolution chooses between them by what the effect returns.

| Meaning | How it is written today | What happens |
|---|---|---|
| a side branch (a log line, a metric) | `Tap` with an effect that returns nothing | the result flows through, whatever the effect did |
| a step that counts, without a value (a save, a charge) | `Tap` with an effect that returns the unit `Suspicious`, "the veto flavor" | a failure of the effect replaces the result |
| a step that counts, with a value (a write that returns the stored entity, a check that returns a `bool`) | not covered | the effect binds to the observing overload, and its failure is SILENTLY IGNORED |

The third row contradicts the README, which says that a result that would be ignored should count. Nothing warns: the call compiles and reads like the second row.

A step counts when its failure must stop the chain. A side branch and a step that counts both keep the value of the chain, and the only difference is whether a failure of the step stops the chain.

### The decision

The step that counts gets a name of its own, `ThenTap`. `Then` says that the step is part of the main flow and its failure counts; `Tap` says that the chain keeps its value. `Tap` stays the side branch only. Other libraries name the same operation `flatTap` or `Check`.

A name of its own turns a missing overload into a compile error instead of a silently ignored failure.

### The guards live for one release (decided 2026-12-31)

The guards ship with the release that gives `Tap` its new meaning, `0.15.0`, and the release after it deletes them, all of them.

In that one release they do what a plain removal cannot. Code written for the earlier meaning, a `Tap` with an effect that returns the unit `Suspicious`, fails to compile and is told to use `ThenTap`; without them the same call would compile against the observing overload and silently stop counting. So the release that changes what `Tap` means is the one that says so.

After that the separation rests on the two names alone. `Tap` runs a side branch and ignores whatever its effect returns, a result included; an effect whose failure must stop the chain is written with `ThenTap`. Choosing the right one is then the caller's job, as it is in other libraries, and the compiler no longer checks it. The reason not to keep the guards for good: they are a lot of code that exists only to fail, 24 overloads in four classes and a test class that needs reflection.

Not chosen: keeping the guards for good (a wrong `Tap` would never compile, at the price of that code), and deleting them now (the leanest, but an existing `Tap` with a result-returning effect would change its meaning without any error).

Outcome: the guards shipped in `0.15.0` only. They were deleted on 2026-12-31 (`Deleted the Tap guards`), for the release that follows it.

### The order (agreed 2026-12-30, the fifth step 2026-12-31)

1. A consumer that already carries its own copy of `ThenTap` and of the guards finishes and commits its side. This step is outside this repository. Done 2026-12-30.
2. Here: the work below, then a release. The work is written and committed (2026-12-31, `Added the ThenTap family` and `Turned the veto Tap into guards`) and released (2026-12-31, `0.15.0`). Done 2026-12-31.
3. The packages that depend on this one are released against the new version, before the applications move. Done 2026-12-31.
4. The consumers bump. A consumer that carried its own copy deletes it; its calls do not change, because `ThenTap` and the guards then come from this package.
5. Here: the next release deletes the guards, once the consumers have moved. Done 2026-12-31 (`Deleted the Tap guards`), in the release that also brings `Require` and `Ensure`.

Until step 4 a consumer's own guards stay, because until then they are the only thing that stops a wrong `Tap` there. After step 5 nothing stops one: a `Tap` with a result-returning effect compiles and ignores the failure of the effect.

### The work

- [x] Write the `ThenTap` family in a folder of its own, `Monad/ThenTap/`, laid out like `Monad/Tap/`: 24 overloads, the mirror of the `Then` family. For each of the four sources (`Suspicious`, `Suspicious<TValue>`, `Task<Suspicious>`, `Task<Suspicious<TValue>>`) and each of the three shapes (a sync effect, an async effect, an async effect that receives the token) there are two overloads: one for an effect that returns the unit `Suspicious`, one for an effect that returns `Suspicious<TEffectValue>`. Done 2026-12-30: four classes in `Monad/ThenTap/`, 24 overloads. The twelve for a unit-result effect are the veto overloads of `Tap` moved under the new name, their code unchanged (their doc comments were rephrased on 2026-12-31, see below); the twelve for a `Suspicious<TEffectValue>` effect are derived from them. Checked against the published package: in 532 combinations of source, state, shape, outcome of the effect and token, `ThenTap` gives exactly what the veto `Tap` gave; in 560 more, an effect with a value gives what the same effect ending in `AsUnit()` gives.
  - The plain-result overloads hold the logic, as the veto overloads of `Tap` do today: skip a result that has no value to give (on a source with a value), run the effect, refuse `null`, let a failure replace the result (`AsFailure<TValue>()` on a source with a value, `AsUnit()` on a source without one), otherwise return the source itself, so the success kind is preserved.
  - The task-source overloads await the source and call the plain-result overload. The token rule is the one of the veto overloads of `Tap`.
  - The token-receiving overloads only pass the token on.
- [x] Turn the twelve veto overloads of `Tap`, the ones whose summary says "result-returning effect", into guards: they are `ThenTap` under the old name, so they stop being operators. They must NOT simply be deleted. The same call would keep compiling against the observing overload and would silently stop checking: a `Tap` with an effect that returns the unit `Suspicious` reports success after the effect failed (tried with a stand-in that has only the observing overload). So each becomes an overload marked `[Obsolete(…, error: true)]` with a message that says to use `ThenTap`. This is a BREAKING change, on purpose: every such call fails to compile until it says `ThenTap`. Done 2026-12-30. The guards live in classes of their own, `Suspicious…TapGuardExtensions`, four files beside the `Tap` files (decided by the owner on 2026-12-30), so the `Tap` classes hold the side branch only. The price: an assembly compiled against an earlier version that calls the veto `Tap` no longer finds the method at run time.
- [x] Add the same guards for an effect that returns `Suspicious<TEffectValue>`, the case that is silently ignored today. A trial showed that overload resolution picks such an overload over the observing one, for a lambda and for a method group, on a task source and on a plain result. Done 2026-12-30: twelve more, 24 guards in all, one per `ThenTap` overload. Checked by compiling: 84 wrong calls (every source, effect and shape, as a lambda, as a method name and as an async lambda, with and without the token) are each refused by a guard; 132 valid calls compile without a diagnostic, the side branch in every form among them (`v => counter++`, an effect that returns `Task<int>`, a block that discards a result on purpose); 20 calls of `ThenTap` with an effect that returns no result are refused.
- [x] Tests, beside the four that cover `Tap` today (`Tap_ObservesValue_VetoesOnEffectFailure_AndSkipsValuelessResults`, `Tap_ObservesAnySuccess_VetoesOnEffectFailure_AndSkipsFailure` and their two `Tap_Async_...` siblings): every source, shape and kind of effect; the preserved instance; the skipped effect on a result without a value; the `null` rule; the token rule; the guards (a compile-time fact, so a note in the test file names it). Done 2026-12-30. The four `Tap` tests keep the observing half, under names without the veto (`Tap_ObservesAnySuccess_AndSkipsFailure`, `Tap_ObservesValue_AndSkipsValuelessResults`, `Tap_Async_ObservesAnySuccess_AndSkipsFailure`, `Tap_Async_ObservesValue_AndPreservesInstance`); eight `ThenTap` tests cover both kinds of effect on every source, the token and the `null` rule; `SuspiciousTapGuardExtensionsTests` pins the guards: every `ThenTap` overload has a `Tap` twin marked as an error, no `Tap` operator takes a result-returning effect, and a guard reached by reflection forwards to `ThenTap`. That a wrong call does not compile is a fact of the compiler; it was checked outside the test project, by compiling such calls.
- [x] `README.md`, the section "Side effects": split it into the side branch (`Tap`, `TapError`) and the step that counts (`ThenTap`), and drop the sentence about routing result-returning lambdas to the veto flavor. Done 2026-12-30; the async sample writes its audit with `ThenTap` too.
- [x] `CLAUDE.md`: rewrite the gotcha about `Tap`, and remove the two gotchas that follow it (the known gap, and choosing the combinator by what the effect returns). Done 2026-12-30: three gotchas stand in place of the two (`ThenTap`, the guards, choosing the combinator).
- [x] The Advanced demo: the charge is a step that counts, so it is written with `ThenTap`; its comment about the hand-rolled form stays true. Done 2026-12-30: the charge of `OrderCheckout` and the audit of `AsyncPipeline` are `ThenTap`, and the gallery prints what it printed before.
- [x] The second type parameter is named `TEffectValue` in the trial code; confirm the name. Confirmed by the owner on 2026-12-30.
- [x] Rephrase the doc comments this work wrote so that no en dash, em dash or colon carries a sentence (asked by the owner on 2026-12-31; semicolons stay, a summary stays on one line). Done 2026-12-31 for the `ThenTap` family, the guards, their tests and the doc lines this work changed in older files; the message of the guards follows the same rule. The rule is in `CLAUDE.md`, "Code style".
- [ ] Rephrase the older doc comments of the package the same way, as a change of its own, if the owner asks for it: about 500 lines in the library, the tests and the demo carry a dash, a colon or a semicolon as structure.
- [x] Release, with the `/release` skill. Done 2026-12-31: `0.15.0` is published, with the guards in it. Checked the same day: the version restores from the public feed, its assembly is byte for byte the one packed at the release commit, `ThenTap` works from it and a wrong `Tap` is refused.
- [x] Delete the guards in the release after `0.15.0`, once the consumers have moved (decided 2026-12-31, see "The guards live for one release"). Done 2026-12-31: the four guard files and `SuspiciousTapGuardExtensionsTests` are deleted, the documents are reworded as listed below, and each of the four `Tap` tests now also pins that a result-returning effect is run and ignored.
  - What goes: the four `Suspicious…TapGuardExtensions` files in `Monad/Tap/`, and the test class `SuspiciousTapGuardExtensionsTests`.
  - What is reworded, because it speaks of the guards: the transition sentences of "Side effects" in `README.md`; in `CLAUDE.md`, the guards gotcha, the words about the guards in the code style bullet on the family folders, and the last sentence of the gotcha about choosing the combinator; the last sentence of the remarks of the four `Tap` classes.
  - What stays true and is said in their place: `Tap` ignores whatever its effect returns, a result included.
  - For a consumer nothing breaks: a call that did not compile compiles again. The notes of that release should still say that the check is gone.

### On a version without `ThenTap`

A consumer that needs the step that counts with a value writes it by hand, as a `Then` that hands the value back. The last link depends on the effect: `.Then(v => Effect(v).Map(_ => v))` for an effect with a value, `.Then(v => Effect(v).Then(() => Suspicious.Ok(v)))` for an effect without one, because a result without a value has nothing to map. Ending the effect with `AsUnit()` inside the veto `Tap` works too.

## `Require` and `Ensure`

Decided, written and released 2026-12-31 (`0.16.0`).

Two links that a consumer carried as its own copy move here, with the forms a family of this package needs.

- `Require(error)` turns a success without a value into a failure with the given error. A producer answers a miss as a success when it cannot know what absence means, and the consumer says here that a value must be present.
- `Ensure(rule, error)` checks a plain rule about the value. A broken rule becomes a failure with the given error, and a rule that holds lets the instance through.

### The decisions (2026-12-31, the owner's)

- The forms cover the sources with a value only. `Require` has two, on a plain result and on a task of one. `Ensure` has six, on the same two sources with a sync rule, an async rule and an async rule that receives the token. A unit result has no value to require or to check, so it gets neither.
- The task-source forms take the optional trailing token like every task-source member, also where the form itself does no work a token could stop.
- The error is a ready `Error`, as the consumer's copy had it. There is no factory form and no default error.
- They are two families, `Monad/Require/` and `Monad/Ensure/`.

### The work

- [x] Write the two families: `SuspiciousOfTValueRequireExtensions`, `SuspiciousOfTValueAsyncRequireExtensions`, `SuspiciousOfTValueEnsureExtensions` and `SuspiciousOfTValueAsyncEnsureExtensions`. Done 2026-12-31. Checked against the consumer's own forms in 50 comparisons (every state of the source, a rule that holds and one that is broken, every form): no difference.
- [x] Tests: two for the plain result (`Require_TurnsValuelessSuccessIntoFailure_AndKeepsValueAndFailure`, `Ensure_ChecksRuleOnlyOnValue_FailsOnBrokenRule_AndKeepsInstance`) and three for the task and async forms, the token and the `null` rule among them. Done 2026-12-31.
- [x] `README.md` ("Chaining results"), `CLAUDE.md` (the surface, the folders, a gotcha, the absent list) and two lines of the Essentials demo (`MissOnEitherRail`, `ChainingResults`). Done 2026-12-31.
- [x] Release, with the `/release` skill. Done 2026-12-31: `0.16.0` is published, with `Require` and `Ensure` in it and without the guards.