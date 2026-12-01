using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2025.Solvers;

internal class Day01Solver : ISolver
{
    private const string Name = "Day 1";
    private const string InputFile = "day01input.txt";

    public void Solve()
    {
        Console.WriteLine(Name);
        var lines = Input.GetLinesFromFile(InputFile)
            .ToList();

        Console.WriteLine($"Output (part 1): {GetPart1Answer(lines)}");
        Console.WriteLine($"Output (part 2): {GetPart2Answer(lines)}");
    }

    private static long GetPart1Answer(List<string> ids)
    {
        var countsById = ids.GroupBy(x => x)
            .Select(group => (id: group.Key, count: group.Count()));

        var productOfTopThree = countsById
            .OrderByDescending(pair => pair.count)
            .Take(3)
            .Select(pair => int.Parse(pair.id))
            .MultiplyAll();
        
        return productOfTopThree;
    }

    private static long GetPart2Answer(List<string> ids)
    {
        var countsById = ids.GroupBy(x => x)
            .Select(group => (id: group.Key, count: group.Count()));

        var productOfTopThree = countsById
            .OrderBy(pair => pair.count)
            .Take(3)
            .Select(pair => int.Parse(pair.id))
            .MultiplyAll();

        return productOfTopThree;
    }
}
