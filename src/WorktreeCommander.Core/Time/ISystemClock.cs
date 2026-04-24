namespace WorktreeCommander.Core.Time;

public interface ISystemClock
{
    DateTimeOffset UtcNow { get; }
}
