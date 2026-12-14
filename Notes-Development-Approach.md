# My approach in thinking and developing a new feature called "Hall Of Fame" as a separate bounded context.

## New Feature
Introduced new feature: How do we know when a game is finished?
* bool property?
* raise event? callback gets called?

## Decision
Use a property. #KISS

## Question
Write an adapter "GameListener" for the Game? Add a property on the Game?
## Decision
Use property on the Game. #KISS

## Question
Write additional test for the feature or add assert to existing Game Tests?0

## Decision
Write new test to get a feeling for the property.
  
  
_After 2 new tests I found it too cumbersome..._
  
   
## Decision
Add additional Assert to existing tests.

```
        [Test]
        public void InitialScoreShouldBeZero()
        {
            Assert.AreEqual(0, game.Score());
            Assert.That(game.IsFinished == false);
        }
```

## Finding		
Bug here? Test "InitialScoreShouldBeZero?" in the Game.IsFinished of ScoreForFrame(10)
Not really... It's the API and my interpretation.

## Revert 
Revert decision: Add additional Assert to existing tests.  

  
Is there a bug in this return statement?  

```
  return rollIndexNeededForCalculableResult >= currentRoll && currentRoll != 0 ? -1 : score;
```


## Starting now with Hall Of Fame.

  
-> Shared Kernel Approach.

   1. Detect via event when game has finished. Store that in DB.  
   2. Hall Of Fame reads from that DB.  

## Decision
First all in memory. #KISS

## Decision
Next step: refactor to a "database" --> global state between bounded context (still being shared kernel).

  
# What is ugly at the moment?


  * The raising of the event is in the Game.  
  * The raise event is probably buggy and broken.
  * The world hooks up events... Is that responsibility of the world?

    
# Continuation on 2019-05-13
  
## Fix raising event code in Game -> Separation of Concerns (SoC).

  And there was a bug in there.
  
## Don't use a field in tests!   

Example "gameFinishedEventCalledNumberOfTimes" --> Parallel runs? Avoid Threading issues!

        [Test]
        public void NoRolls_NotFinished()
        {
            ListenToEvents();
            Assert.That(game.IsFinished == false);
            Assert.That(gameFinishedEventCalledNumberOfTimes == 0);
        }

        private void ListenToEvents()
        {
            // call how often the event was called
            gameFinishedEventCalledNumberOfTimes = 0;
            game.GameFinished += GameFinishedCounter;
        }
		
        int gameFinishedEventCalledNumberOfTimes;
        private void GameFinishedCounter(GameFinishedData obj)
        {
            gameFinishedEventCalledNumberOfTimes++;
        }

## Decision
Every test gets its own instance of "new Game()".





## Decision 
Replace FakeItEasy with Nsubstitute. Nicer Asserts on Action methods.

# TODO LIST 
  * 3 top games finished, 1 new top game finishes -> assert on result
  * Simulate games and verify if we really see the final topscore --> Assumption event gets raised too early.
  
  * DISCUSSION: 
  *    What does "game finishes" mean?
  *    write 1 integration test, is that enough?
  
  
What is ugly at the moment? 

  * The raising of the event is still in the Game.  
  * The static Database behaves like a database. Parallel test runs fail. Sounds familiar? :)

  
---  

  

# Self Reflection 2019-06-28 (2 months later since last work)

It took me a while to understand how the code works :/
I started to read by refactoring :)



## Issue found: Code Smell
Found 1 issue in Game and annotated with TODO. 
  
       // TODO: FIXME: ASAP!  This call is important. 
       IsFinished = Frame10HasValidScore();

## Fixed global state issue, that caused to fail parallel test runs.

Issue: Shared state causes tests to sometime work and sometimes not!

Parallel change to introduce a "Database" and a "Config.ConnectionString". 

The "Config.Connectionstring" allows tests (and users) to specify which database to use and have their own database. 

## Separated all classes into own files and folders
Now we have 3 folders for the 3 bounded contexts: 
  1. PlayingAGame
  2. ScoreBoardWhilePlaying 
  3. HallOfFame

