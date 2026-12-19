using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Wpf.ViewModels;

public sealed class ProductEditViewModel : ObservableObject
{
	[ObservableProperty]
	private string _barcode = string.Empty;

	[ObservableProperty]
	private string _name = string.Empty;

	[ObservableProperty]
	private string _price = string.Empty;

	[ObservableProperty]
	private bool _isKilogram;

	[ObservableProperty]
	private string _stock = string.Empty;

	[ObservableProperty]
	private int _categoryId;

	[ObservableProperty]
	private string? _imagePath;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? browseImageCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? clearImageCommand;

	public int? Id { get; private set; }

	public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

	public bool IsNew => !Id.HasValue;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Barcode
	{
		get
		{
			return _barcode;
		}
		[MemberNotNull("_barcode")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_barcode, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Barcode);
				_barcode = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Barcode);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Name
	{
		get
		{
			return _name;
		}
		[MemberNotNull("_name")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_name, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Name);
				_name = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Name);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Price
	{
		get
		{
			return _price;
		}
		[MemberNotNull("_price")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_price, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Price);
				_price = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Price);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsKilogram
	{
		get
		{
			return _isKilogram;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isKilogram, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsKilogram);
				_isKilogram = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsKilogram);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Stock
	{
		get
		{
			return _stock;
		}
		[MemberNotNull("_stock")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_stock, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Stock);
				_stock = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Stock);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int CategoryId
	{
		get
		{
			return _categoryId;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_categoryId, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CategoryId);
				_categoryId = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CategoryId);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? ImagePath
	{
		get
		{
			return _imagePath;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_imagePath, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ImagePath);
				_imagePath = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ImagePath);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand BrowseImageCommand => browseImageCommand ?? (browseImageCommand = new RelayCommand(BrowseImage));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ClearImageCommand => clearImageCommand ?? (clearImageCommand = new RelayCommand(ClearImage));

	public void LoadNew(int defaultCategoryId)
	{
		Id = null;
		string text = (Stock = string.Empty);
		string text2 = (Price = text);
		string barcode = (Name = text2);
		Barcode = barcode;
		IsKilogram = false;
		CategoryId = defaultCategoryId;
		ImagePath = null;
	}

	public void Load(Product p)
	{
		Id = p.Id;
		Barcode = p.Barcode;
		Name = p.Name;
		Price = p.UnitPrice.ToString("0.00", CultureInfo.InvariantCulture);
		IsKilogram = p.Unit == Unit.Kilogram;
		Stock = p.StockQuantity.ToString("0.###", CultureInfo.InvariantCulture);
		CategoryId = p.CategoryId;
		ImagePath = p.ImagePath;
	}

	[RelayCommand]
	private void BrowseImage()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "Select product image",
			Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files|*.*"
		};
		if (openFileDialog.ShowDialog() == true)
		{
			ImagePath = openFileDialog.FileName;
		}
	}

	[RelayCommand]
	private void ClearImage()
	{
		ImagePath = null;
	}
}
