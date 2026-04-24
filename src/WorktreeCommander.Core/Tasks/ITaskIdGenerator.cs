namespace WorktreeCommander.Core.Tasks;

public interface ITaskIdGenerator
{
    string Generate(IReadOnlySet<string> existingIds);
}