## Started on running ScoreBoard logic
Major refactoring needed :(

# TODO

The current context map looks like this:
![Current Context Map - 2 Bounded Context](images/2019-07-12-bounded-context-not-separated.png)


  * Scoreboard should not use the Game, but have its own. Separate Bounded Contexts!  
    Start with ScoreBoard_VerifyWhilePlaying.  
  * The raising of the event is still in the Game.  
  * TODOs in code.
  * Scoreboard simulation in tests.  
    Player "Peter" rolls 10, 4, 7, 1 --> Sees state of Game
  * Hall Of Fame 
    should verify Playername, Score, ...
  * The world that hooks up HallOfFame and Game is weird somehow.
  * Bug: ScoreForFrame is the sum over all frames until the one. Not just score for that frame.
  * Invalid rolls should throw: Roll(11) or Roll(5), Roll(5). 

  
# Self Reflection 2019-07-12 

  * The ScoreForFrame is ugly as hell.  
  * The codebase is in bad shape. 
  
  
## Decision: Remove TotalScore and use only CurrentScore.

## Thought: Game class has too many responsibilities. Fix that next.

## Thought: Use ApprovalTests to nail the current state and refactor code.



# Continuation on 2021-07-28 .. 2021-08-03

## Scoreboard got its own Game -> separate bounded contexts
Parallel change: duplicated the Game into ScoreBoardWhilePlaying (ScoreWhilePlayingGame), redirected the callers, then removed the dead code.

## Decision
The Game only raises a `RollHappened` event (with PlayerName and Pins). The Scoreboard listens to it and calculates the score.

## Decision
The `GameFinished` event is raised by the Scoreboard (not the Game anymore). The Hall Of Fame listens to it.

## Done (closed from todo.md)
  * Scoreboard should not use the Game, but have its own. Separate Bounded Contexts!
  * The raising of the event is in the Game. --> moved out of the Game.
  * The raise event is probably buggy and broken. --> rewritten in the Scoreboard, covered by tests.
  * Fixed global state issue that caused parallel test runs to fail (Database + Config.ConnectionString).
  * Separated all classes into own files and folders, one folder per bounded context.
  * Removed TotalScore, only CurrentScore is used.
  * Switched to FluentAssertions.

Open items are in [BowlingKata/todo.md](BowlingKata/todo.md).

# Continuation on 2026-12-14

## Decision (revises the 2021 decision above): GameFinished is raised by the Game again
Compared the code with the context map (images/04-context-map-...png): both events come from **Playing a Game**,
`Roll` → Scoreboard and `GameFinished` → Hall Of Fame. The Scoreboard and the Hall Of Fame are independent consumers.

The flow `Game → Scoreboard → Hall Of Fame` was wrong:
  * "When is a game finished?" is a rule of Playing a Game, not of a visualizing context.
  * Hall Of Fame depended on the Scoreboard although they have nothing to do with each other.

Now:
  * `Game` tracks its frames, knows `IsFinished` and raises `GameFinished` (PlayerName, TotalScore) exactly once.
  * The Scoreboard only listens to `Roll` and calculates its running score. No more `GameFinished`/`IsFinished` there.
  * Hall Of Fame tests wire `game.GameFinished += hallOfFame.GameFinishedHappened`, no Scoreboard involved.
  * The scoring rules exist twice now (Game and ScoreWhilePlayingGame). Accepted: separate bounded contexts with their own models.
  * Side effect: the old finish detection (`currentRoll >= 12`) missed short games, e.g. 9 strikes + open 10th frame (11 rolls). Covered by a test now.

## Hall Of Fame got the Date from the context map
  * `Game` puts `FinishedAt` into `GameFinishedData`. Time comes from an injectable `TimeProvider`, tests use `FixedTimeProvider`.
  * `BowlingGame` in the Hall Of Fame stores the `Date`.
  * Decision: same score -> the earlier game ranks higher. Before, ties were ordered by insertion order of the database by accident.

## BowlingAlley as composition root
`BowlingAlley.StartGame(playerName)` wires a new Game to the Scoreboard (Roll) and the Hall Of Fame (GameFinished).
The context map is now visible in one place in the code, not spread over the tests.
Hall Of Fame simulations use it. Only `SameScore_EarlierGameRanksHigher` wires by hand (two clocks, delayed event delivery).
