using WorktreeCommander.Core.Configuration;
using WorktreeCommander.Core.Paths;
using WorktreeCommander.Core.Storage;

namespace WorktreeCommander.Core.Tests;

public sealed class ConfigServiceTests
{
    [Fact]
    public void Exists_returns_false_when_config_is_missing()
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
    public async Task LoadAsync_returns_null_when_config_is_missing()
    {
        var tempDirectory = CreateTempDirectory();
        try
        {
            var service = CreateService(tempDirectory);

            var config = await service.LoadAsync();

            Assert.Null(config);
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public async Task SaveAsync_creates_config_file_when_missing()
    {
        var tempDirectory = CreateTempDirectory();
        try
        {
            var paths = CreatePaths(tempDirectory);
            var service = CreateService(paths);

            await service.SaveAsync(new AppConfig
            {
                ObsidianVaultPath = Path.Combine(tempDirectory, "vault")
            });

            Assert.True(File.Exists(paths.ConfigFilePath));
            Assert.True(service.Exists());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public async Task LoadAsync_returns_saved_config()
    {
        var tempDirectory = CreateTempDirectory();
        try
        {
            var service = CreateService(tempDirectory);
            var savedConfig = new AppConfig
            {
                ObsidianVaultPath = Path.Combine(tempDirectory, "vault"),
                DefaultRepoRoots = [Path.Combine(tempDirectory, "repos")],
                DefaultWorktreeRoot = Path.Combine(tempDirectory, "worktrees")
            };

            await service.SaveAsync(savedConfig);

            var loadedConfig = await service.LoadAsync();

            Assert.NotNull(loadedConfig);
            Assert.Equal(savedConfig.ObsidianVaultPath, loadedConfig.ObsidianVaultPath);
            Assert.Equal(savedConfig.DefaultRepoRoots, loadedConfig.DefaultRepoRoots);
            Assert.Equal(savedConfig.DefaultWorktreeRoot, loadedConfig.DefaultWorktreeRoot);
            Assert.Equal(savedConfig.AgentContextFileName, loadedConfig.AgentContextFileName);
            Assert.Equal(savedConfig.DailyNoteFolder, loadedConfig.DailyNoteFolder);
            Assert.Equal(savedConfig.DailyNoteFormat, loadedConfig.DailyNoteFormat);
            Assert.Equal(savedConfig.BranchPrefix, loadedConfig.BranchPrefix);
            Assert.Equal(savedConfig.WorktreePrefix, loadedConfig.WorktreePrefix);
            Assert.Equal(savedConfig.StaleAfterDays, loadedConfig.StaleAfterDays);
            Assert.Equal(savedConfig.PreferredEditor, loadedConfig.PreferredEditor);
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    private static ConfigService CreateService(string tempDirectory)
    {
        return CreateService(CreatePaths(tempDirectory));
    }

    private static ConfigService CreateService(AppPaths paths)
    {
        return new ConfigService(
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
