namespace NameSorter.Tests;

public class NameListSorterTests
{
    [Fact]
    public void WritesTheNamesInSortedOrder()
    {
        var reader = new StubNameReader("Janet Parsons", "Adonis Julius Archer", "Marin Alvarez");
        var writer = new RecordingNameWriter();

        new NameListSorter(reader, [writer]).Run();

        Assert.Equal(["Marin Alvarez", "Adonis Julius Archer", "Janet Parsons"], writer.Names);
    }

    [Fact]
    public void WritesTheSameSortedNamesToEveryWriter()
    {
        var reader = new StubNameReader("Leo Gardner", "Marin Alvarez");
        var screen = new RecordingNameWriter();
        var file = new RecordingNameWriter();

        new NameListSorter(reader, [screen, file]).Run();

        Assert.Equal(["Marin Alvarez", "Leo Gardner"], screen.Names);
        Assert.Equal(["Marin Alvarez", "Leo Gardner"], file.Names);
    }

    [Fact]
    public void KeepsDuplicateNames()
    {
        var reader = new StubNameReader("Marin Alvarez", "Leo Gardner", "Marin Alvarez");
        var writer = new RecordingNameWriter();

        new NameListSorter(reader, [writer]).Run();

        Assert.Equal(["Marin Alvarez", "Marin Alvarez", "Leo Gardner"], writer.Names);
    }

    [Theory]
    [InlineData("adam smith", "Adam Smith")]
    [InlineData("Adam Smith", "adam smith")]
    public void KeepsInputOrderForNamesThatDifferOnlyInCase(string first, string second)
    {
        var reader = new StubNameReader("Zoe Smith", first, second);
        var writer = new RecordingNameWriter();

        new NameListSorter(reader, [writer]).Run();

        Assert.Equal([first, second, "Zoe Smith"], writer.Names);
    }

    private sealed class StubNameReader(params string[] names) : INameReader
    {
        public IEnumerable<PersonName> ReadNames() => names.Select(PersonName.Parse);
    }

    private sealed class RecordingNameWriter : INameWriter
    {
        public List<string> Names { get; } = [];

        public void Write(IEnumerable<PersonName> names) => Names.AddRange(names.Select(name => name.ToString()));
    }
}
