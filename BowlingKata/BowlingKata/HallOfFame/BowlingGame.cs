using System;
using Commons;

namespace BowlingKata.HallOfFame
{
    public class BowlingGame : DatabaseMetadata
    {
        public string PlayerName { get; }

        public int Score { get; }

        public DateTimeOffset Date { get; }

        public BowlingGame(int score, string playerName, DateTimeOffset date)
        {
            PlayerName = playerName;
            Score = score;
            Date = date;
        }
    }
}
