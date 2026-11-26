namespace NameSorter;

public sealed class NameFileWriter(string path) : INameWriter
{
    public void Write(IEnumerable<PersonName> names) =>
        File.WriteAllLines(path, names.Select(name => name.ToString()));
}
