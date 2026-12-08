class d08 : baseD
{
    public void Run()
    {
        var lines = File.ReadLines(@"..\..\..\inputs\08.txt").ToArray();
		var seed = lines[0].Split(':')[1].Trim();
		var start = lines[1].Split(':')[1].Trim().ToInt32();
		var length = lines[2].Split(':')[1].Trim().ToInt32();

		for (int i = 1; i < start; i++)
		{
			var idx = i - 1 + i - 1;
			for (int j = idx, k = i; k > 0; k--, idx--)
			{
				seed += seed[idx];
			}

			if (seed.Length > start + length)
			{
				break;
			}
		}

		var res = seed.Substring(start - 1, length);
		Console.WriteLine(res);
	}
}
