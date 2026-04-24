namespace WorktreeCommander.Core.Paths;

public sealed class PathNormalizer
{
    private readonly string _homeDirectory;

    public PathNormalizer()
        : this(GetHomeDirectory())
    {
    }

    public PathNormalizer(string homeDirectory)
    {
        _homeDirectory = string.IsNullOrWhiteSpace(homeDirectory)
            ? throw new ArgumentException("Home directory must not be empty.", nameof(homeDirectory))
            : homeDirectory;
    }

    public string? NormalizeOptional(string? path)
    {
        return string.IsNullOrWhiteSpace(path) ? null : Normalize(path);
    }

    public string Normalize(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return Path.GetFullPath(ExpandHome(path));
    }

    public string ExpandHome(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (path == "~")
        {
            return _homeDirectory;
        }

        if (path.StartsWith("~/", StringComparison.Ordinal) || path.StartsWith("~\\", StringComparison.Ordinal))
        {
            return Path.Combine(_homeDirectory, path[2..]);
        }

        return path;
    }

    private static string GetHomeDirectory()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (!string.IsNullOrWhiteSpace(home))
        {
            return home;
        }

        return Environment.GetEnvironmentVariable("USERPROFILE")
            ?? Environment.GetEnvironmentVariable("HOME")
            ?? throw new InvalidOperationException("Unable to resolve the current user's home directory.");
    }
}
