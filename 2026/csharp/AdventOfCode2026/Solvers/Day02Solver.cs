using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2025.Solvers;

internal class Day02Solver : ISolver
{
    private const string Name = "Day 2";
    private const string InputFile = "day02input.txt";

    public void Solve()
    {
        Console.WriteLine(Name);
        var lines = Input.GetLinesFromFile(InputFile)
            .ToList();

        Console.WriteLine($"Output (part 1): {GetPart1Answer(lines)}");
        Console.WriteLine($"Output (part 2): {GetPart2Answer(lines)}");
    }

    private static long GetPart1Answer(List<string> programs)
    {
        var totalDistance = 0;
        var orders = "roygbv".Select((color, index) => (color, index))
            .ToDictionary(x => x.color, x => x.index);
        var program = programs.First();
        var currentColor = 'r';
        foreach (var nextColor in program)
        {
            if (nextColor == currentColor)
            {
                totalDistance += 6;
                continue;
            }

            var nextPosition = orders[nextColor] + 6;
            totalDistance += (nextPosition - orders[currentColor]) % 6;
            currentColor = nextColor;
        }
        return totalDistance;
    }

    private static long GetPart2Answer(List<string> programs)
    {
        var totalDistance = 0;
        var orders = "roygbv".Select((color, index) => (color, index))
            .ToDictionary(x => x.color, x => x.index);
        var previousColors = "roygbv".Zip("vroygb").ToDictionary();
        var program = programs.First();
        var availableInstructions = program.GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());

        var currentColor = 'r';
        while (availableInstructions.Values.Any(v => v > 0))
        {
            totalDistance += availableInstructions.GetValueOrDefault(currentColor, 0) * 6;
            availableInstructions[currentColor] = 0;

            var desiredNextColor = previousColors[currentColor];
            while (desiredNextColor != currentColor && availableInstructions.GetValueOrDefault(desiredNextColor, 0) == 0)
            {
                desiredNextColor = previousColors[desiredNextColor];
            }

            // if no more instructions were found, desiredNext will be equal to current and add no distance.
            totalDistance += (orders[desiredNextColor] + 6 - orders[currentColor]) % 6;
            availableInstructions[desiredNextColor]--;
            currentColor = desiredNextColor;
        }
        return totalDistance;
    }
}
