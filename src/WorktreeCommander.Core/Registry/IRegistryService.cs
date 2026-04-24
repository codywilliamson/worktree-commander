namespace WorktreeCommander.Core.Registry;

public interface IRegistryService
{
    bool Exists();

    Task<WorktreeRegistry?> LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(WorktreeRegistry registry, CancellationToken cancellationToken = default);
}
