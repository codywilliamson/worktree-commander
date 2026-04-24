namespace WorktreeCommander.Core.Configuration;

public interface IConfigService
{
    Task<AppConfig?> LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(AppConfig config, CancellationToken cancellationToken = default);
    bool Exists();
}
