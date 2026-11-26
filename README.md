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

Unit tests cover parsing, the sort rule and each reader and writer. `GeneratedNameListTests` checks the order against 1,000 random names per seed, and `ProgramTests` runs the built program end to end and checks the screen output, the file and the exit code.

## Input rules

- One name per line; blank lines are skipped. Words are separated by spaces or tabs.
- The file is read as UTF-8, with or without a byte order mark, and with Windows or Unix line endings.
- The last word is the last name, and the words before it are given names.
- Letter case doesn't affect the order, and accented letters sort next to their plain form (`Emile`, `Émile`, `Fred`). Names that differ only in case keep their input order.
- Names are printed as they were read, only with extra spaces removed. Spelling is never corrected: the example input has `Vaugh Lewis` while the example output shows `Vaughn Lewis`, and the program keeps `Vaugh`.
- A line with no given names or more than three stops the run with an error that gives the line number. Nothing is written in that case.
- Errors go to stderr, so the screen output can be piped. The exit code is 0 on success and 1 on any error.

## How it fits together

| Type | Responsibility |
| --- | --- |
| `PersonName` | Parses and formats a single name |
| `PersonNameComparer` | The sort order: last name, then each given name in turn |
| `INameReader` / `NameFileReader` | Where unsorted names come from |
| `INameWriter` / `ConsoleNameWriter`, `NameFileWriter` | Where sorted names go |
| `NameListSorter` | Reads, sorts, and hands the result to every writer |
| `Program` | Wires the pieces together and turns errors into readable messages |

To change the sort order, edit `PersonNameComparer`. To send the sorted names somewhere new, implement `INameWriter` and add it in `Program.cs`.

## Decisions

- **Duplicates are kept.** The task speaks of a set of names, but a real list can have two people with the same name, and dropping one would lose data without a trace.
- **The last word is the last name.** Multi-word surnames aren't supported: `Juan de la Cruz` sorts under `Cruz`, with `de` and `la` read as given names. Supporting them needs a way to mark where the last name starts, which the input format doesn't have.
- **Invariant culture, ignoring case.** An ordinal compare would put `Émile` after `Zoe` and `adam` after `Zoe`; the current culture would make the order depend on the machine.
- **Stop at the first invalid line.** Skipping it would give a list that looks complete but isn't.
- **Screen first, then the file.** If the file can't be written (a read-only folder or a locked file), the names are already on screen and the error says why the file is missing.
- **Interfaces only at the edges.** `INameReader` and `INameWriter` let the tests use in-memory fakes and make room for new outputs. The sort rule needs no interface of its own, since `IComparer<PersonName>` already is one. With four objects to wire up, `Program.cs` does it by hand rather than with a DI container.
