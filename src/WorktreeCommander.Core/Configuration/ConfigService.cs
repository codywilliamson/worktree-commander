using WorktreeCommander.Core.Paths;
using WorktreeCommander.Core.Storage;

namespace WorktreeCommander.Core.Configuration;

public sealed class ConfigService : IConfigService
{
    private readonly AppPaths _paths;
    private readonly JsonFileStore _jsonFileStore;

    public ConfigService(
        IAppPathResolver appPathResolver,
        JsonFileStore jsonFileStore)
    {
        _paths = appPathResolver.Resolve();
        _jsonFileStore = jsonFileStore;
    }

    public bool Exists()
    {
        return File.Exists(_paths.ConfigFilePath);
    }

    public Task<AppConfig?> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!Exists())
        {
            return Task.FromResult<AppConfig?>(null);
        }

        return _jsonFileStore.LoadAsync<AppConfig>(
            _paths.ConfigFilePath,
            cancellationToken);
    }

    public Task SaveAsync(AppConfig config, CancellationToken cancellationToken = default)
    {
        return _jsonFileStore.SaveAsync(
            _paths.ConfigFilePath,
            config,
            cancellationToken);
    }
}
