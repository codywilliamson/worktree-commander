namespace WorktreeCommander.Git.Tests;

public sealed class GitAvailabilityTests
{
    [Fact]
    public void Available_marks_git_as_installed()
    {
        var availability = GitAvailability.Available("git version 2.50.0");

        Assert.True(availability.IsInstalled);
        Assert.Equal("git version 2.50.0", availability.Version);
        Assert.Null(availability.ErrorMessage);
    }

    [Fact]
    public void Missing_carries_error_message()
    {
        var availability = GitAvailability.Missing("git was not found");

        Assert.False(availability.IsInstalled);
        Assert.Null(availability.Version);
        Assert.Equal("git was not found", availability.ErrorMessage);
    }
}
