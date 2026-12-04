using AdventOfCode2026.Grid;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026.Solvers;

internal class Day03Solver : ISolver
{
    private const string Name = "Day 3";
    private const string InputFile = "day03input.txt";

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
        var squareCount = 0;
        for (var r = 0; r < lines.Count; r++)
        {
            for (var c = 0; c < lines[r].Length; c++)
            {
                if (!IsTree(lines, r, c))
                {
                    continue;
                }

                //potential top-left corner
                for (var size = 1; size + c < lines[r].Length && size + r < lines.Count; size++)
                {
                    if (IsTree(lines, r + size, c)
                        && IsTree(lines, r, c + size)
                        && IsTree(lines, r + size, c + size))
                    {
                        squareCount++;
                    }
                }
            }
        }
        return squareCount;
    }

    private static long GetPart2Answer(List<string> lines)
    {
        var squareCount = 0;
        var grid = SparseGrid<char>.Parse(lines, c => c);

        var treeLocations = grid.GetAllCells()
            .Where(cell => cell.Value == '#')
            .Select(cell => cell.Coordinates)
            .ToList();
        foreach (var topLeftTree in treeLocations)
        {
            foreach (var nextTreeCandidate in treeLocations.Where(point => point.X > topLeftTree.X && point.Y >= topLeftTree.Y))
            {
                var edgeVector = nextTreeCandidate.Subtract(topLeftTree);

                //Need two more corners with the same step size and 90 degree turns
                var stepToNextCorner = edgeVector.Rotate90AroundOrigin();
                var thirdCornerLocation = nextTreeCandidate.Add(stepToNextCorner);
                var fourthCornerLocation = thirdCornerLocation.Add(stepToNextCorner.Rotate90AroundOrigin());

                if (grid.GetCell(thirdCornerLocation) == '#'
                    && grid.GetCell(fourthCornerLocation) == '#')
                {
                    squareCount++;
                }
            }
        }
        return squareCount;
    }

    private static bool IsTree(List<string> lines, int row, int col) => lines[row][col] == '#';
}
