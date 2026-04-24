namespace WorktreeCommander.Core.Paths;

public interface IAppPathResolver
{
    AppPaths Resolve();
}

public sealed class AppPathResolver : IAppPathResolver
{
    public AppPaths Resolve()
    {
        return Resolve(
            DetectPlatform(),
            GetHomeDirectory(),
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
    }

    public AppPaths Resolve(
        PlatformKind platform,
        string homeDirectory,
        string? applicationDataDirectory = null,
        string? localApplicationDataDirectory = null)
    {
        return platform switch
        {
            PlatformKind.Windows => ResolveWindows(homeDirectory, applicationDataDirectory, localApplicationDataDirectory),
            PlatformKind.MacOS => ResolveMacOS(homeDirectory),
            PlatformKind.Linux => ResolveLinux(homeDirectory),
            _ => throw new ArgumentOutOfRangeException(nameof(platform), platform, "Unknown platform.")
        };
    }

    private static AppPaths ResolveWindows(
        string homeDirectory,
        string? applicationDataDirectory,
        string? localApplicationDataDirectory)
    {
        var configRoot = FirstUsablePath(applicationDataDirectory, Path.Combine(homeDirectory, "AppData", "Roaming"));
        var stateRoot = FirstUsablePath(localApplicationDataDirectory, Path.Combine(homeDirectory, "AppData", "Local"));

        return new AppPaths(
            Normalize(Path.Combine(configRoot, "WorktreeCommander", "config.json")),
            Normalize(Path.Combine(stateRoot, "WorktreeCommander", "registry.json")));
    }

    private static AppPaths ResolveMacOS(string homeDirectory)
    {
        var appSupportRoot = Path.Combine(RequirePath(homeDirectory, nameof(homeDirectory)), "Library", "Application Support", "WorktreeCommander");

        return new AppPaths(
            Normalize(Path.Combine(appSupportRoot, "config.json")),
            Normalize(Path.Combine(appSupportRoot, "registry.json")));
    }

    private static AppPaths ResolveLinux(string homeDirectory)
    {
        var home = RequirePath(homeDirectory, nameof(homeDirectory));

        return new AppPaths(
            Normalize(Path.Combine(home, ".config", "worktree-commander", "config.json")),
            Normalize(Path.Combine(home, ".local", "share", "worktree-commander", "registry.json")));
    }

    private static PlatformKind DetectPlatform()
    {
        if (OperatingSystem.IsWindows())
        {
            return PlatformKind.Windows;
        }

        if (OperatingSystem.IsMacOS())
        {
            return PlatformKind.MacOS;
        }

        return PlatformKind.Linux;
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

    private static string FirstUsablePath(params string?[] paths)
    {
        return paths.FirstOrDefault(path => !string.IsNullOrWhiteSpace(path))
            ?? throw new InvalidOperationException("Unable to resolve a platform application data directory.");
    }

    private static string RequirePath(string path, string parameterName)
    {
        return string.IsNullOrWhiteSpace(path)
            ? throw new ArgumentException("Path must not be empty.", parameterName)
            : path;
    }

    private static string Normalize(string path)
    {
        return Path.GetFullPath(path);
    }
}
