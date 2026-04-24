namespace WorktreeCommander.Git;

public sealed record GitAvailability(bool IsInstalled, string? Version, string? ErrorMessage)
{
    public static GitAvailability Available(string version)
    {
        return new GitAvailability(true, version, null);
    }

    public static GitAvailability Missing(string errorMessage)
    {
        return new GitAvailability(false, null, errorMessage);
    }
}
