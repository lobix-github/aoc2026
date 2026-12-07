class d07 : baseD
{
    public void Run()
    {
        var lines = File.ReadLines(@"..\..\..\inputs\07.txt").ToArray();
		
		var ops = new Dictionary<string, (object x, object y, string op, string rel)>();
		foreach (var line in lines)
		{
			var parts = line.Split(' ');
			
			if (parts[2] == "at")
			{
				var xy = parts[3].Split(',');
				var x = int.Parse(xy[0]);
				var y = int.Parse(xy[1]);
				ops[parts[0]] = (x, y, "at", null);
			}
			else if (parts[2] == "between")
			{
				var a = parts[3]; 
				var b = parts[5];
				ops[parts[0]] = (a, b, "between", null);
			}
			else
			{
				var from = parts[4];
				var xy = parts[2].Split(',');
				var x = int.Parse(xy[0]);
				var y = int.Parse(xy[1]);
				ops[parts[0]] = (x, y, "from", from);
			}
		}
		
		var shovel = ops["SHOVEL"];
		var _xy = GetXY(shovel);

		(int x, int y) GetXY((object x, object y, string op, string rel) arg)
		{
			if (arg.op == "at")
			{
				return ((int)arg.x, (int)arg.y);
			}
			else if (arg.op == "between")
			{
				var a = GetXY(ops[(string)arg.x]);
				var b = GetXY(ops[(string)arg.y]);
				return ((a.x + b.x) / 2, (a.y + b.y) / 2);
			}
			else //if (arg.op == "from")
			{
				var rel = GetXY(ops[(string)arg.rel]);
				return (rel.x + (int)arg.x, rel.y + (int)arg.y);
			}
		}

		Console.WriteLine(_xy.x + "," + _xy.y);
	}
}
