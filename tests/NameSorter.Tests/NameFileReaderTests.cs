using System.Text;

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

    [Fact]
    public void ReadsUtf8WithAByteOrderMarkAndWindowsLineEndings()
    {
        File.WriteAllText(_path, "Émile Zola\r\nLeo Gardner", new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        var names = new NameFileReader(_path).ReadNames().Select(name => name.ToString());

        Assert.Equal(["Émile Zola", "Leo Gardner"], names);
    }

    [Fact]
    public void ReportsTheLineNumberOfAnInvalidName()
    {
        File.WriteAllText(_path, "Janet Parsons\n\nParsons\n");

        var error = Assert.Throws<FormatException>(() => new NameFileReader(_path).ReadNames().ToList());

        Assert.Contains("line 3", error.Message);
        Assert.Contains("'Parsons'", error.Message);
    }

    public void Dispose() => File.Delete(_path);
}
