using System.CommandLine;
using System.CommandLine.Invocation;
using Microsoft.Extensions.DependencyInjection;
using WorktreeCommander.Cli.Commands;
using WorktreeCommander.Core.Configuration;
using WorktreeCommander.Core.Initialization;
using WorktreeCommander.Core.Paths;
using WorktreeCommander.Core.Storage;
using WorktreeCommander.Git;

namespace WorktreeCommander.Cli;

public static class CliApplication
{
    public static Task<int> RunAsync(
        string[] args,
        CancellationToken cancellationToken = default)
    {
        using var services = CreateServices();
        var rootCommand = CreateRootCommand(services);

        return rootCommand
            .Parse(args)
            .InvokeAsync(
                new InvocationConfiguration(),
                cancellationToken);
    }

    private static ServiceProvider CreateServices()
    {
        return new ServiceCollection()
            .AddSingleton<IAppPathResolver, AppPathResolver>()
            .AddSingleton<PathNormalizer>()
            .AddSingleton<JsonFileStore>()
            .AddSingleton<AppInitializer>()
            .AddSingleton<IGitClient, CliWrapGitClient>()
            .AddSingleton<IConfigService, ConfigService>()
            .BuildServiceProvider();
    }

    private static RootCommand CreateRootCommand(IServiceProvider services)
    {
        var rootCommand = new RootCommand("Manage Git worktrees, coding tasks, agent context, and Obsidian notes.");
        var defaultVersionOption = rootCommand.Options.OfType<VersionOption>().Single();
        rootCommand.Options.Remove(defaultVersionOption);
        rootCommand.Options.Add(new VersionOption("--version", "-v"));

        rootCommand.Subcommands.Add(InitCommand.Create(services));
        rootCommand.Subcommands.Add(DoctorCommand.Create(services));

        rootCommand.SetAction(_ =>
        {
            Spectre.Console.AnsiConsole.MarkupLine("[bold]Worktree Commander[/]");
            Spectre.Console.AnsiConsole.MarkupLine("Run [green]wtc --help[/] to see available commands.");
        });

        return rootCommand;
    }
}
