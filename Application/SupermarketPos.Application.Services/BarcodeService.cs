using System;
using System.Linq;
using System.Text;
using SupermarketPos.Application.Abstractions;

namespace SupermarketPos.Application.Services;

public sealed class BarcodeService : IBarcodeService
{
	public string Normalize(string raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(raw.Length);
		foreach (char c in raw)
		{
			if (!char.IsControl(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString().Trim();
	}

	public bool IsWeightBarcode(string code)
	{
		if (!string.IsNullOrEmpty(code) && code.Length == 13 && code[0] == '2')
		{
			return code.All(char.IsDigit);
		}
		return false;
	}

	public WeightBarcode? ParseWeight(string code)
	{
		if (!IsWeightBarcode(code))
		{
			return null;
		}
		if (Ean13CheckDigit(code.Substring(0, 12)) != code[12] - 48)
		{
			return null;
		}
		string plu = code.Substring(2, 5);
		decimal num = (decimal)int.Parse(code.Substring(7, 5)) / 1000m;
		if (num <= 0m)
		{
			return null;
		}
		return new WeightBarcode(plu, num);
	}

	public int Ean13CheckDigit(string twelveDigits)
	{
		if (twelveDigits == null || twelveDigits.Length != 12 || !twelveDigits.All(char.IsDigit))
		{
			throw new ArgumentException("Exactly 12 digits are required.", "twelveDigits");
		}
		int num = 0;
		for (int i = 0; i < 12; i++)
		{
			int num2 = twelveDigits[i] - 48;
			num += ((i % 2 == 0) ? num2 : (num2 * 3));
		}
		return (10 - num % 10) % 10;
	}
}
