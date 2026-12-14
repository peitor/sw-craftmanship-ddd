using System;

namespace BowlingKata.Test
{
    /// <summary>
    /// A clock that always returns the same time. Makes time visible and controllable in tests.
    /// </summary>
    public class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset now;

        public FixedTimeProvider(DateTimeOffset now)
        {
            this.now = now;
        }

        public override DateTimeOffset GetUtcNow() => now;
    }
}
