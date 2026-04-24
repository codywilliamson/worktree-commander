using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using System.CommandLine;
using WorktreeCommander.Core.Initialization;

namespace WorktreeCommander.Cli.Commands;

public static class InitCommand
{
    public static Command Create(IServiceProvider services)
    {
        var command = new Command("init", "Create Worktree Commander config and registry files.");
        var obsidianVaultOption = new Option<string?>("--obsidian-vault")
        {
            Description = "Path to your Obsidian vault."
        };
        var repoRootOption = new Option<string?>("--repo-root")
        {
            Description = "Default root folder containing repositories."
        };
        var worktreeRootOption = new Option<string?>("--worktree-root")
        {
            Description = "Default root folder for Git worktrees."
        };
        var forceOption = new Option<bool>("--force")
        {
            Description = "Overwrite existing config and registry files."
        };
        var noPromptOption = new Option<bool>("--no-prompt")
        {
            Description = "Use provided options and skip interactive prompts."
        };

        command.Options.Add(obsidianVaultOption);
        command.Options.Add(repoRootOption);
        command.Options.Add(worktreeRootOption);
        command.Options.Add(forceOption);
        command.Options.Add(noPromptOption);

        command.SetAction(async (parseResult, cancellationToken) =>
        {
            var obsidianVaultPath = parseResult.GetValue(obsidianVaultOption);
            var repoRoot = parseResult.GetValue(repoRootOption);
            var worktreeRoot = parseResult.GetValue(worktreeRootOption);
            var force = parseResult.GetValue(forceOption);
            var noPrompt = parseResult.GetValue(noPromptOption);

            if (!noPrompt)
            {
                obsidianVaultPath ??= PromptOptionalPath("Obsidian vault path");
                repoRoot ??= PromptOptionalPath("Default repo root");
                worktreeRoot ??= PromptOptionalPath("Default worktree root");
            }

            var initializer = services.GetRequiredService<AppInitializer>();
            var result = await initializer.InitializeAsync(
                new InitOptions(obsidianVaultPath, repoRoot, worktreeRoot, force),
                cancellationToken);

            var table = new Table()
                .RoundedBorder()
                .AddColumn("File")
                .AddColumn("Status")
                .AddColumn("Path");

            table.AddRow("Config", Describe(result.ConfigCreated, result.ConfigOverwritten), Markup.Escape(result.Paths.ConfigFilePath));
            table.AddRow("Registry", Describe(result.RegistryCreated, result.RegistryOverwritten), Markup.Escape(result.Paths.RegistryFilePath));

            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine("Next suggested command: [green]wtc doctor[/]");

            return 0;
        });

        return command;
    }

    private static string? PromptOptionalPath(string label)
    {
        AnsiConsole.Markup($"{Markup.Escape(label)} [grey](leave blank to skip)[/]: ");
        var value = Console.ReadLine();
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    private static string Describe(bool created, bool overwritten)
    {
        if (overwritten)
        {
            return "[yellow]Overwritten[/]";
        }

        return created ? "[green]Created[/]" : "[grey]Kept[/]";
    }
}
