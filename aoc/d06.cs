using Utilities.Graph;

class d06 : baseD
{
    public void Run()
    {
        var lines = File.ReadLines(@"..\..\..\inputs\06.txt").ToArray();
		
		var lights = new Dictionary<int, HashSet<int>>();
		foreach (var line in lines)
		{
			var parts = line.Split('-');

			var id = int.Parse(parts[0]);
			var to = parts[1].Split(',').Select(x => x.ToInt32()).ToHashSet();
			if (!lights.ContainsKey(id))
			{
				lights[id] = new HashSet<int>();
			}
			lights[id].UnionWith(to);
			foreach (var t in to)
			{
				if (!lights.ContainsKey(t))
				{
					lights[t] = new HashSet<int>();
				}
				lights[t].Add(id);
			}
		}

		var corners = lights.Where(x => x.Value.Count == 2).ToList();
		var edges = lights.Where(x => x.Value.Count == 3).ToList();

		var paths = GraphHelper.DijkstraUnweighted(corners[0].Key, lights);
		var nearCorners = paths.Where(x => corners.Any(c => c.Key == x.Key)).OrderBy(x => x.Value).Where(x => x.Value > 0).Take(2).ToList();
		var farCorner = paths.Where(x => corners.Any(c => c.Key == x.Key)).OrderByDescending(x => x.Value).Where(x => x.Value > 0).First();
		var mid = nearCorners[0].Value / 2;
		var nearestMids = paths.Where(x => edges.Any(c => c.Key == x.Key) && x.Value == mid).ToList();
		
		paths = GraphHelper.DijkstraUnweighted(farCorner.Key, lights);
		var farestMids = paths.Where(x => edges.Any(c => c.Key == x.Key) && x.Value == mid).ToList();
		
		var mids1 = GraphHelper.DijkstraUnweighted(nearestMids[0].Key, lights);
		var mids2 = GraphHelper.DijkstraUnweighted(nearestMids[1].Key, lights);
		var mids3 = GraphHelper.DijkstraUnweighted(farestMids[0].Key, lights);
		var mids4 = GraphHelper.DijkstraUnweighted(farestMids[1].Key, lights);

		var res1 = mids1.Where(x => x.Value == mid).Select(x => x.Key).ToArray();
		var res2 = mids2.Where(x => x.Value == mid).Select(x => x.Key).ToArray();
		var res3 = mids3.Where(x => x.Value == mid).Select(x => x.Key).ToArray();
		var res4 = mids4.Where(x => x.Value == mid).Select(x => x.Key).ToArray();
		var res = res1.Intersect(res2).Intersect(res3).Intersect(res4).Single();

		Console.WriteLine(res);
	}
}
