using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;

namespace SupermarketPos.Wpf.Common;

public sealed class HasImageToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
	{
		return (!(value is string text) || string.IsNullOrWhiteSpace(text) || !File.Exists(text)) ? Visibility.Collapsed : Visibility.Visible;
	}

	public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
