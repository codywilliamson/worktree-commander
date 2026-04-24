using WorktreeCommander.Core.Configuration;
using WorktreeCommander.Core.Paths;
using WorktreeCommander.Core.Registry;
using WorktreeCommander.Core.Storage;

namespace WorktreeCommander.Core.Initialization;

public sealed class AppInitializer(
    IAppPathResolver appPathResolver,
    PathNormalizer pathNormalizer,
    IConfigService configService,
    JsonFileStore jsonFileStore)
{
    public async Task<InitResult> InitializeAsync(InitOptions options, CancellationToken cancellationToken = default)
    {
        var paths = appPathResolver.Resolve();
        var configExisted = configService.Exists();
        var registryExisted = File.Exists(paths.RegistryFilePath);

        if (!configExisted || options.Force)
        {
            var config = new AppConfig
            {
                ObsidianVaultPath = pathNormalizer.NormalizeOptional(options.ObsidianVaultPath),
                DefaultRepoRoots = NormalizeRepoRoots(options.DefaultRepoRoot),
                DefaultWorktreeRoot = pathNormalizer.NormalizeOptional(options.DefaultWorktreeRoot)
            };

            await configService.SaveAsync(config, cancellationToken);
        }

        if (!registryExisted || options.Force)
        {
            await jsonFileStore.SaveAsync(paths.RegistryFilePath, new WorktreeRegistry(), cancellationToken);
        }

        return new InitResult(
            paths,
            ConfigCreated: !configExisted,
            ConfigOverwritten: configExisted && options.Force,
            RegistryCreated: !registryExisted,
            RegistryOverwritten: registryExisted && options.Force);
    }

    private List<string> NormalizeRepoRoots(string? repoRoot)
    {
        var normalized = pathNormalizer.NormalizeOptional(repoRoot);
        return normalized is null ? [] : [normalized];
    }
}

public sealed record InitOptions(
    string? ObsidianVaultPath,
    string? DefaultRepoRoot,
    string? DefaultWorktreeRoot,
    bool Force);

public sealed record InitResult(
    AppPaths Paths,
    bool ConfigCreated,
    bool ConfigOverwritten,
    bool RegistryCreated,
    bool RegistryOverwritten);
