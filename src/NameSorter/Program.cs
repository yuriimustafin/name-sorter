using NameSorter;

const string OutputFileName = "sorted-names-list.txt";

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: name-sorter <path-to-unsorted-names-file>");
    return 1;
}

var sorter = new NameListSorter(
    new NameFileReader(args[0]),
    [new ConsoleNameWriter(Console.Out), new NameFileWriter(OutputFileName)]);

try
{
    sorter.Run();
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException)
{
    Console.Error.WriteLine($"name-sorter: {ex.Message}");
    return 1;
}

return 0;
