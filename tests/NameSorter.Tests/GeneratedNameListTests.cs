namespace NameSorter.Tests;

// Hand-picked cases show the rule; these check it holds across many random lists, against
// a plain LINQ spelling of the same rule. The small word pool makes ties on last and given names common.
public class GeneratedNameListTests
{
    private const int NameCount = 1000;

    private static readonly string[] Words = ["Ann", "anna", "Bea", "Emile", "Émile", "Leo", "Lopez", "lopez", "Smith", "Zoe"];

    private static readonly StringComparer NameComparer = StringComparer.InvariantCultureIgnoreCase;

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void SortsByLastNameThenEachGivenNameInTurn(int seed)
    {
        var names = GenerateNames(new Random(seed));

        var sorted = names.Order(new PersonNameComparer());

        var expected = names
            .OrderBy(name => name.LastName, NameComparer)
            .ThenBy(name => GivenNameAt(name, 0), NameComparer)
            .ThenBy(name => GivenNameAt(name, 1), NameComparer)
            .ThenBy(name => GivenNameAt(name, 2), NameComparer);
        Assert.Equal(expected.Select(name => name.ToString()), sorted.Select(name => name.ToString()));
    }

    // A missing given name compares as empty, which puts shorter names first.
    private static string GivenNameAt(PersonName name, int index) => name.GivenNames.ElementAtOrDefault(index) ?? "";

    private static List<PersonName> GenerateNames(Random random) =>
        Enumerable.Range(0, NameCount)
            .Select(_ => random.Next(1, PersonName.MaxGivenNames + 1))
            .Select(givenNameCount => string.Join(' ', Enumerable.Range(0, givenNameCount + 1).Select(_ => RandomWord(random))))
            .Select(PersonName.Parse)
            .ToList();

    private static string RandomWord(Random random) => Words[random.Next(Words.Length)];
}
