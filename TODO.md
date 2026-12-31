# TODO

The order of work for this package and the changes that are decided but not written yet.

## `ThenTap`: a name of its own for the step that counts

Decided 2026-12-29, written 2026-12-30, committed and released 2026-12-31 (`0.15.0`).

### The problem (up to `0.14.3`)

`Tap` meant two different things, and overload resolution chose between them by what the effect returned.

| Meaning | How it was written | What happened |
|---|---|---|
| a side branch (a log line, a metric) | `Tap` with an effect that returns nothing | the result flowed through, whatever the effect did |
| a step that counts, without a value (a save, a charge) | `Tap` with an effect that returns the unit `Suspicious`, "the veto flavor" | a failure of the effect replaced the result |
| a step that counts, with a value (a write that returns the stored entity, a check that returns a `bool`) | not covered | the effect bound to the observing overload, and its failure was SILENTLY IGNORED |

The third row contradicted the README of that time, which said that a result that would be ignored should count. Nothing warned: the call compiled and read like the second row.

A step counts when its failure must stop the chain. A side branch and a step that counts both keep the value of the chain, and the only difference is whether a failure of the step stops the chain.

### The decision

The step that counts got a name of its own, `ThenTap`. `Then` says that the step is part of the main flow and its failure counts; `Tap` says that the chain keeps its value. `Tap` is the side branch only. Other libraries name the same operation `flatTap` or `Check`.

A name of its own turns a missing overload into a compile error instead of a silently ignored failure.

### The guards lived for one release (decided 2026-12-31)

`0.15.0` carried guards: one `Tap` overload per `ThenTap` overload, marked as a compile-time error that names `ThenTap`. They did what a plain removal could not. Code written for the earlier meaning, a `Tap` with an effect that returns the unit `Suspicious`, failed to compile instead of silently changing its meaning. So the release that changed what `Tap` means was the one that said so.

`0.16.0` deleted them, all of them. They were a lot of code that existed only to fail, 24 overloads in four classes and a test class that needed reflection, and the two names are a clean separation by themselves. Since then `Tap` runs a side branch and ignores whatever its effect returns, a result included. Choosing `ThenTap` for an effect whose failure must stop the chain is the caller's job, as it is in other libraries, and the compiler does not check it.

Not chosen: keeping the guards for good (a wrong `Tap` would never compile, at the price of that code), and deleting them at once (the leanest, but an existing `Tap` with a result-returning effect would have changed its meaning without any error).

### The work

- [x] Write the `ThenTap` family in a folder of its own, `Monad/ThenTap/`, laid out like `Monad/Tap/`: 24 overloads, the mirror of the `Then` family. For each of the four sources (`Suspicious`, `Suspicious<TValue>`, `Task<Suspicious>`, `Task<Suspicious<TValue>>`) and each of the three shapes (a sync effect, an async effect, an async effect that receives the token) there are two overloads: one for an effect that returns the unit `Suspicious`, one for an effect that returns `Suspicious<TEffectValue>`. Done 2026-12-30: four classes in `Monad/ThenTap/`, 24 overloads. The twelve for a unit-result effect are the veto overloads of `Tap` moved under the new name, their code unchanged (their doc comments were rephrased on 2026-12-31); the twelve for a `Suspicious<TEffectValue>` effect are derived from them. Checked against the published package: in 532 combinations of source, state, shape, outcome of the effect and token, `ThenTap` gives exactly what the veto `Tap` gave; in 560 more, an effect with a value gives what the same effect ending in `AsUnit()` gives.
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
- [x] Delete the guards in the release after `0.15.0`, once the consumers have moved (decided 2026-12-31, see "The guards lived for one release"). Done 2026-12-31: the four guard files and `SuspiciousTapGuardExtensionsTests` are deleted, the documents are reworded, and each of the four `Tap` tests now also pins that a result-returning effect is run and ignored.

## `Require` and `Ensure`

Decided, written and released 2026-12-31 (`0.16.0`).

Two links that a consumer carried as its own copy moved here, with the forms a family of this package needs.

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