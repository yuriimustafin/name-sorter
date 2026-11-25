namespace NameSorter;

public sealed class NameListSorter(INameReader reader, INameWriter writer)
{
    public void Run()
    {
        var sortedNames = reader.ReadNames().Order(new PersonNameComparer());
        writer.Write(sortedNames);
    }
}
