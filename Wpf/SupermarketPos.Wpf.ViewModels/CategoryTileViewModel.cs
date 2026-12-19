using System.Windows.Media;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Wpf.Common;

namespace SupermarketPos.Wpf.ViewModels;

public sealed class CategoryTileViewModel
{
	public Category Category { get; }

	public Brush Color { get; }

	public string Name => Category.Name;

	public CategoryTileViewModel(Category category, int index)
	{
		Category = category;
		Color = CategoryColorConverter.Brush(index);
	}
}
