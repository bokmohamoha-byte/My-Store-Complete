using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Application.Dtos;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Wpf.Common;
using SupermarketPos.Wpf.Localization;

namespace SupermarketPos.Wpf.ViewModels;

public sealed class DashboardViewModel : ObservableObject
{
	private readonly IProductRepository _products;

	private readonly ICategoryRepository _categories;

	private readonly ISettingsRepository _settings;

	private readonly IReportService _reports;

	private readonly IAuthService _auth;

	[ObservableProperty]
	private string _greeting = string.Empty;

	[ObservableProperty]
	private string _dateText = string.Empty;

	[ObservableProperty]
	private string _revenueText = "0,00 DZD";

	[ObservableProperty]
	private string _saleCountText = "0";

	[ObservableProperty]
	private string _cashSalesText = "0,00 DZD";

	[ObservableProperty]
	private string _productsText = "0";

	[ObservableProperty]
	private string _categoriesText = "0";

	[ObservableProperty]
	private string _lowStockText = "0";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Greeting
	{
		get
		{
			return _greeting;
		}
		[MemberNotNull("_greeting")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_greeting, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Greeting);
				_greeting = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Greeting);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string DateText
	{
		get
		{
			return _dateText;
		}
		[MemberNotNull("_dateText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_dateText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DateText);
				_dateText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DateText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string RevenueText
	{
		get
		{
			return _revenueText;
		}
		[MemberNotNull("_revenueText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_revenueText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RevenueText);
				_revenueText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RevenueText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SaleCountText
	{
		get
		{
			return _saleCountText;
		}
		[MemberNotNull("_saleCountText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_saleCountText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SaleCountText);
				_saleCountText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SaleCountText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CashSalesText
	{
		get
		{
			return _cashSalesText;
		}
		[MemberNotNull("_cashSalesText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_cashSalesText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CashSalesText);
				_cashSalesText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CashSalesText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ProductsText
	{
		get
		{
			return _productsText;
		}
		[MemberNotNull("_productsText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_productsText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProductsText);
				_productsText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProductsText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CategoriesText
	{
		get
		{
			return _categoriesText;
		}
		[MemberNotNull("_categoriesText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_categoriesText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CategoriesText);
				_categoriesText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CategoriesText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LowStockText
	{
		get
		{
			return _lowStockText;
		}
		[MemberNotNull("_lowStockText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_lowStockText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LowStockText);
				_lowStockText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LowStockText);
			}
		}
	}

	public DashboardViewModel(IProductRepository products, ICategoryRepository categories, ISettingsRepository settings, IReportService reports, IAuthService auth)
	{
		_products = products;
		_categories = categories;
		_settings = settings;
		_reports = reports;
		_auth = auth;
	}

	public async Task RefreshAsync()
	{
		DateTime now = DateTime.Now;
		int hour = now.Hour;
		string text = ((hour < 12) ? LocalizationManager.Instance["Dashboard_GoodMorning"] : ((hour < 18) ? LocalizationManager.Instance["Dashboard_GoodDay"] : LocalizationManager.Instance["Dashboard_GoodEvening"]));
		string text2 = _auth.CurrentUser?.DisplayName ?? "";
		Greeting = text + ", " + text2;
		DateText = now.ToString("dd MMMM yyyy");
		AppSettings settings = await _settings.GetAsync();
		IReadOnlyList<Product> allProducts = await _products.GetAllAsync();
		IReadOnlyList<Product> lowStock = await _products.GetLowStockAsync(settings.LowStockThreshold);
		IReadOnlyList<Category> cats = await _categories.GetAllAsync();
		SalesReport salesReport = await _reports.GetXReportAsync(now);
		ProductsText = allProducts.Count.ToString();
		CategoriesText = cats.Count.ToString();
		LowStockText = lowStock.Count.ToString();
		RevenueText = MoneyText.Format(salesReport.GrossTotal);
		SaleCountText = salesReport.SaleCount.ToString();
		CashSalesText = MoneyText.Format(salesReport.PaymentSplit.CashTotal);
	}
}
