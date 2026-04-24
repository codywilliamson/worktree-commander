using System.Reflection;

namespace WorktreeCommander.Obsidian.Tests;

public sealed class ObsidianProjectTests
{
    [Fact]
    public void Project_assembly_loads()
    {
        var assembly = Assembly.Load("WorktreeCommander.Obsidian");

        Assert.Equal("WorktreeCommander.Obsidian", assembly.GetName().Name);
    }
}
