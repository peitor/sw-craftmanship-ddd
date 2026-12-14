using System;
using Commons;
using AwesomeAssertions;
using NUnit.Framework;

namespace BowlingKata.Test
{
    public class BowlingAlley_PlayGames
    {
        [Test]
        public void WhilePlaying_ScoreboardShowsScore_HallOfFameStillEmpty()
        {
            Config.ConnectionString = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var alley = new BowlingAlley();
            var game = alley.StartGame("Peter");

            game.Roll(10);
            game.Roll(4);
            game.Roll(5);

            alley.Scoreboard["Peter"].CurrentScore().Should().Be(28);
            alley.HallOfFame.Length.Should().Be(0);
        }

        [Test]
        public void PerfectGame_ShowsUpOnScoreboardAndInHallOfFame()
        {
            Config.ConnectionString = System.Reflection.MethodBase.GetCurrentMethod().Name;
            var finishTime = new DateTimeOffset(2026, 12, 14, 20, 15, 0, TimeSpan.Zero);
            var alley = new BowlingAlley(new FixedTimeProvider(finishTime));
            var game = alley.StartGame("Peter");

            12.Times(() => game.Roll(10));

            alley.Scoreboard["Peter"].CurrentScore().Should().Be(300);
            alley.HallOfFame[0].PlayerName.Should().Be("Peter");
            alley.HallOfFame[0].Score.Should().Be(300);
            alley.HallOfFame[0].Date.Should().Be(finishTime);
        }
    }
}
