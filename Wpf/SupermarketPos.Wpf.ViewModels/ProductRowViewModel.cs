using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Wpf.Common;
using SupermarketPos.Wpf.Localization;

namespace SupermarketPos.Wpf.ViewModels;

public sealed class ProductRowViewModel
{
	private readonly decimal _lowStockThreshold;

	public Product Product { get; }

	public int Id => Product.Id;

	public string Barcode => Product.Barcode;

	public string Name => Product.Name;

	public string CategoryName => Product.Category?.Name ?? "-";

	public string PriceText => MoneyText.Format(Product.UnitPrice);

	public string UnitText
	{
		get
		{
			if (Product.Unit != Unit.Kilogram)
			{
				return "ad";
			}
			return "kg";
		}
	}

	public string StockText => MoneyText.Qty(Product.StockQuantity, Product.Unit == Unit.Kilogram);

	public bool IsLowStock => Product.StockQuantity <= _lowStockThreshold;

	public string StatusText => LocalizationManager.Instance[IsLowStock ? "Products_LowStock" : "Products_InStock"];

	public ProductRowViewModel(Product product, decimal lowStockThreshold)
	{
		Product = product;
		_lowStockThreshold = lowStockThreshold;
	}
}
