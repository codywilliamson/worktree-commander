namespace WorktreeCommander.Core.Tasks;

public sealed record AddTaskRequest(
    string Title,
    string? RepoPath = null,
    string? WorktreePath = null,
    string? BranchName = null,
    string? Notes = null);
