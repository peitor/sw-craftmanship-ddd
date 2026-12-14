using System;
using System.Collections.Generic;

namespace BowlingKata.PlayingAGame
{
    public class Game
    {
        public const string DefaultAnonymousPlayername = "(default anonymous playername)";
        private const int LastFrame = 10;

        private string PlayerName { get; set; } = "(default Playername)";
        private TimeProvider TimeProvider { get; set; } = TimeProvider.System;

        private readonly List<int> rolls = new List<int>();
        private int currentFrame = 1;
        private int rollsInCurrentFrame;

        public Action<RollEventData> RollHappened { get; set; }
        public Action<GameFinishedData> GameFinished { get; set; }

        public bool IsFinished { get; private set; }

        private Game()
        {
        }

        public static Game NewGameWithAnonymousPlayer()
        {
            return NewGameWithPlayer(DefaultAnonymousPlayername);
        }

        public static Game NewGameWithPlayer(string playerName)
        {
            return NewGameWithPlayer(playerName, TimeProvider.System);
        }

        public static Game NewGameWithPlayer(string playerName, TimeProvider timeProvider)
        {
            var newGameWithPlayer = new Game {PlayerName = playerName, TimeProvider = timeProvider};
            return newGameWithPlayer;
        }

        public void Roll(int pins)
        {
            TryRaiseRollHappenedEvent(pins);

            if (IsFinished)
            {
                return;
            }

            rolls.Add(pins);
            AdvanceFrame();

            if (IsFinished)
            {
                RaiseGameFinishedEvent();
            }
        }

        private void AdvanceFrame()
        {
            rollsInCurrentFrame++;

            if (currentFrame < LastFrame)
            {
                if (IsStrikeAt(rolls.Count - 1) && rollsInCurrentFrame == 1 || rollsInCurrentFrame == 2)
                {
                    currentFrame++;
                    rollsInCurrentFrame = 0;
                }

                return;
            }

            IsFinished = rollsInCurrentFrame == 3 || rollsInCurrentFrame == 2 && !TenthFrameHasBonusRoll();
        }

        private bool TenthFrameHasBonusRoll()
        {
            var firstRollOfTenthFrame = rolls.Count - rollsInCurrentFrame;
            return IsStrikeAt(firstRollOfTenthFrame) || IsSpareAt(firstRollOfTenthFrame);
        }

        private int TotalScore()
        {
            var score = 0;
            var rollIndex = 0;

            for (var frame = 1; frame <= LastFrame; frame++)
            {
                if (IsStrikeAt(rollIndex))
                {
                    score += 10 + rolls[rollIndex + 1] + rolls[rollIndex + 2];
                    rollIndex++;
                }
                else if (IsSpareAt(rollIndex))
                {
                    score += 10 + rolls[rollIndex + 2];
                    rollIndex += 2;
                }
                else
                {
                    score += rolls[rollIndex] + rolls[rollIndex + 1];
                    rollIndex += 2;
                }
            }

            return score;
        }

        private bool IsStrikeAt(int rollIndex)
        {
            return rolls[rollIndex] == 10;
        }

        private bool IsSpareAt(int rollIndex)
        {
            return rolls[rollIndex] + rolls[rollIndex + 1] == 10;
        }

        private void TryRaiseRollHappenedEvent(int pins)
        {
            RollHappened?.Invoke(new RollEventData(this.PlayerName, pins));
        }

        private void RaiseGameFinishedEvent()
        {
            GameFinished?.Invoke(new GameFinishedData
            {
                TotalScore = TotalScore(),
                PlayerName = PlayerName,
                FinishedAt = TimeProvider.GetUtcNow(),
            });
        }
    }

    public class RollEventData
    {
        public int Pins { get; }

        public string PlayerName { get; private set; }

        public RollEventData(string playerName, int pins)
        {
            this.PlayerName = playerName;
            this.Pins = pins;
        }
    }
}
