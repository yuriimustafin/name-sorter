namespace NameSorter.Tests;

public sealed class NameFileWriterTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    [Fact]
    public void WritesOneNamePerLine()
    {
        new NameFileWriter(_path).Write([PersonName.Parse("Marin Alvarez"), PersonName.Parse("Adonis Julius Archer")]);

        Assert.Equal(["Marin Alvarez", "Adonis Julius Archer"], File.ReadAllLines(_path));
    }

    [Fact]
    public void OverwritesAnExistingFile()
    {
        File.WriteAllLines(_path, ["Old Name", "Another Old Name"]);

        new NameFileWriter(_path).Write([PersonName.Parse("Leo Gardner")]);

        Assert.Equal(["Leo Gardner"], File.ReadAllLines(_path));
    }

    public void Dispose() => File.Delete(_path);
}
