using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SupermarketPos.Wpf.Common;

public sealed class CategoryColorConverter : IValueConverter
{
	public static readonly Color[] Palette = new Color[8]
	{
		Color.FromRgb(239, 68, 68),
		Color.FromRgb(139, 92, 246),
		Color.FromRgb(236, 72, 153),
		Color.FromRgb(245, 158, 11),
		Color.FromRgb(16, 185, 129),
		Color.FromRgb(59, 130, 246),
		Color.FromRgb(20, 184, 166),
		Color.FromRgb(249, 115, 22)
	};

	public static Brush Brush(int key)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(Palette[(key % Palette.Length + Palette.Length) % Palette.Length]);
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	public object Convert(object value, Type targetType, object? parameter, CultureInfo culture)
	{
		return Brush((value is int num) ? num : 0);
	}

	public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotSupportedException();
	}
}
