class d02 : baseD
{
    public void Run()
    {
        var input = File.ReadAllText(@"..\..\..\inputs\02.txt");
		var path = "roygbv";

        var len = 0;
        var idx = 0;
        for (int i = 0; i < input.Length; i++)
        {
            while (true)
            {
                idx++;
				idx %= path.Length;
                len++;
				if (input[i] == path[idx])
                {
					break;
                }
            }
        }

        Console.WriteLine(len);

		//long part2 = lines.OrderBy          (x => x.Count()).Distinct().Take(3).Aggregate(1, (res, x) => res *= x.Key);
  //      Console.WriteLine(part2);
    }
}
