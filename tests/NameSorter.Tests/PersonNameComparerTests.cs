namespace NameSorter.Tests;

public class PersonNameComparerTests
{
    [Fact]
    public void OrdersByLastName()
    {
        var sorted = Sort("Janet Parsons", "Marin Alvarez", "Leo Gardner");

        Assert.Equal(["Marin Alvarez", "Leo Gardner", "Janet Parsons"], sorted);
    }

    [Fact]
    public void OrdersByGivenNamesWhenLastNamesMatch()
    {
        var sorted = Sort("Mikayla Lopez", "Adam Zane Lopez", "Adam Bea Lopez");

        Assert.Equal(["Adam Bea Lopez", "Adam Zane Lopez", "Mikayla Lopez"], sorted);
    }

    [Fact]
    public void PutsFewerGivenNamesFirstWhenTheRestMatch()
    {
        var sorted = Sort("Leo James Gardner", "Leo Gardner");

        Assert.Equal(["Leo Gardner", "Leo James Gardner"], sorted);
    }

    [Fact]
    public void IgnoresLetterCase()
    {
        var sorted = Sort("Bob Smith", "anna smith");

        Assert.Equal(["anna smith", "Bob Smith"], sorted);
    }

    [Fact]
    public void SortsAccentedLettersNextToTheirPlainForm()
    {
        var sorted = Sort("Fred Zola", "Émile Zola", "Emile Zola");

        Assert.Equal(["Emile Zola", "Émile Zola", "Fred Zola"], sorted);
    }

    [Fact]
    public void SortsTheExampleList()
    {
        var sorted = Sort(
            "Janet Parsons",
            "Vaugh Lewis",
            "Adonis Julius Archer",
            "Shelby Nathan Yoder",
            "Marin Alvarez",
            "London Lindsey",
            "Beau Tristan Bentley",
            "Leo Gardner",
            "Hunter Uriah Mathew Clarke",
            "Mikayla Lopez",
            "Frankie Conner Ritter");

        Assert.Equal(
            [
                "Marin Alvarez",
                "Adonis Julius Archer",
                "Beau Tristan Bentley",
                "Hunter Uriah Mathew Clarke",
                "Leo Gardner",
                "Vaugh Lewis",
                "London Lindsey",
                "Mikayla Lopez",
                "Janet Parsons",
                "Frankie Conner Ritter",
                "Shelby Nathan Yoder",
            ],
            sorted);
    }

    private static List<string> Sort(params string[] names) =>
        names
            .Select(PersonName.Parse)
            .Order(new PersonNameComparer())
            .Select(name => name.ToString())
            .ToList();
}
