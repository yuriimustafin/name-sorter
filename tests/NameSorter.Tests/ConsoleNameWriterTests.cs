namespace NameSorter.Tests;

public class ConsoleNameWriterTests
{
    [Fact]
    public void WritesOneNamePerLine()
    {
        var output = new StringWriter();
        var names = new[] { PersonName.Parse("Marin Alvarez"), PersonName.Parse("Adonis Julius Archer") };

        new ConsoleNameWriter(output).Write(names);

        Assert.Equal($"Marin Alvarez{Environment.NewLine}Adonis Julius Archer{Environment.NewLine}", output.ToString());
    }
}
