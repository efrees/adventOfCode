using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCode2025.Grid;

namespace AdventOfCode2025.Solvers;

internal class Day09Solver : ISolver
{
    private const string Name = "Day 9";
    private const string InputFile = "day09input.txt";

    public void Solve()
    {
        Console.WriteLine(Name);
        var lines = Input.GetLinesFromFile(InputFile).ToList();

        Console.WriteLine($"Output (part 1): {GetPart1Answer(lines)}");
        Console.WriteLine($"Output (part 2): {GetPart2Answer(lines)}");
    }

    private static bool IsSample => InputFile.Contains("_sample");

    private static long GetPart1Answer(List<string> rows)
    {
        var points = rows.Select(row => row.Split(','))
            .Select(split => (Point2D)(long.Parse(split[0]), long.Parse(split[1])))
            .ToList();

        var maxArea = 0L;
        for (var i = 0; i < points.Count; i++)
        {
            for (var j = i + 1; j < points.Count; j++)
            {
                var area = (points[i].X - points[j].X + 1) * (points[i].Y - points[j].Y + 1);

                if (area < 0)
                {
                    area *= -1;
                }

                if (area > maxArea)
                {
                    maxArea = area;
                }
            }
        }

        return maxArea;
    }

    private static long GetPart2Answer(List<string> rows)
    {
        var points = rows.Select(row => row.Split(','))
            .Select(split => (Point2D)(long.Parse(split[0]), long.Parse(split[1])))
            .ToList();

        var boundaryPoints = new SparseGrid<char>();

        for (var i = 0; i < points.Count; i++)
        {
            var thisPoint = points[i];
            var nextPoint = points[(i + 1) % points.Count];

            if (nextPoint.X > thisPoint.X)
            {
                for (var x = thisPoint.X; x <= nextPoint.X; x++)
                {
                    SetCellUnlessSet(boundaryPoints, (x, thisPoint.Y - 1), 'L');
                    SetCellUnlessSet(boundaryPoints, (x, thisPoint.Y + 1), 'R');

                    boundaryPoints.SetCell((x, thisPoint.Y), 'M');
                }
            }
            else if (nextPoint.X < thisPoint.X)
            {
                for (var x = thisPoint.X; x >= nextPoint.X; x--)
                {
                    SetCellUnlessSet(boundaryPoints, (x, thisPoint.Y + 1), 'L');
                    SetCellUnlessSet(boundaryPoints, (x, thisPoint.Y - 1), 'R');

                    boundaryPoints.SetCell((x, thisPoint.Y), 'M');
                }
            }
            else if (nextPoint.Y > thisPoint.Y)
            {
                for (var y = thisPoint.Y; y <= nextPoint.Y; y++)
                {
                    SetCellUnlessSet(boundaryPoints, (thisPoint.X + 1, y), 'L');
                    SetCellUnlessSet(boundaryPoints, (thisPoint.X - 1, y), 'R');

                    boundaryPoints.SetCell((thisPoint.X, y), 'M');
                }
            }
            else
            {
                for (var y = thisPoint.Y; y >= nextPoint.Y; y--)
                {
                    SetCellUnlessSet(boundaryPoints, (thisPoint.X - 1, y), 'L');
                    SetCellUnlessSet(boundaryPoints, (thisPoint.X + 1, y), 'R');

                    boundaryPoints.SetCell((thisPoint.X, y), 'M');
                }
            }
        }

        // Console.WriteLine(boundaryPoints.RenderAsString(c => c == default ? '.' : c, 10000, 5000));

        var exteriorSide = Enumerable
            .Range(0, (int)boundaryPoints.xMax)
            .Select(x => boundaryPoints.GetCell((x, boundaryPoints.yMin)))
            .First(value => value is 'L' or 'R');

        var maxArea = 0L;
        for (var i = 0; i < points.Count; i++)
        {
            for (var j = i + 1; j < points.Count; j++)
            {
                var area = ComputeArea(points[i], points[j]);
                if (area > maxArea)
                {
                    var hasExteriorPoints = boundaryPoints
                        .GetAllCells()
                        .Any(pair =>
                            pair.Value == exteriorSide
                            && IsInRectangle(pair.Coordinates, points[i], points[j])
                        );

                    if (!hasExteriorPoints)
                    {
                        maxArea = area;
                    }
                }
            }
        }

        // < 2984160956
        return maxArea;
    }

    private static long ComputeArea(Point2D point1, Point2D point2)
    {
        var area = (point1.X - point2.X + 1) * (point1.Y - point2.Y + 1);

        if (area < 0)
        {
            area *= -1;
        }

        return area;
    }

    private static bool IsInRectangle(Point2D queryPoint, Point2D cornerOne, Point2D cornerTwo)
    {
        var xMin = Math.Min(cornerOne.X, cornerTwo.X);
        var xMax = Math.Min(cornerOne.X, cornerTwo.X);
        var yMin = Math.Min(cornerOne.Y, cornerTwo.Y);
        var yMax = Math.Max(cornerOne.Y, cornerTwo.Y);
        return xMin <= queryPoint.X
            && queryPoint.X <= xMax
            && yMin <= queryPoint.Y
            && queryPoint.Y <= yMax;
    }

    private static void SetCellUnlessSet(SparseGrid<char> grid, Point2D coords, char newValue)
    {
        newValue = grid.GetCell(coords, newValue);
        grid.SetCell(coords, newValue);
    }
}
