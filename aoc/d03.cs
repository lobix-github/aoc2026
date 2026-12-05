class d03 : baseD
{
    public void Run()
    {
        var trees = new HashSet<CPoint>();
        var lines = File.ReadLines(@"..\..\..\inputs\03.txt").ToArray();
		for (int y = 0; y < lines.Count(); y++)
		{
			var line = lines[y];
			for (int x = 0; x < line.Count(); x++)
			{
				if (line[x] == '#')
				{
					trees.Add(new CPoint(x, y));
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
				if (trees.Contains(new CPoint(tree.X + dist, tree.Y))
					&& trees.Contains(new CPoint(tree.X + dist, tree.Y + dist))
					&& trees.Contains(new CPoint(tree.X, tree.Y + dist)))
				{
					count++;
				}
			}
		}

		Console.WriteLine(count);

		count = 0;
		var disctinctTrees = new HashedHashSet<HashSet<CPoint>>();
		for (int i = 0; i < trees.Count - 1; i++)
		{
			var tree = trees.ElementAt(i);
			for (int j = i + 1; j < trees.Count; j++)
			{
				var other = trees.ElementAt(j);
				var distX = other.X - tree.X;
				var distY = other.Y - tree.Y;
				var tree3 = new CPoint(tree.X - distY, tree.Y + distX);
				var tree4 = new CPoint(tree3.X + distX, tree3.Y + distY);
				if (trees.Contains(tree3)
					&& trees.Contains(tree4))
				{
					var hs = new HashSet<CPoint> { tree, other, tree3, tree4 }.OrderBy(x => x.Y).ThenBy(x => x.X).ToHashSet();
					if (disctinctTrees.Any(ds => !ds.Except(hs).Any()))
					{
						continue;
					}

					disctinctTrees.Add(hs);
				}
			}
		}
	
		Console.WriteLine(disctinctTrees.Count);
	}
}
