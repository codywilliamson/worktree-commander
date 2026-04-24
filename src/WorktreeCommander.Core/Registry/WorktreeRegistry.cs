namespace WorktreeCommander.Core.Registry;

public sealed record WorktreeRegistry
{
    public int SchemaVersion { get; init; } = 1;

    public List<TrackedTask> Tasks { get; init; } = [];

    public List<TrackedWorktree> Worktrees { get; init; } = [];
}
