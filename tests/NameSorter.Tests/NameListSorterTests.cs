namespace NameSorter.Tests;

public class NameListSorterTests
{
    [Fact]
    public void WritesTheNamesInSortedOrder()
    {
        var reader = new StubNameReader("Janet Parsons", "Adonis Julius Archer", "Marin Alvarez");
        var writer = new RecordingNameWriter();

        new NameListSorter(reader, writer).Run();

        Assert.Equal(["Marin Alvarez", "Adonis Julius Archer", "Janet Parsons"], writer.Names);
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
