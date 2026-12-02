using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode._2026;

public class Day01
{
    private readonly List<string> _input;

    public Day01()
    {
        _input = File.ReadAllLines("C:\\Users\\mdegraux\\source\\repos\\mdegrauxTP\\AdventOfCode\\AdventOfCode\\Inputs\\2026\\input.txt").Select(l => l).ToList();
    }

    public ValueTask<string> Solve_1()
    {        
        var MostCommunIds = _input.GroupBy(l => l).OrderByDescending(x => x.Count()).Take(3);

        long product = 1;
        foreach (var id in MostCommunIds) product *= int.Parse(id.Key);
        return new(product.ToString());
    }
    
    public ValueTask<string> Solve_2()
    {
        var MostCommunIds = _input.GroupBy(l => l).OrderBy(x => x.Count()).Take(3);

        long product = 1;
        foreach (var id in MostCommunIds) product *= int.Parse(id.Key);
        return new(product.ToString());
    }
}
