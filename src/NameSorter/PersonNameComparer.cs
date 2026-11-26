namespace NameSorter;

/// <summary>
/// Orders people by last name, then by their given names in the order they are written.
/// </summary>
public sealed class PersonNameComparer : IComparer<PersonName>
{
    // Invariant culture gives the same order on every machine and, unlike an ordinal compare,
    // sorts "Émile" next to "Emile" rather than after "Zoe".
    private static readonly StringComparer NameComparer = StringComparer.InvariantCultureIgnoreCase;

    public int Compare(PersonName? x, PersonName? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;

        var byLastName = NameComparer.Compare(x.LastName, y.LastName);
        return byLastName != 0 ? byLastName : CompareGivenNames(x.GivenNames, y.GivenNames);
    }

    private static int CompareGivenNames(IReadOnlyList<string> x, IReadOnlyList<string> y)
    {
        for (var i = 0; i < Math.Min(x.Count, y.Count); i++)
        {
            var byGivenName = NameComparer.Compare(x[i], y[i]);
            if (byGivenName != 0) return byGivenName;
        }

        // Shared given names match, so "Leo Gardner" goes before "Leo James Gardner".
        return x.Count.CompareTo(y.Count);
    }
}
