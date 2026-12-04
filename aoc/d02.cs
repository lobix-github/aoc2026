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

        var rearrange = "";
        idx = 0;
		len = 0;
        var lastChar = 'r';
		while (input.Any())
        {
			var from = path.IndexOf(lastChar);
			(var dist, var lastIdx) = takeFurthest(from);
            len += dist;
			lastChar = path[lastIdx];
			rearrange += lastChar;
            input = input.Remove(input.IndexOf(lastChar), 1);
		}

        (int, int) takeFurthest(int from)
        {
			for (int i = 0; i < path.Length; i++)
			{
				var idx = from - i;
				if (idx < 0)
				{
					idx += path.Length;
				}
				if (input.Contains(path[idx]))
				{
					return (i  == 0 ? 6 : 6 - i, idx);
				}
			}

			throw new Exception("Should not happen");
		}

		Console.WriteLine(len);
	}
}
