using System;
using System.Globalization;
using System.Windows.Data;

namespace SupermarketPos.Wpf.Common;

public sealed class InitialsConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
	{
		string text = ((value as string) ?? string.Empty).Trim();
		if (text.Length == 0)
		{
			return "?";
		}
		string[] array = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		return ((array.Length >= 2) ? $"{array[0][0]}{array[1][0]}" : text.Substring(0, Math.Min(2, text.Length))).ToUpper(CultureInfo.CurrentCulture);
	}

	public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
