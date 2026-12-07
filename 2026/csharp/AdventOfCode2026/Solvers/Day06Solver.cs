using AdventOfCode2026.Grid;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;

namespace AdventOfCode2026.Solvers;

internal class Day06Solver : ISolver
{
    private const string Name = "Day 6";
    private const string InputFile = "day06input.txt";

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
        Dictionary<int, HashSet<int>> adjacency = ParseAdjacencyMap(lines);

        var positions = FillPositions(adjacency);
        var middleCoord = (int)Math.Sqrt(adjacency.Count) / 2;
        return positions.First(x => x.Value == (middleCoord, middleCoord)).Key;
    }

    private static string GetPart2Answer(List<string> lines)
    {
        Dictionary<int, HashSet<int>> adjacency = ParseAdjacencyMap(lines);
        var positions = FillPositions(adjacency);

        var queryNumber = 2026; //7 for sample
        var targets = new Dictionary<int, Point2D>
        {
            //sample targets
            //[1] = (11, 20),
            //[2] = (10, 22),
            //[3] = (12, 20)
            [1] = (47, 30),
            [2] = (29, 59),
            [3] = (56, 35)
        };

        var flipXY = false;
        var rotations = 0;
        var targetVector = targets[2].Subtract(targets[1]);
        var currentVector = positions[2].Subtract(positions[1]);
        while (rotations < 4 && currentVector != targetVector)
        {
            rotations++;
            currentVector = currentVector.Rotate90AroundOrigin();
        }

        if (currentVector != targetVector)
        {
            flipXY = true;
            currentVector = positions[2].Subtract(positions[1]);
            currentVector = (currentVector.Y, currentVector.X);
            rotations = 0;

            while (rotations < 4 && currentVector != targetVector)
            {
                rotations++;
                currentVector = currentVector.Rotate90AroundOrigin();
            }
        }

        var onePosition = positions[1];
        var queryPosition = positions[queryNumber];

        if (flipXY)
        {
            onePosition = (onePosition.Y, onePosition.X);
            queryPosition = (queryPosition.Y, queryPosition.X);
        }

        while(rotations-- > 0)
        {
            onePosition = onePosition.Rotate90AroundOrigin();
            queryPosition = queryPosition.Rotate90AroundOrigin();
        }

        var translation = targets[1].Subtract(onePosition);

        queryPosition = queryPosition.Add(translation);

        return $"{queryPosition.X},{queryPosition.Y}";
    }

    private static Dictionary<int, HashSet<int>> ParseAdjacencyMap(List<string> lines)
    {
        var adjacency = new Dictionary<int, HashSet<int>>();
        foreach (var line in lines)
        {
            var split = line.Split('-');
            if (split.Length < 2)
            {
                continue;
            }

            var from = int.Parse(split[0]);
            var toList = split[1].Split(',').Select(int.Parse).ToList();
            foreach (var to in toList)
            {
                adjacency[from] = adjacency.GetValueOrDefault(from, []);
                adjacency[from].Add(to);

                adjacency[to] = adjacency.GetValueOrDefault(to, []);
                adjacency[to].Add(from);
            }
        }

        return adjacency;
    }

    private static Dictionary<int, Point2D> FillPositions(Dictionary<int, HashSet<int>> adjacency)
    {
        var firstCorner = adjacency.First(pair => pair.Value.Count == 2).Key;
        Dictionary<int, Point2D> positions = new()
        {
            [firstCorner] = (0, 0)
        };
        HashSet<int> visited = [firstCorner];
        Queue<int> frontier = new(adjacency[firstCorner]);
        while (frontier.Any())
        {
            var next = frontier.Dequeue();
            if (visited.Contains(next)) continue;

            visited.Add(next);
            var nextConnections = adjacency[next];

            // Should be able to assume we've visited the nodes to the top and left,
            // so if there's only one, we're on the edge.
            var alreadyPlaced = nextConnections.Intersect(visited).ToList();
            if (alreadyPlaced is [var singleConnection])
            {
                var adjacentCoords = positions[singleConnection];
                if (!positions.Values.Contains(adjacentCoords.GetEastNeighbor()))
                {
                    positions[next] = adjacentCoords.GetEastNeighbor();
                }
                else
                {
                    positions[next] = adjacentCoords.GetSouthNeighbor();
                }
            }
            else if (alreadyPlaced is [var firstConnection, var secondConnection])
            {
                var firstCoords = positions[firstConnection];
                var secondCoords = positions[secondConnection];
                positions[next] = new Point2D(
                    Math.Max(firstCoords.X, secondCoords.X),
                    Math.Max(firstCoords.Y, secondCoords.Y)
                );
            }
            else
            {
                Debugger.Break(); // Unexpected case
            }

            foreach (var neighbor in nextConnections.Except(visited))
            {
                frontier.Enqueue(neighbor);
            }
        }

        return positions;
    }
}
