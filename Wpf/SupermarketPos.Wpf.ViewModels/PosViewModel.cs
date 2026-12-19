using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Domain.Pricing;
using SupermarketPos.Wpf.Common;
using SupermarketPos.Wpf.Localization;

namespace SupermarketPos.Wpf.ViewModels;

public sealed class PosViewModel : ObservableObject
{
	private readonly IProductRepository _products;

	private readonly ICategoryRepository _categoryRepo;

	private readonly IBarcodeService _barcode;

	private readonly ISaleService _sales;

	private readonly IReceiptService _receipts;

	private readonly IAuthService _auth;

	private readonly ILanPosClient? _lanClient;

	private List<Product> _lanProducts = new List<Product>();

	private Guid? _pendingClientSaleId;

	private string? _pendingLanRequestJson;

	private readonly Cart _cart = new Cart();

	[ObservableProperty]
	private int _selectedCategoryId;

	[ObservableProperty]
	private string _searchText = string.Empty;

	[ObservableProperty]
	private bool _showResults;

	[ObservableProperty]
	private string? _status;

	[ObservableProperty]
	private string _grossTotalText = "0,00 DZD";

	[ObservableProperty]
	private string _itemCountText = "0";

	[ObservableProperty]
	private string _cartDiscountPercent = string.Empty;

	[ObservableProperty]
	private string _cartDiscountAmount = string.Empty;

	[ObservableProperty]
	private string? _cartDiscountText;

	[ObservableProperty]
	private bool _isPaymentOpen;

	[ObservableProperty]
	private string _tendered = string.Empty;

	[ObservableProperty]
	private string _changeText = "0,00 DZD";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand<CategoryTileViewModel?>? selectCategoryCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? submitSearchCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<Product?>? addFromResultsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand<CartLineViewModel?>? removeLineCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? applyCartDiscountCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? clearCartDiscountCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? openCashCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? cancelPaymentCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? openDrawerCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? completePaymentCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? completePaymentAndPrintCommand;

	public ObservableCollection<CartLineViewModel> Lines { get; } = new ObservableCollection<CartLineViewModel>();

	public ObservableCollection<Product> SearchResults { get; } = new ObservableCollection<Product>();

	public ObservableCollection<CategoryTileViewModel> Categories { get; } = new ObservableCollection<CategoryTileViewModel>();

