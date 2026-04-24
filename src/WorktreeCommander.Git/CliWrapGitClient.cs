using CliWrap;
using CliWrap.Buffered;

namespace WorktreeCommander.Git;

public sealed class CliWrapGitClient : IGitClient
{
    public async Task<GitAvailability> CheckAvailabilityAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await Cli.Wrap("git")
                .WithArguments("--version")
                .WithValidation(CommandResultValidation.None)
                .ExecuteBufferedAsync(cancellationToken);

            if (result.ExitCode == 0)
            {
                return GitAvailability.Available(result.StandardOutput.Trim());
            }

            var error = string.IsNullOrWhiteSpace(result.StandardError)
                ? $"git --version exited with code {result.ExitCode}."
                : result.StandardError.Trim();

            return GitAvailability.Missing(error);
        }
        catch (Exception exception)
        {
            return GitAvailability.Missing(exception.Message);
        }
    }
}
