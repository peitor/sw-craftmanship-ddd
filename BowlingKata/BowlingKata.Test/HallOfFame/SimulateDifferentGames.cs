using System;
using BowlingKata.PlayingAGame;
using Commons;
using AwesomeAssertions;
using NUnit.Framework;

namespace BowlingKata.Test.HallOfFame
{
    public class SimulateDifferentGames
    {
        [Test]
        public void OnePerfectGameFinished_SeeScoreAndBowlersName()
        {
            Config.ConnectionString = System.Reflection.MethodBase.GetCurrentMethod().Name;
            
            var hallOfFame = new BowlingKata.HallOfFame.HallOfFame();
            var game = Game.NewGameWithPlayer("Peter Any-Bowler-Name");
            game.GameFinished += hallOfFame.GameFinishedHappened;

            
            12.Times(() => game.Roll(10));

            hallOfFame[0].PlayerName.Should().Be("Peter Any-Bowler-Name");
        }

        [Test]
        public void OnePerfectGameFinished_SeeDate()
        {
            Config.ConnectionString = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var finishTime = new DateTimeOffset(2026, 12, 14, 20, 15, 0, TimeSpan.Zero);

            var hallOfFame = new BowlingKata.HallOfFame.HallOfFame();
            var game = Game.NewGameWithPlayer("Peter", new FixedTimeProvider(finishTime));
            game.GameFinished += hallOfFame.GameFinishedHappened;

            12.Times(() => game.Roll(10));

            hallOfFame[0].Date.Should().Be(finishTime);
        }

        [Test]
        public void SameScore_EarlierGameRanksHigher()
        {
            Config.ConnectionString = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var hallOfFame = new BowlingKata.HallOfFame.HallOfFame();
            var later = Game.NewGameWithPlayer("later", new FixedTimeProvider(new DateTimeOffset(2026, 12, 14, 21, 0, 0, TimeSpan.Zero)));
            var earlier = Game.NewGameWithPlayer("earlier", new FixedTimeProvider(new DateTimeOffset(2026, 12, 14, 20, 0, 0, TimeSpan.Zero)));
            later.GameFinished += hallOfFame.GameFinishedHappened;
            earlier.GameFinished += hallOfFame.GameFinishedHappened;

            // The later game reaches the Hall Of Fame first (e.g. delayed event delivery)
            12.Times(() => later.Roll(10));
            12.Times(() => earlier.Roll(10));

            hallOfFame[0].PlayerName.Should().Be("earlier");
            hallOfFame[1].PlayerName.Should().Be("later");
        }

        [Test]
        public void ThreePerfectGamesFinished_SeeThem()
        {
            Config.ConnectionString = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var hallOfFame = new BowlingKata.HallOfFame.HallOfFame();

            
            var game = Game.NewGameWithPlayer("1");
            game.GameFinished += hallOfFame.GameFinishedHappened;
            12.Times(() => game.Roll(10));
            
            var game1 = Game.NewGameWithPlayer("2");
            game1.GameFinished += hallOfFame.GameFinishedHappened;
            12.Times(() => game1.Roll(10));
            
            var game2 = Game.NewGameWithPlayer("3");
            game2.GameFinished += hallOfFame.GameFinishedHappened;
            12.Times(() => game2.Roll(10));

            hallOfFame.Length.Should().Be(3);
            hallOfFame[0].Score.Should().Be(300);
            hallOfFame[1].Score.Should().Be(300);
            hallOfFame[2].Score.Should().Be(300);
        }


