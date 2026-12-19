using System.Globalization;

namespace SupermarketPos.Wpf.Common;

public static class MoneyText
{
	private static readonly CultureInfo Ar = CultureInfo.GetCultureInfo("ar-DZ");

	public static string Format(decimal value)
	{
		return value.ToString("N2", Ar) + " دج";
	}

	public static string Qty(decimal qty, bool weighed)
	{
		if (!weighed)
		{
			return qty.ToString("0", Ar);
		}
		return qty.ToString("0.000", Ar);
	}
}
