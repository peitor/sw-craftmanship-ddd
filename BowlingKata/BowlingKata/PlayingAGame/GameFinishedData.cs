using System;

namespace BowlingKata.PlayingAGame
{
    public class GameFinishedData
    {
        public int TotalScore { get; set; }
        public string PlayerName { get; set; }
        public DateTimeOffset FinishedAt { get; set; }
    }
}