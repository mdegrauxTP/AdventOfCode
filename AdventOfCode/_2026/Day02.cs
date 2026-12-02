using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode._2026;

public class Day02
{
    private readonly List<char> _input;

    private string Couleurs = "roygbv";

    public Day02()
    {
        //roygbv
        _input = File.ReadLines("C:\\Users\\mdegraux\\source\\repos\\mdegrauxTP\\AdventOfCode\\AdventOfCode\\Inputs\\2026\\input2.txt").First().ToList();             
    }

    public ValueTask<string> Solve_1()
    {
        var currentPos = 'r';
        int travelDistance = 0;
        foreach (var input in _input)
        {
            var distance = DistanceAvant(currentPos, input);
            travelDistance += distance;
            currentPos = input;
        }

        return new(travelDistance.ToString());
    }

    int DistanceAvant(char from, char to)
    {
        int i = Couleurs.IndexOf(from);
        int j = Couleurs.IndexOf(to);
        if (i < 0 || j < 0) throw new ArgumentException("Caractère absent de la séquence");
        var result = (j - i + Couleurs.Length) % Couleurs.Length;
        return result == 0 ? 6 : result;
    }

    public ValueTask<string> Solve_2()
    {
        var group = _input.GroupBy(x => x).Select(x => (x.Key, x.Count())).ToList();
        var resultX = group.Where(x => x.Key == 'r').FirstOrDefault().Item2 * 6;
        var resultV = group.Where(x => x.Key == 'v').FirstOrDefault().Item2 == 0 ? 0 : group.Where(x => x.Key == 'v').FirstOrDefault().Item2 * 6 - 1;
        var resultB = group.Where(x => x.Key == 'b').FirstOrDefault().Item2 == 0 ? 0 : group.Where(x => x.Key == 'b').FirstOrDefault().Item2 * 6 - 1;
        var resultG = group.Where(x => x.Key == 'g').FirstOrDefault().Item2 == 0 ? 0 : group.Where(x => x.Key == 'g').FirstOrDefault().Item2 * 6 - 1;
        var resultY = group.Where(x => x.Key == 'y').FirstOrDefault().Item2 == 0 ? 0 : group.Where(x => x.Key == 'y').FirstOrDefault().Item2 * 6 - 1;
        var resultO = group.Where(x => x.Key == 'o').FirstOrDefault().Item2 == 0 ? 0 : group.Where(x => x.Key == 'o').FirstOrDefault().Item2 * 6 - 1;

        var result = resultX + resultV + resultB + resultG + resultY + resultO - (Couleurs.Length - group.Count());

        return new(result.ToString());
    }        
}