	private decimal CurrentGross => PricingService.GrossTotal(_cart);

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int SelectedCategoryId
	{
		get
		{
			return _selectedCategoryId;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_selectedCategoryId, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedCategoryId);
				_selectedCategoryId = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedCategoryId);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SearchText
	{
		get
		{
			return _searchText;
		}
		[MemberNotNull("_searchText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_searchText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SearchText);
				_searchText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SearchText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowResults
	{
		get
		{
			return _showResults;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showResults, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowResults);
				_showResults = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowResults);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? Status
	{
		get
		{
			return _status;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_status, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Status);
				_status = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Status);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GrossTotalText
	{
		get
		{
			return _grossTotalText;
		}
		[MemberNotNull("_grossTotalText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_grossTotalText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GrossTotalText);
				_grossTotalText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GrossTotalText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ItemCountText
	{
		get
		{
			return _itemCountText;
		}
		[MemberNotNull("_itemCountText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_itemCountText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ItemCountText);
				_itemCountText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ItemCountText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CartDiscountPercent
	{
		get
		{
			return _cartDiscountPercent;
		}
		[MemberNotNull("_cartDiscountPercent")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_cartDiscountPercent, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CartDiscountPercent);
				_cartDiscountPercent = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CartDiscountPercent);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CartDiscountAmount
	{
		get
		{
			return _cartDiscountAmount;
		}
		[MemberNotNull("_cartDiscountAmount")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_cartDiscountAmount, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CartDiscountAmount);
				_cartDiscountAmount = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CartDiscountAmount);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? CartDiscountText
	{
		get
		{
			return _cartDiscountText;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_cartDiscountText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CartDiscountText);
				_cartDiscountText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CartDiscountText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsPaymentOpen
	{
		get
		{
			return _isPaymentOpen;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isPaymentOpen, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsPaymentOpen);
				_isPaymentOpen = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsPaymentOpen);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Tendered
	{
		get
		{
			return _tendered;
		}
		[MemberNotNull("_tendered")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_tendered, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Tendered);
				_tendered = value;
				OnTenderedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Tendered);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ChangeText
	{
		get
		{
			return _changeText;
		}
		[MemberNotNull("_changeText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_changeText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ChangeText);
				_changeText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ChangeText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<CategoryTileViewModel?> SelectCategoryCommand => selectCategoryCommand ?? (selectCategoryCommand = new AsyncRelayCommand<CategoryTileViewModel>(SelectCategory));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand SubmitSearchCommand => submitSearchCommand ?? (submitSearchCommand = new AsyncRelayCommand(SubmitSearchAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<Product?> AddFromResultsCommand => addFromResultsCommand ?? (addFromResultsCommand = new RelayCommand<Product>(AddFromResults));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand<CartLineViewModel?> RemoveLineCommand => removeLineCommand ?? (removeLineCommand = new RelayCommand<CartLineViewModel>(RemoveLine));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ApplyCartDiscountCommand => applyCartDiscountCommand ?? (applyCartDiscountCommand = new RelayCommand(ApplyCartDiscount));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ClearCartDiscountCommand => clearCartDiscountCommand ?? (clearCartDiscountCommand = new RelayCommand(ClearCartDiscount));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OpenCashCommand => openCashCommand ?? (openCashCommand = new RelayCommand(OpenCash));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CancelPaymentCommand => cancelPaymentCommand ?? (cancelPaymentCommand = new RelayCommand(CancelPayment));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand OpenDrawerCommand => openDrawerCommand ?? (openDrawerCommand = new RelayCommand(OpenDrawer));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CompletePaymentCommand => completePaymentCommand ?? (completePaymentCommand = new AsyncRelayCommand(CompletePaymentAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CompletePaymentAndPrintCommand => completePaymentAndPrintCommand ?? (completePaymentAndPrintCommand = new AsyncRelayCommand(CompletePaymentAndPrintAsync));

	public PosViewModel(IProductRepository products, ICategoryRepository categoryRepo, IBarcodeService barcode, ISaleService sales, IReceiptService receipts, IAuthService auth, ILanPosClient? lanClient = null)
	{
		_products = products;
		_categoryRepo = categoryRepo;
		_barcode = barcode;
		_sales = sales;
		_receipts = receipts;
		_auth = auth;
		_lanClient = lanClient;
		Recalculate();
	}

	public async Task InitializeAsync()
	{
		if (Categories.Count > 0)
		{
			return;
		}
		IReadOnlyList<Category> obj;
		if (_lanClient != null)
		{
			LanCatalogDto catalog = await _lanClient.GetCatalogAsync();
			_lanProducts = catalog.Products.Select(product => Product.CreateCatalogSnapshot(
				product.Id,
				product.Barcode,
				product.Name,
				product.UnitPrice,
				product.VatRate,
				product.Unit,
				product.StockQuantity,
				product.CategoryId,
				product.CategoryName)).ToList();
			obj = catalog.Categories.Select(category => Category.CreateCatalogSnapshot(category.Id, category.Name)).ToArray();
		}
		else
		{
			obj = await _categoryRepo.GetAllAsync();
		}
		Categories.Clear();
		int num = 0;
		foreach (Category item in obj)
		{
			Categories.Add(new CategoryTileViewModel(item, num++));
		}
	}

	[RelayCommand]
	private async Task SelectCategory(CategoryTileViewModel? tile)
	{
		if (tile == null)
		{
			return;
		}
		SelectedCategoryId = tile.Category.Id;
		IReadOnlyList<Product> obj = _lanClient != null
			? _lanProducts.Where(product => product.CategoryId == tile.Category.Id).ToArray()
			: await _products.GetByCategoryAsync(tile.Category.Id);
		SearchResults.Clear();
		foreach (Product item in obj)
		{
			SearchResults.Add(item);
		}
		ShowResults = SearchResults.Count > 0;
		Status = ((SearchResults.Count == 0) ? LocalizationManager.Instance["Pos_NotFound"] : null);
	}

	[RelayCommand]
	private async Task SubmitSearchAsync()
	{
		string input = _barcode.Normalize(SearchText);
		if (string.IsNullOrWhiteSpace(input))
		{
			return;
		}
		WeightBarcode weighed = _barcode.ParseWeight(input);
		if ((object)weighed != null)
		{
			Product product = _lanClient != null
				? _lanProducts.FirstOrDefault(candidate => candidate.Barcode.Length == 13 && candidate.Barcode[0] == '2' && candidate.Barcode.Substring(2, 5) == weighed.Plu)
				: await _products.GetByPluAsync(weighed.Plu);
			if (product != null)
			{
				AddProduct(product, weighed.WeightKg);
				SearchText = string.Empty;
				ShowResults = false;
				return;
			}
		}
		Product product2 = _lanClient != null
			? _lanProducts.FirstOrDefault(candidate => candidate.Barcode == input)
			: await _products.GetByBarcodeAsync(input);
		if (product2 != null)
		{
			AddProduct(product2);
			SearchText = string.Empty;
			ShowResults = false;
			return;
		}
		IReadOnlyList<Product> obj = _lanClient != null
			? _lanProducts.Where(product => product.Name.Contains(input, StringComparison.OrdinalIgnoreCase) || product.Barcode.StartsWith(input, StringComparison.Ordinal)).ToArray()
			: await _products.SearchByNameAsync(input);
		SearchResults.Clear();
		foreach (Product item in obj)
		{
			SearchResults.Add(item);
		}
		if (SearchResults.Count == 1)
		{
			AddProduct(SearchResults[0]);
			SearchText = string.Empty;
			ShowResults = false;
		}
		else
		{
			ShowResults = SearchResults.Count > 0;
			Status = ((SearchResults.Count == 0) ? LocalizationManager.Instance["Pos_NotFound"] : null);
		}
	}

	[RelayCommand]
	private void AddFromResults(Product? product)
	{
		if (product != null)
		{
			AddProduct(product);
			SearchText = string.Empty;
			ShowResults = false;
			SearchResults.Clear();
		}
	}

	private void AddProduct(Product product, decimal? quantity = null)
	{
		decimal quantity2 = quantity ?? ((product.Unit == Unit.Kilogram) ? 1.000m : 1m);
		CartLineViewModel cartLineViewModel = Lines.FirstOrDefault((CartLineViewModel l) => l.Line.Product.Id == product.Id);
		_cart.AddOrIncrement(product, quantity2);
		if (cartLineViewModel == null)
		{
			Lines.Add(new CartLineViewModel(_cart.Lines.Last(), Recalculate));
		}
		else
		{
			cartLineViewModel.Refresh();
		}
		Status = null;
		Recalculate();
	}

	[RelayCommand]
	private void RemoveLine(CartLineViewModel? line)
	{
		if (line != null)
		{
			_cart.Remove(line.Line);
			Lines.Remove(line);
			Recalculate();
		}
	}

	[RelayCommand]
	private void ApplyCartDiscount()
	{
		Discount discount = null;
		decimal value2;
		if (TryParse(CartDiscountPercent, out var value) && value > 0m)
		{
			discount = new PercentageDiscount(value / 100m);
		}
		else if (TryParse(CartDiscountAmount, out value2) && value2 > 0m)
		{
			discount = new FixedAmountDiscount(value2);
		}
		_cart.ApplyCartDiscount(discount);
		CartDiscountText = discount?.Describe();
		Recalculate();
	}

	[RelayCommand]
	private void ClearCartDiscount()
	{
		_cart.ApplyCartDiscount(null);
		CartDiscountPercent = string.Empty;
		CartDiscountAmount = string.Empty;
		CartDiscountText = null;
		Recalculate();
	}

	[RelayCommand]
	private void OpenCash()
	{
		if (!_cart.IsEmpty)
		{
			Tendered = CurrentGross.ToString("0.00", CultureInfo.InvariantCulture);
			UpdateChange();
			IsPaymentOpen = true;
		}
	}

	[RelayCommand]
	private void CancelPayment()
	{
		IsPaymentOpen = false;
	}

	[RelayCommand]
	private void OpenDrawer()
	{
		try
		{
			CashDrawerService.OpenDefaultPrinterDrawer();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, LocalizationManager.Instance["Common_Error"], MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void UpdateChange()
	{
		decimal value;
		decimal num = (TryParse(Tendered, out value) ? (value - CurrentGross) : 0m);
		ChangeText = MoneyText.Format((num < 0m) ? 0m : num);
	}

	[RelayCommand]
	private Task CompletePaymentAsync()
	{
		return CompletePaymentCoreAsync(printReceipt: false);
	}

	[RelayCommand]
	private Task CompletePaymentAndPrintAsync()
	{
		return CompletePaymentCoreAsync(printReceipt: true);
	}

	private async Task CompletePaymentCoreAsync(bool printReceipt)
	{
		if (_cart.IsEmpty || _auth.CurrentUser == null)
		{
			return;
		}
		decimal currentGross = CurrentGross;
		Sale sale;
		byte[]? remoteReceipt = null;
		try
		{
			CashPayment payment = new CashPayment(currentGross, ParseOrThrow(Tendered));
			if (_lanClient == null)
			{
				sale = await _sales.CheckoutAsync(_cart, payment, _auth.CurrentUser);
			}
			else
			{
				_pendingClientSaleId ??= Guid.NewGuid();
				LanSaleRequest request = CreateLanSaleRequest(_pendingClientSaleId.Value, printReceipt);
				string requestJson = JsonSerializer.Serialize(request);
				if (_pendingLanRequestJson is not null && !string.Equals(_pendingLanRequestJson, requestJson, StringComparison.Ordinal))
				{
					throw new DomainException("A previous LAN sale has an uncertain result. Restore its cart and tendered amount before retrying.");
				}
				_pendingLanRequestJson ??= requestJson;
				LanCheckoutResult result = await _lanClient.CheckoutAsync(request);
				sale = ToSale(result.Sale);
				remoteReceipt = result.ReceiptPdf;
				_pendingClientSaleId = null;
				_pendingLanRequestJson = null;
			}
		}
		catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Conflict)
		{
			_pendingClientSaleId = null;
			_pendingLanRequestJson = null;
			MessageBox.Show(ex.Message, LocalizationManager.Instance["Common_Error"], MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, LocalizationManager.Instance["Common_Error"], MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		IsPaymentOpen = false;
		Status = LocalizationManager.Instance.Format("Msg_SaleComplete", sale.ReceiptNo);
		_cart.Clear();
		Lines.Clear();
		ClearCartDiscount();
		Recalculate();
		try
		{
			if (CashDrawerPreferences.Read().OpenAfterCashSale)
			{
				CashDrawerService.OpenDefaultPrinterDrawer();
			}
		}
		catch (Exception ex2)
		{
			MessageBox.Show(ex2.Message, LocalizationManager.Instance["Common_Error"], MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		if (!printReceipt)
		{
			return;
		}
		try
		{
			if (remoteReceipt is null)
			{
				await PrintReceiptAsync(sale);
			}
			else
			{
				await PrintReceiptAsync(sale, remoteReceipt);
			}
		}
		catch (Exception ex3)
		{
			MessageBox.Show(ex3.Message, LocalizationManager.Instance["Common_Error"], MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private async Task PrintReceiptAsync(Sale sale)
	{
		await PrintReceiptAsync(sale, await _receipts.RenderPdfAsync(sale));
	}

	private static async Task PrintReceiptAsync(Sale sale, byte[] pdf)
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SupermarketPos", "Receipts");
		Directory.CreateDirectory(text);
		string path = Path.Combine(text, "Receipt_" + sale.ReceiptNo + ".pdf");
		await File.WriteAllBytesAsync(path, pdf);
		try
		{
			Process.Start(new ProcessStartInfo(path)
			{
				UseShellExecute = true,
				Verb = "print"
			});
		}

		catch
		{
			Process.Start(new ProcessStartInfo(path)
			{
				UseShellExecute = true
			});
		}
	}

	private LanSaleRequest CreateLanSaleRequest(Guid clientSaleId, bool includeReceipt)
	{
		return new LanSaleRequest(
			clientSaleId,
			_auth.CurrentUser?.DisplayName ?? throw new DomainException("Not signed in."),
			ParseOrThrow(Tendered),
			_cart.Lines.Select(line => new LanSaleLineRequest(line.Product.Barcode, line.Quantity, ToLanDiscount(line.LineDiscount))).ToArray(),
			ToLanDiscount(_cart.CartDiscount),
			includeReceipt);
	}

	private static LanDiscountDto? ToLanDiscount(Discount? discount)
	{
		return discount switch
		{
			null => null,
			PercentageDiscount percentage => new LanDiscountDto("percentage", percentage.Rate),
			FixedAmountDiscount fixedAmount => new LanDiscountDto("fixed", fixedAmount.Amount),
			_ => throw new DomainException("Unsupported discount type.")
		};
	}

	private static Sale ToSale(LanSaleResponse response)
	{
		CashPayment payment = new(response.GrossTotal, response.CashTendered ?? response.AmountPaid);
		List<SaleLine> lines = response.Lines.Select(line => new SaleLine(
			line.ProductId,
			line.Barcode,
			line.Name,
			line.UnitPrice,
			line.VatRate,
			line.Quantity,
			line.DiscountDescription,
			line.LineGross)).ToList();
		return new Sale(
			response.ReceiptNo,
			response.CashierId,
			response.CashierName,
			lines,
			response.GrossTotal,
			response.NetTotal,
			response.VatTotal,
			payment,
			response.CreatedAt,
			response.ClientSaleId);
	}

	private void Recalculate()
	{
		SaleSummary saleSummary = PricingService.Summarize(_cart);
		GrossTotalText = MoneyText.Format(saleSummary.GrossTotal);
		ItemCountText = _cart.ItemCount.ToString("0.###", CultureInfo.InvariantCulture);
		OpenCashCommand.NotifyCanExecuteChanged();
		UpdateChange();
	}

	private static bool TryParse(string? s, out decimal value)
	{
		return decimal.TryParse((s ?? string.Empty).Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out value);
	}

	private static decimal ParseOrThrow(string s)
	{
		if (!TryParse(s, out var value))
		{
			throw new DomainException("Invalid amount.");
		}
		return value;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnTenderedChanged(string value)
	{
		UpdateChange();
	}
}
