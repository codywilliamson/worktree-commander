using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using WorktreeCommander.Core.Configuration;
using WorktreeCommander.Core.Paths;
using WorktreeCommander.Core.Registry;
using WorktreeCommander.Git;

namespace WorktreeCommander.Cli.Commands;

public static class DoctorCommand
{
    public static Command Create(IServiceProvider services)
    {
        var command = new Command("doctor", "Check whether Worktree Commander is ready to run.");

        command.SetAction(async (_, cancellationToken) =>
        {
            var appPathResolver = services.GetRequiredService<IAppPathResolver>();
            var gitClient = services.GetRequiredService<IGitClient>();
            var configService = services.GetRequiredService<IConfigService>();
            var registryService = services.GetRequiredService<IRegistryService>();

            var paths = appPathResolver.Resolve();
            var gitAvailability = await gitClient.CheckAvailabilityAsync(cancellationToken);
            var configExists = configService.Exists();
            var registryExists = registryService.Exists();

            var table = new Table()
                .RoundedBorder()
                .AddColumn("Check")
                .AddColumn("Status")
                .AddColumn("Details");

            AddRow(table, "Git", gitAvailability.IsInstalled, gitAvailability.Version ?? gitAvailability.ErrorMessage ?? "Git not found.");
            AddRow(table, "Config", configExists, configExists ? paths.ConfigFilePath : $"Missing: {paths.ConfigFilePath}");
            AddRow(table, "Registry", registryExists, registryExists ? paths.RegistryFilePath : $"Missing: {paths.RegistryFilePath}");

            AnsiConsole.Write(table);

            if (!configExists || !registryExists)
            {
                AnsiConsole.MarkupLine("Run [green]wtc init[/] to create missing files.");
            }

            return gitAvailability.IsInstalled && configExists && registryExists ? 0 : 1;
        });

        return command;
    }

    private static void AddRow(Table table, string name, bool success, string details)
    {
        table.AddRow(name, success ? "[green]OK[/]" : "[red]Issue[/]", Markup.Escape(details));
    }
}
