using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace SupermarketPos.Wpf.Common;

public sealed class PathToImageConverter : IValueConverter
{
	public object? Convert(object value, Type targetType, object? parameter, CultureInfo culture)
	{
		string text = value as string;
		if (string.IsNullOrWhiteSpace(text) || !File.Exists(text))
		{
			return null;
		}
		try
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.UriSource = new Uri(text, UriKind.Absolute);
			bitmapImage.DecodePixelWidth = 220;
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			return bitmapImage;
		}
		catch
		{
			return null;
		}
	}

	public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
