using System;
using BowlingKata.PlayingAGame;
using Commons;
using AwesomeAssertions;
using NSubstitute;
using NUnit.Framework;

namespace BowlingKata.Test.PlayingAGame
{
    public class Game_IsFinished
    {
        [Test]
        public void NoRolls_NotFinished()
        {
            var game = Game.NewGameWithAnonymousPlayer();
            var gameFinishedHandler = GivenEventFinishedHandler(game);

            game.IsFinished.Should().Be(false);
            gameFinishedHandler.DidNotReceive().Invoke(Arg.Any<GameFinishedData>());
        }

        [Test]
        public void TwoRolls_NotFinished()
        {
            var game = Game.NewGameWithAnonymousPlayer();

            game.Roll(1);
            game.Roll(1);

            game.IsFinished.Should().Be(false);
        }

        [Test]
        public void EightRolls_NotFinished()
        {
            var game = Game.NewGameWithAnonymousPlayer();

            8.Times(() => game.Roll(10));

            game.IsFinished.Should().Be(false);
        }

        [Test]
        public void TwelveStrikes_GameFinished()
        {
            var game = Game.NewGameWithAnonymousPlayer();

            12.Times(() => game.Roll(10));

            game.IsFinished.Should().Be(true);
        }

        [Test]
        public void ElevenStrikes_BonusRollMissing_NotFinished()
        {
            var game = Game.NewGameWithAnonymousPlayer();

            11.Times(() => game.Roll(10));

            game.IsFinished.Should().Be(false);
        }

        [Test]
        public void TwelveStrikes_GameFinished_EventsRaised()
        {
            var game = Game.NewGameWithAnonymousPlayer();
            var gameFinishedHandler = GivenEventFinishedHandler(game);

            12.Times(() => game.Roll(10));

            gameFinishedHandler.Received(1).Invoke(Arg.Any<GameFinishedData>());
        }

        [Test]
        public void ThirteenStrikes_GameFinished_EventRaisedOnlyOnce()
        {
            var game = Game.NewGameWithAnonymousPlayer();
            var gameFinishedHandler = GivenEventFinishedHandler(game);

            13.Times(() => game.Roll(10));

            gameFinishedHandler.Received(1).Invoke(Arg.Any<GameFinishedData>());
        }

        [Test]
        public void PairsOfNineAndMiss_FinishedAfterTenFrames()
        {
            var game = Game.NewGameWithAnonymousPlayer();

            5.Times(() =>
            {
                game.Roll(9);
                game.Roll(0);
            });
            game.IsFinished.Should().Be(false);

            5.Times(() =>
            {
                game.Roll(9);
                game.Roll(0);
            });

            game.IsFinished.Should().Be(true);
        }

        [Test]
        public void SpareInTenthFrame_FinishedOnlyAfterBonusRoll()
        {
            var game = Game.NewGameWithAnonymousPlayer();

            20.Times(() => game.Roll(5));
            game.IsFinished.Should().Be(false);

            game.Roll(5);

            game.IsFinished.Should().Be(true);
        }

        [Test]
        public void NineStrikesThenOpenTenthFrame_FinishedAfterElevenRolls()
        {
            var game = Game.NewGameWithAnonymousPlayer();
            var gameFinishedHandler = GivenEventFinishedHandler(game);

            9.Times(() => game.Roll(10));
            game.Roll(3);
            game.Roll(4);

            game.IsFinished.Should().Be(true);
            gameFinishedHandler.Received(1).Invoke(Arg.Is<GameFinishedData>(data => data.TotalScore == 257));
        }

        [Test]
        public void TwelveStrikes_GameFinished_ReturnPlayerNameAndScoreInEvent()
        {
            var game = Game.NewGameWithPlayer("Peter");
            var gameFinishedHandler = GivenEventFinishedHandler(game);

            12.Times(() => game.Roll(10));

            gameFinishedHandler.Received(1).Invoke(Arg.Is<GameFinishedData>(data =>
                data.PlayerName == "Peter" && data.TotalScore == 300));
        }

        [Test]
        public void GameFinished_EventContainsFinishTime()
        {
            var finishTime = new DateTimeOffset(2026, 12, 14, 20, 15, 0, TimeSpan.Zero);
            var game = Game.NewGameWithPlayer("Peter", new FixedTimeProvider(finishTime));
            var gameFinishedHandler = GivenEventFinishedHandler(game);

            12.Times(() => game.Roll(10));

            gameFinishedHandler.Received(1).Invoke(Arg.Is<GameFinishedData>(data => data.FinishedAt == finishTime));
        }

        [Test]
        public void FifteenRollsOfOne_NotFinished()
        {
            var game = Game.NewGameWithAnonymousPlayer();

            15.Times(() => game.Roll(1));

            game.IsFinished.Should().Be(false);
        }

        private static Action<GameFinishedData> GivenEventFinishedHandler(Game game)
        {
            var gameFinishedHandler = Substitute.For<Action<GameFinishedData>>();
            game.GameFinished += gameFinishedHandler;
            return gameFinishedHandler;
        }
    }
}
