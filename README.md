# Project Euler

My own solutions to [Project Euler](https://projecteuler.net) problems, written in C#.

## Why this exists

This repository is a personal learning exercise. I write every solution myself, without outside help.

## Status

Problems 1 to 50 each have a file. Each file holds the problem statement in a comment and a `Program` class with a `Main` method to write the solution in. Work continues one problem at a time.

Solved on projecteuler.net: 1, 2, 3.

## Layout

Each problem is its own .NET 10 console project in a folder named after the zero-padded problem number. `ProjectEuler.slnx` at the root includes every project.

```text
Problem003/
├── Problem003.csproj
├── Program.cs     solution
└── problem.html   problem statement (minimal HTML from projecteuler.net)
```

| Folder | Problem |
| --- | --- |
| `Problem001/` | [Problem 1](https://projecteuler.net/problem=1) |
| `Problem002/` | [Problem 2](https://projecteuler.net/problem=2) |
| `ProblemNNN/` | `https://projecteuler.net/problem=n` |

## Running a solution

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download) or later.

```sh
dotnet run --project Problem003
```

Replace `003` with the problem number. `dotnet build` at the root builds every project.

## Spoilers

The solution files contain spoilers. To solve a problem yourself, read only the problem statement on projecteuler.net.
