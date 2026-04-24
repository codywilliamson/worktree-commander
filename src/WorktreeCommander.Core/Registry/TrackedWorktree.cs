namespace WorktreeCommander.Core.Registry;

public sealed record TrackedWorktree
{
    public required string Path { get; init; }

    public required string RepoPath { get; init; }

    public string? TaskId { get; init; }

    public string? BranchName { get; init; }

    public TrackedWorktreeStatus Status { get; init; } = TrackedWorktreeStatus.Active;

    public DateTimeOffset LastTouchedAt { get; init; }
}
