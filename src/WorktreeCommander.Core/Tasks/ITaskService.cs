using WorktreeCommander.Core.Registry;

namespace WorktreeCommander.Core.Tasks;

public interface ITaskService
{
    Task<TrackedTask> AddAsync(AddTaskRequest request, CancellationToken cancellationToken = default);
}
