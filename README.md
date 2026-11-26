# name-sorter

[![build](https://github.com/yuriimustafin/name-sorter/actions/workflows/build.yml/badge.svg)](https://github.com/yuriimustafin/name-sorter/actions/workflows/build.yml)

Sorts a list of names by last name, then by given names. Each name has 1 to 3 given names followed by a last name.

The sorted list is printed to the screen and written to `sorted-names-list.txt` in the working directory, replacing any existing file.

## Usage

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

Install it once as a .NET tool, then run it from any folder:

```sh
dotnet pack src/NameSorter -o nupkg
dotnet tool install --global --add-source ./nupkg name-sorter
name-sorter ./unsorted-names-list.txt
```

To remove it, or before reinstalling after a code change: `dotnet tool uninstall --global name-sorter`.

Or run it straight from source:

```sh
dotnet run --project src/NameSorter -- ./unsorted-names-list.txt
```

Every push to `main` also builds a standalone `name-sorter` binary for Linux, Windows and macOS that runs without .NET installed. Download it from the latest run on the [Actions](https://github.com/yuriimustafin/name-sorter/actions/workflows/build.yml) page.

## Tests

```sh
dotnet test
```

## Input rules

- One name per line; blank lines are skipped. Words are separated by spaces or tabs.
- The file is read as UTF-8, with or without a byte order mark, and with Windows or Unix line endings.
- The last word is the last name, and the words before it are given names.
- Letter case doesn't affect the order, and accented letters sort next to their plain form (`Emile`, `Émile`, `Fred`). Names that differ only in case keep their input order.
- Duplicate names are kept.
- Names are printed as they were read, only with extra spaces removed. Spelling is never corrected: the example input has `Vaugh Lewis` while the example output shows `Vaughn Lewis`, and the program keeps `Vaugh`.
- A line with no given names or more than three stops the run with an error that gives the line number. Nothing is written in that case.

## How it fits together

| Type | Responsibility |
| --- | --- |
| `PersonName` | Parses and formats a single name |
| `PersonNameComparer` | The sort order: last name, then each given name in turn |
| `INameReader` / `NameFileReader` | Where unsorted names come from |
| `INameWriter` / `ConsoleNameWriter`, `NameFileWriter` | Where sorted names go |
| `NameListSorter` | Reads, sorts, and hands the result to every writer |
| `Program` | Wires the pieces together and turns errors into readable messages |

To send the sorted names somewhere new, implement `INameWriter` and add it in `Program.cs`.
