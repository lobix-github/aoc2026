class d03 : baseD
{
    public void Run()
    {
        var trees = new HashSet<DPoint>();
        var lines = File.ReadLines(@"..\..\..\inputs\03.txt").ToArray();
		for (int y = 0; y < lines.Count(); y++)
		{
			var line = lines[y];
			for (int x = 0; x < line.Count(); x++)
			{
				if (line[x] == '#')
				{
					trees.Add(new DPoint(x, y));
				}
			}
		}

		var count = 0;
		trees = trees.OrderBy(x => x.Y).ThenBy(x => x.X).ToHashSet();
		foreach (var tree in trees)
		{
			var rights = trees.Where(x => x.Y == tree.Y && x.X > tree.X).ToList();
			foreach (var right in rights)
			{
				var dist = right.X - tree.X;
				if (trees.Contains(new DPoint(tree.X + dist, tree.Y))
					&& trees.Contains(new DPoint(tree.X + dist, tree.Y + dist))
					&& trees.Contains(new DPoint(tree.X, tree.Y + dist)))
				{
					count++;
				}
			}
		}

		Console.WriteLine(count);
    }
}
