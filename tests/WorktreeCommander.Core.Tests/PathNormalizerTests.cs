using WorktreeCommander.Core.Paths;

namespace WorktreeCommander.Core.Tests;

public sealed class PathNormalizerTests
{
    [Fact]
    public void ExpandHome_replaces_home_token()
    {
        var home = Path.Combine(Path.GetTempPath(), "wtc-home");
        var normalizer = new PathNormalizer(home);

        var expanded = normalizer.ExpandHome("~/notes");

        Assert.Equal(Path.Combine(home, "notes"), expanded);
    }

    [Fact]
    public void Normalize_returns_absolute_path()
    {
        var home = Path.Combine(Path.GetTempPath(), "wtc-home");
        var normalizer = new PathNormalizer(home);

        var normalized = normalizer.Normalize("~/notes");

        Assert.Equal(Path.GetFullPath(Path.Combine(home, "notes")), normalized);
    }
}
