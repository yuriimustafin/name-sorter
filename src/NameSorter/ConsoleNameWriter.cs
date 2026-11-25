namespace NameSorter;

public sealed class ConsoleNameWriter(TextWriter console) : INameWriter
{
    public void Write(IEnumerable<PersonName> names)
    {
        foreach (var name in names)
        {
            console.WriteLine(name);
        }
    }
}
