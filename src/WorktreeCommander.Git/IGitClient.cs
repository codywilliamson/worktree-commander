namespace WorktreeCommander.Git;

public interface IGitClient
{
    Task<GitAvailability> CheckAvailabilityAsync(CancellationToken cancellationToken = default);
}
