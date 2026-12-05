using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026.Solvers;

internal class Day04Solver : ISolver
{
    private const string Name = "Day 4";
    private const string InputFile = "day04input.txt";

    public void Solve()
    {
        Console.WriteLine(Name);
        var lines = Input.GetLinesFromFile(InputFile)
            .ToList();

        Console.WriteLine($"Output (part 1): {GetPart1Answer(lines)}");
        Console.WriteLine($"Output (part 2): {GetPart2Answer(lines)}");
    }

    private static long GetPart1Answer(List<string> lines)
    {
        var totalInstructions = 0;
        foreach (var brokenBarcode in lines)
        {
            totalInstructions += FindShortestRepeatingPatternLength(brokenBarcode);
        }

        return totalInstructions;
    }

    private static long GetPart2Answer(List<string> lines)
    {
        var brokenBarcode = string.Concat(lines);
        var totalInstructions = FindShortestRepeatingPatternLength(brokenBarcode);

        return totalInstructions;
    }

    private static int FindShortestRepeatingPatternLength(string brokenBarcode)
    {
        var currentLength = 1;
        while (currentLength <= brokenBarcode.Length && !FitsRepeatingPatternOfLength(brokenBarcode, currentLength))
        {
            currentLength++;
        }

        return currentLength;
    }

    private static bool FitsRepeatingPatternOfLength(string brokenBarcode, int currentLength)
    {
        // The length works if every color maps to itself or an empty spot in the n-length pattern
        var pattern = new Dictionary<int, char>();
        for (var i = 0; i < brokenBarcode.Length; i++)
        {
            var color = brokenBarcode[i];
            if (color == '?')
            {
                continue;
            }

            var patternIndex = i % currentLength;
            if (pattern.ContainsKey(patternIndex) && pattern[patternIndex] != color)
            {
                return false;
            }

            pattern[patternIndex] = color;
        }

        return true;
    }

}
