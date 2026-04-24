using WorktreeCommander.Core.Tasks;

namespace WorktreeCommander.Core.Tests;

public sealed class TaskIdGeneratorTests
{
    [Fact]
    public void Generate_returns_id_with_expected_format()
    {
        var generator = new TaskIdGenerator();

        var id = generator.Generate(new HashSet<string>());

        Assert.Equal(10, id.Length);
        Assert.StartsWith("wtc_", id);
        Assert.Matches("^wtc_[0-9a-f]{6}$", id);
    }

    [Fact]
    public void Generate_skips_existing_ids()
    {
        var candidates = new Queue<string>(["wtc_a1b2c3", "wtc_d4e5f6"]);
        var generator = new TaskIdGenerator(candidates.Dequeue);
        var existingIds = new HashSet<string> { "wtc_a1b2c3" };

        var id = generator.Generate(existingIds);

        Assert.Equal("wtc_d4e5f6", id);
    }

    [Fact]
    public void Generate_throws_when_existing_ids_is_null()
    {
        var generator = new TaskIdGenerator();

        Assert.Throws<ArgumentNullException>(() => generator.Generate(null!));
    }

    [Fact]
    public void Generate_throws_when_no_unique_id_can_be_found()
    {
        var generator = new TaskIdGenerator(() => "wtc_a1b2c3");
        var existingIds = new HashSet<string> { "wtc_a1b2c3" };

        var exception = Assert.Throws<InvalidOperationException>(() => generator.Generate(existingIds));

        Assert.Equal("Unable to generate a unique task id.", exception.Message);
    }
}
