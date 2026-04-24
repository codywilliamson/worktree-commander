namespace WorktreeCommander.Core.Configuration;

public sealed record AppConfig
{
    public string? ObsidianVaultPath { get; init; }

    public List<string> DefaultRepoRoots { get; init; } = [];

    public string? DefaultWorktreeRoot { get; init; }

    public string AgentContextFileName { get; init; } = "AGENT_CONTEXT.md";

    public string DailyNoteFolder { get; init; } = "Daily";

    public string DailyNoteFormat { get; init; } = "yyyy-MM-dd";

    public string BranchPrefix { get; init; } = "task/";

    public string WorktreePrefix { get; init; } = "wt-";

    public int StaleAfterDays { get; init; } = 14;

    public string PreferredEditor { get; init; } = "code";
}
