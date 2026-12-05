using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode2026.Solvers;

internal class Day05Solver : ISolver
{
    private const string Name = "Day 5";
    private const string InputFile = "day05input.txt";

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
        var instructions = lines.First().Split(" ").Select(ParseInstruction).ToList();

        var choices = instructions.Count;
        var numberOfThreeButtonSequences = choices * choices * choices;
        var achievedValues = new HashSet<int>();
        foreach (var sequence in Enumerable.Range(0, numberOfThreeButtonSequences))
        {
            var screenValue = 0;
            screenValue = instructions[sequence % choices].Apply(screenValue);
            screenValue = instructions[(sequence / choices) % choices].Apply(screenValue);
            screenValue = instructions[(sequence / choices / choices) % choices].Apply(screenValue);

            achievedValues.Add(screenValue);
        }
        return achievedValues.Sum();
    }

    private static long GetPart2Answer(List<string> lines)
    {
        return 0;
    }

    private static MicrowaveInstruction ParseInstruction(string rawInstruction)
    {
        var prefix = rawInstruction[0..2];
        if (prefix == "[*")
        {
            return new MultiplyInstruction(int.Parse(rawInstruction[2..^1]));
        }
        else if (prefix == "[/")
        {
            return new DivideInstruction(int.Parse(rawInstruction[2..^1]));
        }
        else if (prefix == "[o")
        {
            return new OctalInstruction();
        }
        else if (prefix == "[b")
        {
            return new BackspaceInstruction();
        }
        else if (rawInstruction.Split("->") is [var first, var second])
        {
            return new ReplaceInstruction(
                int.Parse(first.TrimStart('[')),
                int.Parse(second.TrimEnd(']'))
            );
        }
        else
        {
            return new AppendInstruction(int.Parse(rawInstruction[1..^1]));
        }
        //    return rawInstruction switch
        //{
        //    ['[', '*', .. var digits, ']'] => new MultiplyInstruction(int.Parse(digits)),
        //    ['[', '/', .. var digits, ']'] => new DivideInstruction(int.Parse(digits)),
        //    ['[', 'o', .. ] => new OctalInstruction(),
        //    ['[', 'b', ..] => new BackspaceInstruction(),
        //    [.., '-', '>', ..] => 
        //};
    }

    private abstract class MicrowaveInstruction
    {
        public abstract int Apply(int ScreenValue);
    }

    private class AppendInstruction(int Value) : MicrowaveInstruction
    {
        public override int Apply(int ScreenValue)
        {
            return ScreenValue * 10 + Value; //Only supports 1 digit today.
        }
    }

    private class MultiplyInstruction(int Factor) : MicrowaveInstruction
    {
        public override int Apply(int ScreenValue)
        {
            return ScreenValue * Factor;
        }
    }

    private class DivideInstruction(int Divisor) : MicrowaveInstruction
    {
        public override int Apply(int ScreenValue)
        {
            return ScreenValue / Divisor;
        }
    }

    private class ReplaceInstruction(int From, int To) : MicrowaveInstruction
    {
        public override int Apply(int ScreenValue)
        {
            var updatedScreenText = ScreenValue.ToString().Replace(From.ToString(), To.ToString());
            return int.Parse(updatedScreenText);
        }
    }

    private class OctalInstruction() : MicrowaveInstruction
    {
        public override int Apply(int ScreenValue)
        {
            var octalDigits = Convert.ToString(ScreenValue, 8);
            return int.Parse(octalDigits);
        }
    }

    private class BackspaceInstruction() : MicrowaveInstruction
    {
        public override int Apply(int ScreenValue)
        {
            return ScreenValue / 10;
        }
    }
}

