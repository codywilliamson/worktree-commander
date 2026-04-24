using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace WorktreeCommander.Git;

public static class GitServiceCollectionExtensions
{
    public static IServiceCollection AddWorktreeCommanderGit(this IServiceCollection services)
    {
        services.TryAddSingleton<IGitClient, CliWrapGitClient>();

        return services;
    }
}
