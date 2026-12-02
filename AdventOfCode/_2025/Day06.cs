using MoreLinq;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using static AdventOfCode._2025.Day02;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdventOfCode._2025;

public class Day06
{

    private readonly string[] _input;
    private readonly string[][] numbers;

    public Day06()
    {
        _input = File.ReadAllLines("C:\\Users\\mdegraux\\source\\repos\\mdegrauxTP\\AdventOfCode\\AdventOfCode\\Inputs\\2025\\Day6.txt");
        numbers = _input.Select(x => Regex.Replace(x, @"\s+", " ").Split(" ")).ToArray();
    }

    public ValueTask<string> Solve_1()
    {
        BigInteger result = 0;

        for(int i = 0; i < numbers.First().Length; i++) 
        {
            var op = numbers.Last()[i];
            BigInteger subResult = 0;
            for(int j = 0; j < numbers.Length -1; j++)
            {
                if (j == 0) {
                    subResult = int.Parse(numbers[j][i]);
                    continue;
                }
                subResult = ApplyOperator(subResult, int.Parse(numbers[j][i]), op);
            }

            result += subResult;
        }

        
        return new(result.ToString());
    }

    BigInteger ApplyOperator(BigInteger left, int right, string op)
    {
        return op switch
        {
            "+" => left + right,
            "-" => left - right,
            "*" => left * right,
            "/" => left / right,
            _ => throw new InvalidOperationException($"Unknown operator {op}")
        };
    }



    public ValueTask<string> Solve_2()
    {
        BigInteger result = 0;

        for (int i = 0; i < numbers.First().Length; i++)
        {
            var op = numbers.Last()[i];
            BigInteger subResult = 0;
            
            var column = numbers.Select(row => row[i]).ToList();
            var maxLenghtColumn = column.Max(x => x.Length);
            var formattedColumn = column.SkipLast(1).Select(c => c.PadLeft(maxLenghtColumn, ' '));

            for (int j = 0; j < maxLenghtColumn ; j++)
            {
                var value = formattedColumn.Select(x => x[j]);
                var valueString = string.Join("", value);
                var valueInt = int.Parse(valueString.Trim());
                if (j == 0)
                {
                    subResult = valueInt;
                    continue;
                }
                else
                {
                    subResult = ApplyOperator(subResult, valueInt, op);
                }
            }
            
            result += subResult;
        }

        return new(result.ToString());
    }

 }