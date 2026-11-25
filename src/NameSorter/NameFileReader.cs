namespace NameSorter;

public sealed class NameFileReader(string path) : INameReader
{
    public IEnumerable<PersonName> ReadNames() =>
        File.ReadLines(path)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(PersonName.Parse);
}
