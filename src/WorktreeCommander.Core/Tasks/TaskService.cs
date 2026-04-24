using WorktreeCommander.Core.Registry;
using WorktreeCommander.Core.Time;

namespace WorktreeCommander.Core.Tasks;

public sealed class TaskService(
    IRegistryService registryService,
    ITaskIdGenerator taskIdGenerator,
    ISystemClock systemClock)
    : ITaskService
{
    public async Task<TrackedTask> AddAsync(AddTaskRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("Task title must not be empty.", nameof(request));
        }

        var registry = await registryService.LoadAsync(cancellationToken) ?? new WorktreeRegistry();
        var existingIds = registry.Tasks
            .Select(task => task.Id)
            .ToHashSet(StringComparer.Ordinal);
        var now = systemClock.UtcNow;

        var task = new TrackedTask
        {
            Id = taskIdGenerator.Generate(existingIds),
            Title = request.Title.Trim(),
            Status = TrackedTaskStatus.Inbox,
            CreatedAt = now,
            UpdatedAt = now,
            RepoPath = NormalizeOptional(request.RepoPath),
            WorktreePath = NormalizeOptional(request.WorktreePath),
            BranchName = NormalizeOptional(request.BranchName),
            Notes = NormalizeOptional(request.Notes)
        };

        registry.Tasks.Add(task);
        await registryService.SaveAsync(registry, cancellationToken);

        return task;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
