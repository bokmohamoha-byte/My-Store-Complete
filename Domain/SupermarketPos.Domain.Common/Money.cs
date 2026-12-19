using System;

namespace SupermarketPos.Domain.Common;

public static class Money
{
	public const string CurrencyCode = "DZD";

	public const string CurrencySymbol = "دج";

	public static decimal Round2(decimal value)
	{
		return Math.Round(value, 2, MidpointRounding.AwayFromZero);
	}
}
