namespace NameSorter;

public sealed class NameFileReader(string path) : INameReader
{
    public IEnumerable<PersonName> ReadNames() =>
        File.ReadLines(path)
            .Select((line, index) => (Line: line, LineNumber: index + 1))
            .Where(entry => !string.IsNullOrWhiteSpace(entry.Line))
            .Select(entry => ParseLine(entry.Line, entry.LineNumber));

    private PersonName ParseLine(string line, int lineNumber)
    {
        try
        {
            return PersonName.Parse(line);
        }
        catch (FormatException ex)
        {
            throw new FormatException($"{path}, line {lineNumber}: {ex.Message}", ex);
        }
    }
}
