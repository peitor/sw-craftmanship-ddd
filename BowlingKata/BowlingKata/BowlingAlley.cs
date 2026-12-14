using System;
using BowlingKata.PlayingAGame;
using BowlingKata.ScoreBoardWhilePlaying;

namespace BowlingKata
{
    /// <summary>
    /// Composition root: wires the bounded contexts together, as drawn in the context map.
    ///   Playing a Game --Roll---------> Visualizing Scoreboard
    ///   Playing a Game --GameFinished-> Visualizing Hall Of Fame
    /// </summary>
    public class BowlingAlley
    {
        private readonly TimeProvider timeProvider;

        public Scoreboard Scoreboard { get; } = new Scoreboard();

        public global::BowlingKata.HallOfFame.HallOfFame HallOfFame { get; } = new global::BowlingKata.HallOfFame.HallOfFame();

        public BowlingAlley() : this(TimeProvider.System)
        {
        }

        public BowlingAlley(TimeProvider timeProvider)
        {
            this.timeProvider = timeProvider;
        }

        public Game StartGame(string playerName)
        {
            var game = Game.NewGameWithPlayer(playerName, timeProvider);
            game.RollHappened += Scoreboard.RollHappened;
            game.GameFinished += HallOfFame.GameFinishedHappened;
            return game;
        }
    }
}
