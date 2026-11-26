using System.Diagnostics;

namespace NameSorter.Tests;

// Runs the built program the way a user would, from its own working directory.
public sealed class ProgramTests : IDisposable
{
    private static readonly string TestData = Path.Combine(AppContext.BaseDirectory, "TestData");

    private readonly string _workingDirectory = Directory.CreateTempSubdirectory().FullName;

    private string OutputFile => Path.Combine(_workingDirectory, "sorted-names-list.txt");

    [Fact]
    public void PrintsTheSortedExampleAndWritesItToTheWorkingDirectory()
    {
        var expected = File.ReadAllLines(Path.Combine(TestData, "expected-sorted-names-list.txt"));

        var result = Run(Path.Combine(TestData, "unsorted-names-list.txt"));

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(AsLines(expected), result.Output);
        Assert.Empty(result.Error);
        Assert.Equal(expected, File.ReadAllLines(OutputFile));
    }

    [Fact]
    public void ReplacesAnOutputFileFromAnEarlierRun()
    {
        File.WriteAllLines(OutputFile, ["Old Name", "Old Name", "Old Name", "Old Name", "Old Name", "Old Name"]);

        var result = Run(WriteInput("Leo Gardner", "Marin Alvarez"));

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Marin Alvarez", "Leo Gardner"], File.ReadAllLines(OutputFile));
    }

    [Fact]
    public void KeepsAccentedNamesIntactInTheOutputFile()
    {
        var result = Run(WriteInput("Émile Zola", "Zoë Brontë"));

        Assert.Equal(0, result.ExitCode);
        Assert.Equal(["Zoë Brontë", "Émile Zola"], File.ReadAllLines(OutputFile));
    }

    [Fact]
    public void WritesAnEmptyListForAnEmptyFile()
    {
        var result = Run(WriteInput());

        Assert.Equal(0, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.Empty(File.ReadAllText(OutputFile));
    }

    [Theory]
    [InlineData("")]
    [InlineData("one.txt two.txt")]
    public void ShowsUsageUnlessGivenExactlyOneFile(string arguments)
    {
        var result = Run(arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        Assert.Equal(1, result.ExitCode);
        Assert.StartsWith("Usage: name-sorter", result.Error);
        Assert.Empty(result.Output);
    }

    [Fact]
    public void ReportsAMissingFileWithoutAStackTrace()
    {
        var result = Run("missing.txt");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("missing.txt", result.Error);
        Assert.DoesNotContain(" at ", result.Error);
        Assert.False(File.Exists(OutputFile));
    }

    [Fact]
    public void StopsWithoutWritingAnythingWhenALineIsNotAName()
    {
        var result = Run(WriteInput("Leo Gardner", "Plato"));

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("line 2", result.Error);
        Assert.Empty(result.Output);
        Assert.False(File.Exists(OutputFile));
    }

    public void Dispose() => Directory.Delete(_workingDirectory, recursive: true);

    private string WriteInput(params string[] lines)
    {
        var path = Path.Combine(_workingDirectory, "unsorted.txt");
        File.WriteAllLines(path, lines);
        return path;
    }

    private (int ExitCode, string Output, string Error) Run(params string[] args)
    {
        var startInfo = new ProcessStartInfo(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet")
        {
            WorkingDirectory = _workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        startInfo.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "name-sorter.dll"));
        foreach (var arg in args)
        {
            startInfo.ArgumentList.Add(arg);
        }

        using var process = Process.Start(startInfo)!;
        // Read stderr in the background so neither pipe can fill up and block the program.
        var error = process.StandardError.ReadToEndAsync();
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        return (process.ExitCode, output, error.Result);
    }

    private static string AsLines(IEnumerable<string> lines) => string.Concat(lines.Select(line => line + Environment.NewLine));
}
