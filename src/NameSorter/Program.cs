using NameSorter;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: name-sorter <path-to-unsorted-names-file>");
    return 1;
}

var sorter = new NameListSorter(new NameFileReader(args[0]), new ConsoleNameWriter(Console.Out));
sorter.Run();

return 0;
