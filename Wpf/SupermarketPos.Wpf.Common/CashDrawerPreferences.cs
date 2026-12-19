using System;
using System.IO;
using System.Text.Json;

namespace SupermarketPos.Wpf.Common;

public sealed record CashDrawerPreferences(bool OpenAfterCashSale)
{
	private static string PathName
	{
		get
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SupermarketPos");
			Directory.CreateDirectory(text);
			return Path.Combine(text, "cash-drawer.json");
		}
	}

	public static CashDrawerPreferences Read()
	{
		string pathName = PathName;
		if (!File.Exists(pathName))
		{
			return new CashDrawerPreferences(OpenAfterCashSale: false);
		}
		return JsonSerializer.Deserialize<CashDrawerPreferences>(File.ReadAllText(pathName)) ?? new CashDrawerPreferences(OpenAfterCashSale: false);
	}

	public static void Write(CashDrawerPreferences preferences)
	{
		File.WriteAllText(PathName, JsonSerializer.Serialize(preferences));
	}
}
