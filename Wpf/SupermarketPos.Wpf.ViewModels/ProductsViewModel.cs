using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Wpf.Localization;

namespace SupermarketPos.Wpf.ViewModels;

public sealed class ProductsViewModel : ObservableObject
{
	private readonly IProductRepository _products;

	private readonly ICategoryRepository _categories;

	private readonly ISettingsRepository _settings;

	private readonly IShelfLabelService _labels;

	private readonly IUnitOfWork _uow;

	private decimal _lowStockThreshold = 5m;

	private List<Category> _categoryList = new List<Category>();

	[ObservableProperty]
	private bool _lowStockOnly;

	[ObservableProperty]
	private bool _isEditorOpen;

	[ObservableProperty]
	private string _restockAmount = string.Empty;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? newCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<ProductRowViewModel?>? editCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? cancelEditCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? saveCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? restockCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand<ProductRowViewModel?>? deleteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? printLabelsCommand;

	public ObservableCollection<ProductRowViewModel> Products { get; } = new ObservableCollection<ProductRowViewModel>();

	public ProductEditViewModel Editor { get; } = new ProductEditViewModel();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool LowStockOnly
	{
		get
		{
			return _lowStockOnly;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_lowStockOnly, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LowStockOnly);
				_lowStockOnly = value;
				OnLowStockOnlyChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LowStockOnly);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsEditorOpen
	{
		get
		{
			return _isEditorOpen;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isEditorOpen, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsEditorOpen);
				_isEditorOpen = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsEditorOpen);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RestockAmount
	{
		get
		{
			return _restockAmount;
		}
		[MemberNotNull("_restockAmount")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_restockAmount, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RestockAmount);
				_restockAmount = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RestockAmount);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand NewCommand => newCommand ?? (newCommand = new RelayCommand(New));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<ProductRowViewModel?> EditCommand => editCommand ?? (editCommand = new RelayCommand<ProductRowViewModel>(Edit));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CancelEditCommand => cancelEditCommand ?? (cancelEditCommand = new RelayCommand(CancelEdit));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand SaveCommand => saveCommand ?? (saveCommand = new AsyncRelayCommand(SaveAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RestockCommand => restockCommand ?? (restockCommand = new AsyncRelayCommand(RestockAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<ProductRowViewModel?> DeleteCommand => deleteCommand ?? (deleteCommand = new AsyncRelayCommand<ProductRowViewModel>(DeleteAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand PrintLabelsCommand => printLabelsCommand ?? (printLabelsCommand = new AsyncRelayCommand(PrintLabelsAsync));

	public ProductsViewModel(IProductRepository products, ICategoryRepository categories, ISettingsRepository settings, IShelfLabelService labels, IUnitOfWork uow)
	{
		_products = products;
		_categories = categories;
		_settings = settings;
		_labels = labels;
		_uow = uow;
	}

	public async Task RefreshAsync()
	{
		_lowStockThreshold = (await _settings.GetAsync()).LowStockThreshold;
		_categoryList = (await _categories.GetAllAsync()).ToList();
		Editor.Categories.Clear();
		foreach (Category category in _categoryList)
		{
			Editor.Categories.Add(category);
		}
		IReadOnlyList<Product> readOnlyList = ((!LowStockOnly) ? (await _products.GetAllAsync()) : (await _products.GetLowStockAsync(_lowStockThreshold)));
		Products.Clear();
		foreach (Product item in readOnlyList)
		{
			Products.Add(new ProductRowViewModel(item, _lowStockThreshold));
		}
	}

	[RelayCommand]
	private void New()
	{
		Editor.LoadNew(_categoryList.FirstOrDefault()?.Id ?? 0);
		IsEditorOpen = true;
	}

	[RelayCommand]
	private void Edit(ProductRowViewModel? row)
	{
		if (row != null)
		{
			Editor.Load(row.Product);
			RestockAmount = string.Empty;
			IsEditorOpen = true;
		}
	}

	[RelayCommand]
	private void CancelEdit()
	{
		IsEditorOpen = false;
	}

	[RelayCommand]
	private async Task SaveAsync()
	{
		_ = 3;
		try
		{
			decimal price = ParseDecimal(Editor.Price);
			decimal stock = ParseDecimal(Editor.Stock);
			Unit unit = (Editor.IsKilogram ? Unit.Kilogram : Unit.Piece);
			if (Editor.IsNew)
			{
				Product product = new Product(Editor.Barcode, Editor.Name, price, 0m, unit, stock, Editor.CategoryId);
				product.SetImagePath(Editor.ImagePath);
				await _products.AddAsync(product);
			}
			else
			{
				Product obj = (await _products.GetByIdAsync(Editor.Id.Value)) ?? throw new DomainException("Product not found.");
				obj.SetBarcode(Editor.Barcode);
				obj.SetName(Editor.Name);
				obj.SetPrice(price);
				obj.SetVatRate(0m);
				obj.SetUnit(unit);
				obj.SetStock(stock);
				obj.SetCategory(Editor.CategoryId);
				obj.SetImagePath(Editor.ImagePath);
			}
			await _uow.SaveChangesAsync();
			IsEditorOpen = false;
			await RefreshAsync();
		}
		catch (Exception ex)
		{
			Error(ex.Message);
		}
	}

	[RelayCommand]
	private async Task RestockAsync()
	{
		if (Editor.IsNew || !decimal.TryParse(RestockAmount.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var amount) || amount <= 0m)
		{
			return;
		}
		try
		{
			Product product = (await _products.GetByIdAsync(Editor.Id.Value)) ?? throw new DomainException("Product not found.");
			product.Restock(amount);
			await _uow.SaveChangesAsync();
			Editor.Load(product);
			RestockAmount = string.Empty;
			await RefreshAsync();
		}
		catch (Exception ex)
		{
			Error(ex.Message);
		}
	}

	[RelayCommand]
	private async Task DeleteAsync(ProductRowViewModel? row)
	{
		if (row == null || MessageBox.Show(row.Name + "?", LocalizationManager.Instance["Common_Delete"], MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			Product product = await _products.GetByIdAsync(row.Id);
			if (product != null)
			{
				_products.Remove(product);
				await _uow.SaveChangesAsync();
			}
			await RefreshAsync();
		}
		catch (Exception ex)
		{
			Error(ex.Message);
		}
	}

	[RelayCommand]
	private async Task PrintLabelsAsync()
	{
		if (Products.Count == 0)
		{
			return;
		}
		try
		{
			List<Product> products = Products.Select((ProductRowViewModel r) => r.Product).ToList();
			SaveFileDialog dialog = new SaveFileDialog
			{
				FileName = $"RafEtiketleri_{DateTime.Now:yyyyMMdd}.pdf",
				Filter = "PDF (*.pdf)|*.pdf"
			};
			if (dialog.ShowDialog() == true)
			{
				await _labels.SavePdfAsync(products, dialog.FileName);
				try
				{
					Process.Start(new ProcessStartInfo(dialog.FileName)
					{
						UseShellExecute = true
					});
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			Error(ex.Message);
		}
	}

	private static decimal ParseDecimal(string s)
	{
		if (!decimal.TryParse((s ?? string.Empty).Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			throw new DomainException("Invalid number.");
		}
		return result;
	}

	private static void Error(string msg)
	{
		MessageBox.Show(msg, LocalizationManager.Instance["Common_Error"], MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnLowStockOnlyChanged(bool value)
	{
		RefreshAsync();
	}
}
