class d01 : baseD
{
    public void Run()
    {
        var lines = File.ReadLines(@"..\..\..\inputs\01.txt").Select(x => x.ToInt32()).GroupBy(x => x);

		long part1 = lines.OrderByDescending(x => x.Count()).Distinct().Take(3).Aggregate(1, (res, x) => res *= x.Key);
        Console.WriteLine(part1);

		long part2 = lines.OrderBy          (x => x.Count()).Distinct().Take(3).Aggregate(1, (res, x) => res *= x.Key);
        Console.WriteLine(part2);
    }
}
