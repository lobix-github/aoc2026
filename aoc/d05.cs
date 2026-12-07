using System.Collections.Concurrent;

class d05 : baseD
{
    public void Run()
    {
        var tokens = File.ReadAllText(@"..\..\..\inputs\05.txt").Split(' ').Select(x => x.Trim('[', ']')).ToArray();

        var comb0 = GetVariationsWithRepetition(tokens, 0).ToArray();
		var comb1 = GetVariationsWithRepetition(tokens, 1).ToArray();
        var comb2 = GetVariationsWithRepetition(tokens, 2).ToArray();
        var comb3 = GetVariationsWithRepetition(tokens, 3).ToArray();

		var counts = new HashSet<int>();

		foreach (var comb in comb0.Concat(comb1).Concat(comb2).Concat(comb3))
		{
			string cur = "0";
			for (int i = 0; i < comb.Count; i++)
			{
				cur = ParseTokens(comb[i], cur);
			}
			counts.Add(ToInt(cur));
		}

		string ParseTokens(string token, string cur)
		{
			if (cur == "0" && new[] { '*', '/', 'o', 'b' }.Contains(token[0])) return "0";

			if (token[0] == '*') return (ToInt(cur) * ToInt(token.Substring(1))).ToString();
			if (token[0] == '/') return (ToInt(cur) / ToInt(token.Substring(1))).ToString();
			if (token[0] == 'o') return Convert.ToString(ToInt(cur), 8);
			if (token[0] == 'b') return cur.Length > 1 ? cur[..^1] : "0";
			if (token.Contains("->"))
			{
				var what = token.Split("->")[0];
				var with = token.Split("->")[1];
				return cur.Replace(what, with);
			}

			return cur == "0" ? token : cur + token;
		}

		Console.WriteLine(counts.Sum());
	}
}
