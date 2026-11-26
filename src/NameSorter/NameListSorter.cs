namespace NameSorter;

public sealed class NameListSorter(INameReader reader, IReadOnlyList<INameWriter> writers)
{
    public void Run()
    {
        var sortedNames = reader.ReadNames().Order(new PersonNameComparer()).ToList();

        foreach (var writer in writers)
        {
            writer.Write(sortedNames);
        }
    }
}
