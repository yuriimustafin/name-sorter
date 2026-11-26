namespace NameSorter;

public sealed class PersonName
{
    public const int MaxGivenNames = 3;

    private PersonName(IReadOnlyList<string> givenNames, string lastName)
    {
        GivenNames = givenNames;
        LastName = lastName;
    }

    public IReadOnlyList<string> GivenNames { get; }

    public string LastName { get; }

    /// <summary>
    /// Reads a name written as one to three given names followed by a last name, e.g. "Adonis Julius Archer".
    /// </summary>
    /// <exception cref="FormatException">The name has no given names or more than <see cref="MaxGivenNames"/>.</exception>
    public static PersonName Parse(string fullName)
    {
        // A null separator splits on any whitespace, so tabs work as well as spaces.
        var parts = fullName.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var givenNameCount = parts.Length - 1;

        if (givenNameCount < 1 || givenNameCount > MaxGivenNames)
        {
            throw new FormatException(
                $"'{fullName.Trim()}' is not a valid name: expected 1 to {MaxGivenNames} given names followed by a last name.");
        }

        return new PersonName(parts[..^1], parts[^1]);
    }

    public override string ToString() => $"{string.Join(' ', GivenNames)} {LastName}";
}
