using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace HeCaiHPG.Services;

public class HpgItem
{
	public string Id { get; set; }
	public string Ext { get; set; }
	public string Name { get; set; }
	public string Rel { get; set; }
	public string Group { get; set; }
	public long Size { get; set; }
}

public class HpgManifest
{
	public int Count { get; set; }
	public List<HpgItem> Items { get; set; } = new List<HpgItem>();
}

public static class HpgData
{
	private static HpgManifest _cache;

	public const string GroupPlan = "方案目录";
	public const string GroupRecord = "HPG数据";
	public const string GroupAttr = "HPG";
	public const string GroupFormula = "HPG_FM";
	public const string GroupMagic = "自定幻方组";
	public const string GroupRule = "规律参数";

	public static async Task<HpgManifest> GetManifestAsync()
	{
		if (_cache != null)
		{
			return _cache;
		}
		using (System.IO.Stream stream = await FileSystem.OpenAppPackageFileAsync("hpg/manifest.json"))
		using (System.IO.StreamReader reader = new System.IO.StreamReader(stream))
		{
			string json = await reader.ReadToEndAsync();
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			};
			_cache = JsonSerializer.Deserialize<HpgManifest>(json, options) ?? new HpgManifest();
		}
		return _cache;
	}

	public static async Task<List<HpgItem>> GetGroupAsync(params string[] groups)
	{
		HpgManifest manifest = await GetManifestAsync();
		return manifest.Items.Where((HpgItem x) => groups.Contains(x.Group))
			.OrderBy((HpgItem x) => x.Name)
			.ToList();
	}

	public static async Task<string> ReadTextAsync(HpgItem item)
	{
		string path = "hpg/" + item.Id + item.Ext;
		using (System.IO.Stream stream = await FileSystem.OpenAppPackageFileAsync(path))
		using (System.IO.StreamReader reader = new System.IO.StreamReader(stream))
		{
			return await reader.ReadToEndAsync();
		}
	}
}
