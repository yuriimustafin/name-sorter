namespace NameSorter.Tests;

public sealed class NameFileReaderTests : IDisposable
{
    private readonly string _path = Path.GetTempFileName();

    [Fact]
    public void ReadsOneNamePerLine()
    {
        File.WriteAllLines(_path, ["Janet Parsons", "Adonis Julius Archer"]);

        var names = new NameFileReader(_path).ReadNames().Select(name => name.ToString());

        Assert.Equal(["Janet Parsons", "Adonis Julius Archer"], names);
    }

    [Fact]
    public void SkipsBlankLines()
    {
        File.WriteAllText(_path, "Janet Parsons\n\n   \nLeo Gardner\n");

        var names = new NameFileReader(_path).ReadNames().Select(name => name.ToString());

        Assert.Equal(["Janet Parsons", "Leo Gardner"], names);
    }

    public void Dispose() => File.Delete(_path);
}
