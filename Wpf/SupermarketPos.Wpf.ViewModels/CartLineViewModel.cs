using System;
using CommunityToolkit.Mvvm.ComponentModel;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Pricing;
using SupermarketPos.Wpf.Common;

namespace SupermarketPos.Wpf.ViewModels;

public sealed class CartLineViewModel : ObservableObject
{
	private readonly Action _onChanged;

	public CartLine Line { get; }

	public string Name => Line.Product.Name;

	public string UnitText
	{
		get
		{
			if (Line.Product.Unit != Unit.Kilogram)
			{
				return "ad";
			}
			return "kg";
		}
	}

	public string UnitPriceText => MoneyText.Format(Line.GrossUnitPrice);

	public string LineTotalText => MoneyText.Format(Line.GrossTotal);

	public string? DiscountText => Line.LineDiscount?.Describe();

	public decimal Quantity
	{
		get
		{
			return Line.Quantity;
		}
		set
		{
			try
			{
				if (!(value <= 0m))
				{
					Line.SetQuantity(value);
					OnPropertyChanged("Quantity");
					OnPropertyChanged("LineTotalText");
					_onChanged();
				}
			}
			catch
			{
				OnPropertyChanged("Quantity");
			}
		}
	}

	public CartLineViewModel(CartLine line, Action onChanged)
	{
		Line = line;
		_onChanged = onChanged;
	}

	public void Refresh()
	{
		OnPropertyChanged("Quantity");
		OnPropertyChanged("LineTotalText");
		OnPropertyChanged("DiscountText");
	}
}
