using System.Text.Json;
using WorktreeCommander.Core.Configuration;
using WorktreeCommander.Core.Initialization;
using WorktreeCommander.Core.Paths;
using WorktreeCommander.Core.Registry;
using WorktreeCommander.Core.Storage;

namespace WorktreeCommander.Core.Tests;

public sealed class AppInitializerTests
{
    [Fact]
    public async Task InitializeAsync_creates_config_and_registry_when_missing()
    {
        var tempDirectory = CreateTempDirectory();
        try
        {
            var paths = new AppPaths(
                Path.Combine(tempDirectory, "config", "config.json"),
                Path.Combine(tempDirectory, "state", "registry.json"));
            var initializer = CreateInitializer(paths, tempDirectory);

            var result = await initializer.InitializeAsync(
                new InitOptions("~/vault", "~/repos", "~/worktrees", Force: false));

            Assert.True(result.ConfigCreated);
            Assert.True(result.RegistryCreated);
            Assert.False(result.ConfigOverwritten);
            Assert.False(result.RegistryOverwritten);
            Assert.True(File.Exists(paths.ConfigFilePath));
            Assert.True(File.Exists(paths.RegistryFilePath));

            using var config = JsonDocument.Parse(await File.ReadAllTextAsync(paths.ConfigFilePath));
            var configRoot = config.RootElement;
            Assert.Equal(Path.GetFullPath(Path.Combine(tempDirectory, "vault")), configRoot.GetProperty("obsidianVaultPath").GetString());
            Assert.Equal(Path.GetFullPath(Path.Combine(tempDirectory, "repos")), configRoot.GetProperty("defaultRepoRoots")[0].GetString());
            Assert.Equal(Path.GetFullPath(Path.Combine(tempDirectory, "worktrees")), configRoot.GetProperty("defaultWorktreeRoot").GetString());
            Assert.Equal("AGENT_CONTEXT.md", configRoot.GetProperty("agentContextFileName").GetString());

            using var registry = JsonDocument.Parse(await File.ReadAllTextAsync(paths.RegistryFilePath));
            var registryRoot = registry.RootElement;
            Assert.Equal(1, registryRoot.GetProperty("schemaVersion").GetInt32());
            Assert.Equal(0, registryRoot.GetProperty("tasks").GetArrayLength());
            Assert.Equal(0, registryRoot.GetProperty("worktrees").GetArrayLength());
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Fact]
    public async Task InitializeAsync_keeps_existing_files_without_force()
    {
        var tempDirectory = CreateTempDirectory();
        try
        {
            var paths = new AppPaths(
                Path.Combine(tempDirectory, "config.json"),
                Path.Combine(tempDirectory, "registry.json"));
            await File.WriteAllTextAsync(paths.ConfigFilePath, "existing config");
            await File.WriteAllTextAsync(paths.RegistryFilePath, "existing registry");
            var initializer = CreateInitializer(paths, tempDirectory);

            var result = await initializer.InitializeAsync(
                new InitOptions("~/vault", "~/repos", "~/worktrees", Force: false));

            Assert.False(result.ConfigCreated);
            Assert.False(result.RegistryCreated);
            Assert.False(result.ConfigOverwritten);
            Assert.False(result.RegistryOverwritten);
            Assert.Equal("existing config", await File.ReadAllTextAsync(paths.ConfigFilePath));
            Assert.Equal("existing registry", await File.ReadAllTextAsync(paths.RegistryFilePath));
        }
        finally
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    private static AppInitializer CreateInitializer(AppPaths paths, string homeDirectory)
    {
        return new AppInitializer(
            new FixedAppPathResolver(paths),
            new PathNormalizer(homeDirectory),
            new ConfigService(new FixedAppPathResolver(paths), new JsonFileStore()),
            new RegistryService(new FixedAppPathResolver(paths), new JsonFileStore()));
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
