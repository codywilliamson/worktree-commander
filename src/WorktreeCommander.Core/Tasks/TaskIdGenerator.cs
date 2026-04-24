using System.Security.Cryptography;

namespace WorktreeCommander.Core.Tasks;

public sealed class TaskIdGenerator : ITaskIdGenerator
{
    private const string Prefix = "wtc_";
    private const int MaxAttempts = 1024;
    private const int HexValueLimit = 0x1000000;

    private readonly Func<string> _candidateFactory;

    public TaskIdGenerator()
        : this(CreateRandomCandidate)
    {
    }

    internal TaskIdGenerator(Func<string> candidateFactory)
    {
        _candidateFactory = candidateFactory;
    }

    public string Generate(IReadOnlySet<string> existingIds)
    {
        ArgumentNullException.ThrowIfNull(existingIds);

        for (var attempt = 0; attempt < MaxAttempts; attempt++)
        {
            var candidate = _candidateFactory();
            if (!existingIds.Contains(candidate))
            {
                return candidate;
            }
        }

        throw new InvalidOperationException("Unable to generate a unique task id.");
    }

    private static string CreateRandomCandidate()
    {
        var suffix = RandomNumberGenerator.GetInt32(HexValueLimit);
        return $"{Prefix}{suffix:x6}";
    }
}
