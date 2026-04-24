using WorktreeCommander.Core.Paths;
using WorktreeCommander.Core.Registry;
using WorktreeCommander.Core.Storage;

namespace WorktreeCommander.Core.Tests;

public sealed class RegistryServiceTests
{
    [Fact]
    public void Exists_returns_false_when_registry_is_missing()
    {
        var tempDirectory = CreateTempDirectory();
        try
        {
            var service = CreateService(tempDirectory);

            Assert.False(service.Exists());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public async Task LoadAsync_returns_null_when_registry_is_missing()
    {
        var tempDirectory = CreateTempDirectory();
        try
        {
            var service = CreateService(tempDirectory);

            var registry = await service.LoadAsync();

            Assert.Null(registry);
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public async Task SaveAsync_creates_registry_file_when_missing()
    {
        var tempDirectory = CreateTempDirectory();
        try
        {
            var paths = CreatePaths(tempDirectory);
            var service = CreateService(paths);

            await service.SaveAsync(new WorktreeRegistry());

            Assert.True(File.Exists(paths.RegistryFilePath));
            Assert.True(service.Exists());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public async Task LoadAsync_returns_saved_registry()
    {
        var tempDirectory = CreateTempDirectory();
        try
        {
            var service = CreateService(tempDirectory);
            var now = DateTimeOffset.Parse("2026-04-24T12:00:00+00:00");
            var savedRegistry = new WorktreeRegistry
            {
                Tasks =
                [
                    new TrackedTask
                    {
                        Id = "wtc_a1b2c3",
                        Title = "Add registry service",
                        Status = TrackedTaskStatus.Active,
                        CreatedAt = now,
                        UpdatedAt = now,
                        RepoPath = Path.Combine(tempDirectory, "repo"),
                        WorktreePath = Path.Combine(tempDirectory, "worktree"),
                        BranchName = "task/registry-service",
                        Notes = "Round-trip test"
                    }
                ],
                Worktrees =
                [
                    new TrackedWorktree
                    {
                        Path = Path.Combine(tempDirectory, "worktree"),
                        RepoPath = Path.Combine(tempDirectory, "repo"),
                        TaskId = "wtc_a1b2c3",
                        BranchName = "task/registry-service",
                        Status = TrackedWorktreeStatus.Active,
                        LastTouchedAt = now
                    }
                ]
            };

            await service.SaveAsync(savedRegistry);

            var loadedRegistry = await service.LoadAsync();

            Assert.NotNull(loadedRegistry);
            Assert.Equal(savedRegistry.SchemaVersion, loadedRegistry.SchemaVersion);

            var loadedTask = Assert.Single(loadedRegistry.Tasks);
            var savedTask = Assert.Single(savedRegistry.Tasks);
            Assert.Equal(savedTask.Id, loadedTask.Id);
            Assert.Equal(savedTask.Title, loadedTask.Title);
            Assert.Equal(savedTask.Status, loadedTask.Status);
            Assert.Equal(savedTask.CreatedAt, loadedTask.CreatedAt);
            Assert.Equal(savedTask.UpdatedAt, loadedTask.UpdatedAt);
            Assert.Equal(savedTask.RepoPath, loadedTask.RepoPath);
            Assert.Equal(savedTask.WorktreePath, loadedTask.WorktreePath);
            Assert.Equal(savedTask.BranchName, loadedTask.BranchName);
            Assert.Equal(savedTask.Notes, loadedTask.Notes);

            var loadedWorktree = Assert.Single(loadedRegistry.Worktrees);
            var savedWorktree = Assert.Single(savedRegistry.Worktrees);
            Assert.Equal(savedWorktree.Path, loadedWorktree.Path);
            Assert.Equal(savedWorktree.RepoPath, loadedWorktree.RepoPath);
            Assert.Equal(savedWorktree.TaskId, loadedWorktree.TaskId);
            Assert.Equal(savedWorktree.BranchName, loadedWorktree.BranchName);
            Assert.Equal(savedWorktree.Status, loadedWorktree.Status);
            Assert.Equal(savedWorktree.LastTouchedAt, loadedWorktree.LastTouchedAt);
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    private static RegistryService CreateService(string tempDirectory)
    {
        return CreateService(CreatePaths(tempDirectory));
    }

    private static RegistryService CreateService(AppPaths paths)
    {
        return new RegistryService(
            new FixedAppPathResolver(paths),
            new JsonFileStore());
    }

    private static AppPaths CreatePaths(string tempDirectory)
    {
        return new AppPaths(
            Path.Combine(tempDirectory, "config", "config.json"),
            Path.Combine(tempDirectory, "state", "registry.json"));
    }

    private static string CreateTempDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "wtc-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private sealed class FixedAppPathResolver(AppPaths paths) : IAppPathResolver
    {
        public AppPaths Resolve()
        {
            return paths;
        }
    }
}
