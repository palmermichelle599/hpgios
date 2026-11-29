using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HeCaiHPG.Services;

/// <summary>一条属性定义：名称、模数、属性值列表、号码→属性映射（号码 1..49）。</summary>
public class AttrDef
{
	public string Name { get; set; }
	public int Mod { get; set; }
	public List<string> Values { get; set; } = new List<string>();
	/// <summary>mapping[n-1] = 号码 n 对应的属性值序号（1 起），0/越界表示无。</summary>
	public List<int> Mapping { get; set; } = new List<int>();

	public string ValueOf(int number)
	{
		if (number < 1 || number > Mapping.Count)
		{
			return "";
		}
		int idx = Mapping[number - 1];
		if (idx < 1 || idx > Values.Count)
		{
			return "";
		}
		return Values[idx - 1];
	}

	public List<int> NumbersOf(string value)
	{
		List<int> result = new List<int>();
		int idx = Values.IndexOf(value);
		if (idx < 0)
		{
			return result;
		}
		int target = idx + 1;
		for (int n = 1; n <= Mapping.Count && n <= 49; n++)
		{
			if (Mapping[n - 1] == target)
			{
				result.Add(n);
			}
		}
		return result;
	}
}

public static class AttrTable
{
	private static List<AttrDef> _cache;
	private static readonly Regex HeadPattern = new Regex(@"(?<name>[^\|\[]+)\[模(?<mod>\d+)\]", RegexOptions.Compiled);

	public static async Task<List<AttrDef>> GetAsync()
	{
		if (_cache != null)
		{
			return _cache;
		}
		HpgManifest manifest = await HpgData.GetManifestAsync();
		HpgItem file = manifest.Items.FirstOrDefault((HpgItem x) => x.Name == "软件内置属性");
		List<AttrDef> list = new List<AttrDef>();
		if (file != null)
		{
			string text = await HpgData.ReadTextAsync(file);
			foreach (string raw in text.Replace("\r\n", "\n").Split('\n'))
			{
				AttrDef def = ParseLine(raw);
				if (def != null)
				{
					list.Add(def);
				}
			}
		}
		_cache = list;
		return _cache;
	}

	/// <summary>解析 "单特类[模49]|01,02,…|1,2,…" 一行。</summary>
	public static AttrDef ParseLine(string raw)
	{
		string line = (raw ?? "").Trim();
		if (line.Length == 0)
		{
			return null;
		}
		string[] parts = line.Split('|');
		if (parts.Length < 3)
		{
			return null;
		}
		Match m = HeadPattern.Match(parts[0]);
		if (!m.Success)
		{
			return null;
		}
		AttrDef def = new AttrDef();
		def.Name = m.Groups["name"].Value.Trim();
		def.Mod = int.Parse(m.Groups["mod"].Value);
		def.Values = parts[1].Split(',').Select((string s) => s.Trim()).Where((string s) => s.Length > 0).ToList();
		foreach (string s in parts[2].Split(','))
		{
			if (int.TryParse(s.Trim(), out int v))
			{
				def.Mapping.Add(v);
			}
		}
		return def.Values.Count > 0 ? def : null;
	}
}
