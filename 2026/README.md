# Advent of Code 2026

Solutions to [Advent of Code 2026](https://adventofcode.com/2026)

Here we are again, with great respect to Eric Wastl for continuing the effort in the age of AI. My own solutions will be
hand-coded, just to see if I can still do that.

As usual, I'll imagine myself coming back later to finish any I miss, so I'll track my progress in the chart below.

## Progress

|      |1|2|3|4|5|6|7|8|9|10|11|12|
|------|-|-|-|-|-|-|-|-|-|--|--|--|
|**C#**|🌟|🌟|🌟|🌟|🌟| | | | |  |  |  |

⭐ - First star completed\
🌟 - Both stars completed

## Results

I've added `output.txt` as a reference for my answers (for convenient checking while refactoring) and runtimes of my solutions.

C# - [output.txt](csharp/output.txt)

![Average runtimes](RuntimesChart.png)

### Updating results

To generate new output txt file

```
dotnet run --project .\AdventOfCode2026\AdventOfCode2026.csproj  --configuration=Release > output.txt
```

To update chart

1. Generate new runtimes:

```
dotnet run --project .\AdventOfCode2026\AdventOfCode2026.csproj --configuration=AverageRuntimes
```

2. Copy the last lines (after the "------") into the Excel file
3. Save chart to image as "RuntimesChart.png"

I know! It's a manual process. That bugs me too. I'm open to suggestions, but I do want to keep it flexible for multiple languages and edge cases.

## Environment

* nvim / Visual Studio 2026
* [.NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) / C# 12

## Links

* [Advent of Code](https://adventofcode.com)
* [2025 Solutions](../2025/)
