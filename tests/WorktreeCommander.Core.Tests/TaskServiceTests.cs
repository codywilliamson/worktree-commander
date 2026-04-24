using WorktreeCommander.Core.Registry;
using WorktreeCommander.Core.Tasks;
using WorktreeCommander.Core.Time;

namespace WorktreeCommander.Core.Tests;

public sealed class TaskServiceTests
{
    [Fact]
    public async Task AddAsync_creates_inbox_task_and_saves_registry()
    {
        var now = DateTimeOffset.Parse("2026-04-24T12:00:00+00:00");
        var registryService = new FakeRegistryService();
        var taskService = new TaskService(
            registryService,
            new FixedTaskIdGenerator("wtc_a1b2c3"),
            new FixedSystemClock(now));

        var task = await taskService.AddAsync(new AddTaskRequest(
            "  Add task service  ",
            RepoPath: "  C:/repo  ",
            WorktreePath: "  C:/worktree  ",
            BranchName: "  task/add-service  ",
            Notes: "  Some notes  "));

        Assert.Equal("wtc_a1b2c3", task.Id);
        Assert.Equal("Add task service", task.Title);
        Assert.Equal(TrackedTaskStatus.Inbox, task.Status);
        Assert.Equal(now, task.CreatedAt);
        Assert.Equal(now, task.UpdatedAt);
        Assert.Equal("C:/repo", task.RepoPath);
        Assert.Equal("C:/worktree", task.WorktreePath);
        Assert.Equal("task/add-service", task.BranchName);
        Assert.Equal("Some notes", task.Notes);

        Assert.NotNull(registryService.SavedRegistry);
        Assert.Same(task, Assert.Single(registryService.SavedRegistry.Tasks));
    }

    [Fact]
    public async Task AddAsync_appends_to_existing_registry()
    {
        var existingTask = new TrackedTask
        {
            Id = "wtc_a1b2c3",
            Title = "Existing task",
            Status = TrackedTaskStatus.Active,
            CreatedAt = DateTimeOffset.Parse("2026-04-23T12:00:00+00:00"),
            UpdatedAt = DateTimeOffset.Parse("2026-04-23T12:00:00+00:00")
        };
        var registry = new WorktreeRegistry
        {
            Tasks = [existingTask]
        };
        var registryService = new FakeRegistryService(registry);
        var taskService = new TaskService(
            registryService,
            new FixedTaskIdGenerator("wtc_d4e5f6"),
            new FixedSystemClock(DateTimeOffset.Parse("2026-04-24T12:00:00+00:00")));

        var task = await taskService.AddAsync(new AddTaskRequest("New task"));

        Assert.Equal("wtc_d4e5f6", task.Id);
        Assert.NotNull(registryService.SavedRegistry);
        Assert.Equal(2, registryService.SavedRegistry.Tasks.Count);
        Assert.Same(existingTask, registryService.SavedRegistry.Tasks[0]);
        Assert.Same(task, registryService.SavedRegistry.Tasks[1]);
    }

    [Fact]
    public async Task AddAsync_passes_existing_ids_to_generator()
    {
        var registry = new WorktreeRegistry
        {
            Tasks =
            [
                new TrackedTask
                {
                    Id = "wtc_a1b2c3",
                    Title = "Existing task",
                    CreatedAt = DateTimeOffset.Parse("2026-04-23T12:00:00+00:00"),
                    UpdatedAt = DateTimeOffset.Parse("2026-04-23T12:00:00+00:00")
                }
            ]
        };
        var generator = new CapturingTaskIdGenerator("wtc_d4e5f6");
        var taskService = new TaskService(
            new FakeRegistryService(registry),
            generator,
            new FixedSystemClock(DateTimeOffset.Parse("2026-04-24T12:00:00+00:00")));

        await taskService.AddAsync(new AddTaskRequest("New task"));

        Assert.NotNull(generator.ExistingIds);
        Assert.Contains("wtc_a1b2c3", generator.ExistingIds);
    }

    [Fact]
    public async Task AddAsync_converts_blank_optional_values_to_null()
    {
        var taskService = new TaskService(
            new FakeRegistryService(),
            new FixedTaskIdGenerator("wtc_a1b2c3"),
            new FixedSystemClock(DateTimeOffset.Parse("2026-04-24T12:00:00+00:00")));

        var task = await taskService.AddAsync(new AddTaskRequest(
            "New task",
            RepoPath: " ",
            WorktreePath: "",
            BranchName: null,
            Notes: "\t"));

        Assert.Null(task.RepoPath);
        Assert.Null(task.WorktreePath);
        Assert.Null(task.BranchName);
        Assert.Null(task.Notes);
    }

    [Fact]
    public async Task AddAsync_throws_when_title_is_blank()
    {
        var taskService = new TaskService(
            new FakeRegistryService(),
            new FixedTaskIdGenerator("wtc_a1b2c3"),
            new FixedSystemClock(DateTimeOffset.Parse("2026-04-24T12:00:00+00:00")));

        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => taskService.AddAsync(new AddTaskRequest(" ")));

        Assert.Equal("request", exception.ParamName);
    }

    private sealed class FakeRegistryService(WorktreeRegistry? registry = null) : IRegistryService
    {
        public WorktreeRegistry? SavedRegistry { get; private set; }

        public bool Exists()
        {
            return registry is not null;
        }

        public Task<WorktreeRegistry?> LoadAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(registry);
        }

        public Task SaveAsync(WorktreeRegistry savedRegistry, CancellationToken cancellationToken = default)
        {
            SavedRegistry = savedRegistry;
            registry = savedRegistry;
            return Task.CompletedTask;
        }
    }

    private sealed class FixedTaskIdGenerator(string id) : ITaskIdGenerator
    {
        public string Generate(IReadOnlySet<string> existingIds)
        {
            return id;
        }
    }

    private sealed class CapturingTaskIdGenerator(string id) : ITaskIdGenerator
    {
        public IReadOnlySet<string>? ExistingIds { get; private set; }

        public string Generate(IReadOnlySet<string> existingIds)
        {
            ExistingIds = existingIds;
            return id;
        }
    }

    private sealed class FixedSystemClock(DateTimeOffset utcNow) : ISystemClock
    {
        public DateTimeOffset UtcNow { get; } = utcNow;
    }
}
