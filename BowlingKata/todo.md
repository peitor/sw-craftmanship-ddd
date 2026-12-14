# TODO
Only open items. Done items, decisions and reflections live in [Notes-Development-Approach.md](../Notes-Development-Approach.md).

## Bugs
* ScoreForFrame is the sum over all frames until the one. Not just the score for that frame.
* Invalid rolls should throw: Roll(11) or Roll(5), Roll(5).
* More than 21 rolls throw an IndexOutOfRangeException, e.g. `100.Times(() => game.Roll(5))`.
  A test currently pins that behaviour (RollingMoreThen21TimesShouldThrowException).

## Smells
* Complicated bool: `return rollIndexNeededForCalculableResult >= currentRoll && currentRoll != 0 ? -1 : score;`
* `// TODO: FIXME: ASAP!  This call is important.` in ScoreWhilePlayingGame.
* ScoreForFrame is ugly as hell.
* ScoreWhilePlayingGame has too many responsibilities (formerly: Game).
* The static Database/Config is still not safe for parallel test runs (static ConnectionString set per test).
* The world that hooks up the bounded contexts is weird somehow (wiring happens in the tests, no composition root).
* Inconsistent APIs between Game.NewGameWithPlayer and new Scoreboard().
* Fix the remaining TODOs in code.
* Update the context map image (images/2019-07-12-bounded-context-not-separated.png is outdated).

## Features
* Scoreboard simulation in tests: Player "Peter" rolls 10, 4, 7, 1 --> sees state of game.
* Hall Of Fame should verify Playername, Score, ...

## Open questions
* What does "game finishes" mean? Which bounded context owns it?
* Write 1 integration test, is that enough?

## Experiments
* Use ApprovalTests to nail the current state and refactor code.
