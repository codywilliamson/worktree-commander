using WorktreeCommander.Core.Paths;
using WorktreeCommander.Core.Storage;

namespace WorktreeCommander.Core.Registry;

public sealed class RegistryService : IRegistryService
{
    private readonly AppPaths _paths;
    private readonly JsonFileStore _jsonFileStore;

    public RegistryService(
        IAppPathResolver appPathResolver,
        JsonFileStore jsonFileStore)
    {
        _paths = appPathResolver.Resolve();
        _jsonFileStore = jsonFileStore;
    }

    public bool Exists()
    {
        return File.Exists(_paths.RegistryFilePath);
    }

    public Task<WorktreeRegistry?> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!Exists())
        {
            return Task.FromResult<WorktreeRegistry?>(null);
        }

        return _jsonFileStore.LoadAsync<WorktreeRegistry>(
            _paths.RegistryFilePath,
            cancellationToken);
    }

    public Task SaveAsync(WorktreeRegistry registry, CancellationToken cancellationToken = default)
    {
        return _jsonFileStore.SaveAsync(
            _paths.RegistryFilePath,
            registry,
            cancellationToken);
    }
}
