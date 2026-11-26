namespace NameSorter.Tests;

public class PersonNameTests
{
    [Fact]
    public void Parse_TreatsTheLastWordAsTheLastName()
    {
        var name = PersonName.Parse("Janet Parsons");

        Assert.Equal(["Janet"], name.GivenNames);
        Assert.Equal("Parsons", name.LastName);
    }

    [Fact]
    public void Parse_KeepsUpToThreeGivenNamesInOrder()
    {
        var name = PersonName.Parse("Hunter Uriah Mathew Clarke");

        Assert.Equal(["Hunter", "Uriah", "Mathew"], name.GivenNames);
        Assert.Equal("Clarke", name.LastName);
    }

    [Fact]
    public void Parse_IgnoresSurroundingAndRepeatedSpaces()
    {
        var name = PersonName.Parse("  Leo   Gardner  ");

        Assert.Equal(["Leo"], name.GivenNames);
        Assert.Equal("Gardner", name.LastName);
    }

    [Fact]
    public void Parse_AcceptsTabsBetweenNames()
    {
        var name = PersonName.Parse("Leo\tJames\t\tGardner");

        Assert.Equal(["Leo", "James"], name.GivenNames);
        Assert.Equal("Gardner", name.LastName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Gardner")]
    [InlineData("Too Many Given Names Here")]
    public void Parse_RejectsNamesWithoutOneToThreeGivenNames(string fullName)
    {
        Assert.Throws<FormatException>(() => PersonName.Parse(fullName));
    }

    [Fact]
    public void ToString_WritesGivenNamesFollowedByLastName()
    {
        var name = PersonName.Parse("Adonis  Julius Archer");

        Assert.Equal("Adonis Julius Archer", name.ToString());
    }
}
