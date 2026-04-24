using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WorktreeCommander.Core.Configuration;
using WorktreeCommander.Core.Initialization;
using WorktreeCommander.Core.Paths;
using WorktreeCommander.Core.Registry;
using WorktreeCommander.Core.Storage;
using WorktreeCommander.Core.Tasks;
using WorktreeCommander.Core.Time;

namespace WorktreeCommander.Core;

public static class CoreServiceCollectionExtensions
{
    public static IServiceCollection AddWorktreeCommanderCore(this IServiceCollection services)
    {
        services.TryAddSingleton<IAppPathResolver, AppPathResolver>();
        services.TryAddSingleton<PathNormalizer>();
        services.TryAddSingleton<JsonFileStore>();
        services.TryAddSingleton<IConfigService, ConfigService>();
        services.TryAddSingleton<IRegistryService, RegistryService>();
        services.TryAddSingleton<ITaskIdGenerator, TaskIdGenerator>();
        services.TryAddSingleton<ITaskService, TaskService>();
        services.TryAddSingleton<ISystemClock, SystemClock>();
        services.TryAddSingleton<AppInitializer>();

        return services;
    }
}