        [Test]
        public void FullHallOfFame_NewLowScoreGameFinishes_NoImpact()
        {
            Config.ConnectionString = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var hallOfFame = new BowlingKata.HallOfFame.HallOfFame();

            var game = Game.NewGameWithPlayer("1");
            game.GameFinished += hallOfFame.GameFinishedHappened;
            12.Times(() => game.Roll(10));
            var game1 = Game.NewGameWithPlayer("2");
            game1.GameFinished += hallOfFame.GameFinishedHappened;
            12.Times(() => game1.Roll(10));
            
            var game2 = Game.NewGameWithPlayer("3");
            game2.GameFinished += hallOfFame.GameFinishedHappened;
            12.Times(() => game2.Roll(10));

            hallOfFame.Length.Should().Be(3);
            var game3 = Game.NewGameWithPlayer("bad player :)");
            game3.GameFinished += hallOfFame.GameFinishedHappened;
            20.Times(() => game3.Roll(1));

            game3.IsFinished.Should().Be(true);
            hallOfFame.Length.Should().Be(3);
            hallOfFame[0].PlayerName.Should().Be("1");
            hallOfFame[1].PlayerName.Should().Be("2");
            hallOfFame[2].PlayerName.Should().Be("3");
        }

        [Test]
        public void ThreePerfectGamesFinishedOneBad_ContainsOnlyTop3()
        {
            Config.ConnectionString = System.Reflection.MethodBase.GetCurrentMethod().Name;

            var hallOfFame = new BowlingKata.HallOfFame.HallOfFame();

            
            var game4 = Game.NewGameWithPlayer("bad 1 :)");
            game4.GameFinished += hallOfFame.GameFinishedHappened;
            20.Times(() => game4.Roll(1));
            
            var game5 = Game.NewGameWithPlayer("bad 2 :)");
            game5.GameFinished += hallOfFame.GameFinishedHappened;
            20.Times(() => game5.Roll(1));
            
            var game6 = Game.NewGameWithPlayer("bad 3 :)");
            game6.GameFinished += hallOfFame.GameFinishedHappened;
            20.Times(() => game6.Roll(1));
            
            var game7 = Game.NewGameWithPlayer("bad 4 :)");
            game7.GameFinished += hallOfFame.GameFinishedHappened;
            20.Times(() => game7.Roll(1));

            
            // These top 3 should show up in the hall of fame
            var game = Game.NewGameWithPlayer("1");
            game.GameFinished += hallOfFame.GameFinishedHappened;
            12.Times(() => game.Roll(10));
            
            var game1 = Game.NewGameWithPlayer("2");
            game1.GameFinished += hallOfFame.GameFinishedHappened;
            12.Times(() => game1.Roll(10));
            
            var game2 = Game.NewGameWithPlayer("3");
            game2.GameFinished += hallOfFame.GameFinishedHappened;
            12.Times(() => game2.Roll(10));
            var game3 = Game.NewGameWithPlayer("4");
            game3.GameFinished += hallOfFame.GameFinishedHappened;
            12.Times(() => game3.Roll(10));

            hallOfFame[0].Score.Should().Be(300);
            hallOfFame[1].Score.Should().Be(300);
            hallOfFame[2].Score.Should().Be(300);
            hallOfFame[0].PlayerName.Should().Be("1");
            hallOfFame[1].PlayerName.Should().Be("2");
            hallOfFame[2].PlayerName.Should().Be("3");
            hallOfFame.Length.Should().Be(3);
        }

        [Test]
        public void TwoPlayers_OneHallOfFame()
        {
            Config.ConnectionString = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var hallOfFameBoundedContext = new BowlingKata.HallOfFame.HallOfFame();
            var game = Game.NewGameWithPlayer("Peter Any-Bowler-Name");
            var game2 = Game.NewGameWithPlayer("Sepp");
            game.GameFinished += hallOfFameBoundedContext.GameFinishedHappened;
            game2.GameFinished += hallOfFameBoundedContext.GameFinishedHappened;
            
           

            // Play
            12.Times(() => game.Roll(10));
            21.Times(() => game2.Roll(5));

            
            hallOfFameBoundedContext[0].PlayerName.Should().Be("Peter Any-Bowler-Name");
            hallOfFameBoundedContext[1].PlayerName.Should().Be("Sepp");
        }
    }
}