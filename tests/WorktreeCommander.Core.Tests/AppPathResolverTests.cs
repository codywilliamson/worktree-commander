using WorktreeCommander.Core.Paths;

namespace WorktreeCommander.Core.Tests;

public sealed class AppPathResolverTests
{
    [Fact]
    public void Resolve_uses_windows_appdata_locations()
    {
        var resolver = new AppPathResolver();
        var home = Path.Combine(Path.GetTempPath(), "wtc-home");
        var appData = Path.Combine(home, "roaming");
        var localAppData = Path.Combine(home, "local");

        var paths = resolver.Resolve(PlatformKind.Windows, home, appData, localAppData);

        Assert.Equal(
            Path.GetFullPath(Path.Combine(appData, "WorktreeCommander", "config.json")),
            paths.ConfigFilePath);
        Assert.Equal(
            Path.GetFullPath(Path.Combine(localAppData, "WorktreeCommander", "registry.json")),
            paths.RegistryFilePath);
    }

    [Fact]
    public void Resolve_uses_linux_config_and_state_locations()
    {
        var resolver = new AppPathResolver();
        var home = Path.Combine(Path.GetTempPath(), "wtc-linux-home");

        var paths = resolver.Resolve(PlatformKind.Linux, home);

        Assert.Equal(
            Path.GetFullPath(Path.Combine(home, ".config", "worktree-commander", "config.json")),
            paths.ConfigFilePath);
        Assert.Equal(
            Path.GetFullPath(Path.Combine(home, ".local", "share", "worktree-commander", "registry.json")),
            paths.RegistryFilePath);
    }
}
