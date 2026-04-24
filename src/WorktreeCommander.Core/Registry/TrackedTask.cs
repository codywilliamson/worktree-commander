namespace WorktreeCommander.Core.Registry;

public sealed record TrackedTask
{
    public required string Id { get; init; }

    public required string Title { get; init; }

    public TrackedTaskStatus Status { get; init; } = TrackedTaskStatus.Inbox;

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset UpdatedAt { get; init; }

    public string? RepoPath { get; init; }

    public string? WorktreePath { get; init; }

    public string? BranchName { get; init; }

    public string? Notes { get; init; }
}
