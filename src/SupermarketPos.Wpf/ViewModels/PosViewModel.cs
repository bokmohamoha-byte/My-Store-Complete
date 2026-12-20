using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Domain.Pricing;
using SupermarketPos.Wpf.Common;
using SupermarketPos.Wpf.Localization;

namespace SupermarketPos.Wpf.ViewModels;

public sealed partial class PosViewModel : ObservableObject
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categoryRepo;
    private readonly IBarcodeService _barcode;
    private readonly ISaleService _sales;
    private readonly IReceiptService _receipts;
    private readonly IAuthService _auth;
    private readonly ILanPosClient? _lanClient;
    private List<Product> _lanProducts = new();
    private Guid? _pendingClientSaleId;
    private string? _pendingLanRequestJson;

    private readonly Cart _cart = new();

    public PosViewModel(IProductRepository products, ICategoryRepository categoryRepo, IBarcodeService barcode,
                        ISaleService sales, IReceiptService receipts, IAuthService auth, ILanPosClient? lanClient = null)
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

    public ObservableCollection<CartLineViewModel> Lines { get; } = new();
    public ObservableCollection<Product> SearchResults { get; } = new();
    public ObservableCollection<CategoryTileViewModel> Categories { get; } = new();
    public ObservableCollection<VatLineViewModel> VatBreakdown { get; } = new();

    [ObservableProperty] private int _selectedCategoryId;

    /// <summary>Loads the colorful category tiles; called when navigating to the POS screen.</summary>
    public async Task InitializeAsync()
    {
        if (Categories.Count > 0) return;
        IReadOnlyList<Category> cats;
        if (_lanClient is not null)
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
            cats = catalog.Categories.Select(category => Category.CreateCatalogSnapshot(category.Id, category.Name)).ToArray();
        }
        else
        {
            cats = await _categoryRepo.GetAllAsync();
        }

        Categories.Clear();
        var i = 0;
        foreach (var c in cats)
            Categories.Add(new CategoryTileViewModel(c, i++));
    }

    [RelayCommand]
    private async Task SelectCategory(CategoryTileViewModel? tile)
    {
        if (tile is null) return;
        SelectedCategoryId = tile.Category.Id;
        IReadOnlyList<Product> items = _lanClient is not null
            ? _lanProducts.Where(product => product.CategoryId == tile.Category.Id).ToArray()
            : await _products.GetByCategoryAsync(tile.Category.Id);
        SearchResults.Clear();
        foreach (var p in items) SearchResults.Add(p);
        ShowResults = SearchResults.Count > 0;
        Status = SearchResults.Count == 0 ? LocalizationManager.Instance["Pos_NotFound"] : null;
    }

    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private bool _showResults;
    [ObservableProperty] private string? _status;

    [ObservableProperty] private string _grossTotalText = "0,00 ₺";
    [ObservableProperty] private string _netTotalText = "0,00 ₺";
    [ObservableProperty] private string _vatTotalText = "0,00 ₺";
    [ObservableProperty] private string _itemCountText = "0";

    // Cart discount inputs
    [ObservableProperty] private string _cartDiscountPercent = string.Empty;
    [ObservableProperty] private string _cartDiscountAmount = string.Empty;
    [ObservableProperty] private string? _cartDiscountText;

    // Payment overlay
    [ObservableProperty] private bool _isPaymentOpen;
    [ObservableProperty] private bool _isCash = true;
    [ObservableProperty] private string _tendered = string.Empty;
    [ObservableProperty] private string _changeText = "0,00 ₺";

    private decimal CurrentGross => PricingService.GrossTotal(_cart);

    // ---------- adding products ----------

    [RelayCommand]
    private async Task SubmitSearchAsync()
    {
        var input = _barcode.Normalize(SearchText);
        if (string.IsNullOrWhiteSpace(input)) return;

        // Variable-measure (weight-embedded) barcode from a scale: add the read weight directly.
        if (_barcode.ParseWeight(input) is { } weighed)
        {
            Product? weighedProduct = _lanClient is not null
                ? _lanProducts.FirstOrDefault(product =>
                    product.Barcode.Length == 13 && product.Barcode[0] == '2' && product.Barcode.Substring(2, 5) == weighed.Plu)
                : await _products.GetByPluAsync(weighed.Plu);
            if (weighedProduct is not null)
            {
                AddProduct(weighedProduct, weighed.WeightKg);
                SearchText = string.Empty;
                ShowResults = false;
                return;
            }
        }

        Product? byBarcode = _lanClient is not null
            ? _lanProducts.FirstOrDefault(product => product.Barcode == input)
            : await _products.GetByBarcodeAsync(input);
        if (byBarcode is not null)
        {
            AddProduct(byBarcode);
            SearchText = string.Empty;
            ShowResults = false;
            return;
        }

        IReadOnlyList<Product> matches = _lanClient is not null
            ? _lanProducts.Where(product =>
                    product.Name.Contains(input, StringComparison.OrdinalIgnoreCase) ||
                    product.Barcode.StartsWith(input, StringComparison.Ordinal))
                .ToArray()
            : await _products.SearchByNameAsync(input);
        SearchResults.Clear();
        foreach (var p in matches) SearchResults.Add(p);

        if (SearchResults.Count == 1)
        {
            AddProduct(SearchResults[0]);
            SearchText = string.Empty;
            ShowResults = false;
        }
        else
        {
            ShowResults = SearchResults.Count > 0;
            Status = SearchResults.Count == 0 ? LocalizationManager.Instance["Pos_NotFound"] : null;
        }
    }

    [RelayCommand]
    private void AddFromResults(Product? product)
    {
        if (product is null) return;
        AddProduct(product);
        SearchText = string.Empty;
        ShowResults = false;
        SearchResults.Clear();
    }

    private void AddProduct(Product product, decimal? quantity = null)
    {
        var qty = quantity ?? (product.Unit == Domain.Common.Unit.Kilogram ? 1.000m : 1m);
        var existing = Lines.FirstOrDefault(l => l.Line.Product.Id == product.Id);
        _cart.AddOrIncrement(product, qty);

        if (existing is null)
            Lines.Add(new CartLineViewModel(_cart.Lines.Last(), Recalculate));
        else
            existing.Refresh();

        Status = null;
        Recalculate();
    }

    [RelayCommand]
    private void RemoveLine(CartLineViewModel? line)
    {
        if (line is null) return;
        _cart.Remove(line.Line);
        Lines.Remove(line);
        Recalculate();
    }

    // ---------- discounts ----------

    [RelayCommand]
    private void ApplyCartDiscount()
    {
        Discount? discount = null;
        if (TryParse(CartDiscountPercent, out var pct) && pct > 0)
            discount = new PercentageDiscount(pct / 100m);
        else if (TryParse(CartDiscountAmount, out var amt) && amt > 0)
            discount = new FixedAmountDiscount(amt);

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

    // ---------- payment ----------

    [RelayCommand]
    private void OpenCash()
    {
        if (_cart.IsEmpty) return;
        IsCash = true;
        Tendered = CurrentGross.ToString("0.00", CultureInfo.InvariantCulture);
        UpdateChange();
        IsPaymentOpen = true;
    }

    [RelayCommand]
    private void OpenCard()
    {
        if (_cart.IsEmpty) return;
        IsCash = false;
        IsPaymentOpen = true;
    }

    [RelayCommand]
    private void CancelPayment() => IsPaymentOpen = false;

    partial void OnTenderedChanged(string value) => UpdateChange();

    private void UpdateChange()
    {
        var change = TryParse(Tendered, out var t) ? t - CurrentGross : 0m;
        ChangeText = MoneyText.Format(change < 0 ? 0m : change);
    }

    [RelayCommand]
    private async Task CompletePaymentAsync()
    {
        if (_cart.IsEmpty || _auth.CurrentUser is null) return;
        var total = CurrentGross;

        try
        {
            Payment payment = IsCash
                ? new CashPayment(total, ParseOrThrow(Tendered))
                : new CardPayment(total);

            Sale sale;
            byte[]? remoteReceipt = null;
            if (_lanClient is null)
            {
                sale = await _sales.CheckoutAsync(_cart, payment, _auth.CurrentUser);
            }
            else
            {
                _pendingClientSaleId ??= Guid.NewGuid();
                LanSaleRequest request = CreateLanSaleRequest(_pendingClientSaleId.Value);
                string requestJson = JsonSerializer.Serialize(request);
                if (_pendingLanRequestJson is not null &&
                    !string.Equals(_pendingLanRequestJson, requestJson, StringComparison.Ordinal))
                {
                    throw new SupermarketPos.Domain.Common.DomainException(
                        "A previous LAN sale has an uncertain result. Restore its cart and tendered amount before retrying.");
                }

                _pendingLanRequestJson ??= requestJson;
                LanCheckoutResult result = await _lanClient.CheckoutAsync(request);
                sale = ToSale(result.Sale);
                remoteReceipt = result.ReceiptPdf;
                _pendingClientSaleId = null;
                _pendingLanRequestJson = null;
            }

            IsPaymentOpen = false;
            Status = LocalizationManager.Instance.Format("Msg_SaleComplete", sale.ReceiptNo);

            await OfferReceiptAsync(sale, remoteReceipt);

            _cart.Clear();
            Lines.Clear();
            ClearCartDiscount();
            Recalculate();
        }
        catch (HttpRequestException ex) when (ex.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Conflict)
        {
            _pendingClientSaleId = null;
            _pendingLanRequestJson = null;
            MessageBox.Show(ex.Message, LocalizationManager.Instance["Common_Error"],
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, LocalizationManager.Instance["Common_Error"],
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async Task OfferReceiptAsync(Sale sale, byte[]? remoteReceipt)
    {
        var dialog = new SaveFileDialog
        {
            Title = LocalizationManager.Instance["Msg_PrintReceipt"],
            FileName = $"Fis_{sale.ReceiptNo}.pdf",
            Filter = "PDF (*.pdf)|*.pdf"
        };
        if (dialog.ShowDialog() == true)
        {
            if (remoteReceipt is null)
            {
                await _receipts.SavePdfAsync(sale, dialog.FileName);
            }
            else
            {
                await File.WriteAllBytesAsync(dialog.FileName, remoteReceipt);
            }

            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dialog.FileName) { UseShellExecute = true }); }
            catch { /* viewer not available */ }
        }
    }

    private LanSaleRequest CreateLanSaleRequest(Guid clientSaleId) =>
        new(
            clientSaleId,
            _auth.CurrentUser?.DisplayName ?? throw new SupermarketPos.Domain.Common.DomainException("Not signed in."),
            IsCash ? ParseOrThrow(Tendered) : CurrentGross,
            IsCash,
            _cart.Lines.Select(line => new LanSaleLineRequest(
                line.Product.Barcode,
                line.Quantity,
                ToLanDiscount(line.LineDiscount))).ToArray(),
            ToLanDiscount(_cart.CartDiscount),
            IncludeReceipt: true);

    private static LanDiscountDto? ToLanDiscount(Discount? discount) =>
        discount switch
        {
            null => null,
            PercentageDiscount percentage => new LanDiscountDto("percentage", percentage.Rate),
            FixedAmountDiscount fixedAmount => new LanDiscountDto("fixed", fixedAmount.Amount),
            _ => throw new SupermarketPos.Domain.Common.DomainException("Unsupported discount type.")
        };

    private static Sale ToSale(LanSaleResponse response)
    {
        Payment payment = response.PaymentMethod == "CASH"
            ? new CashPayment(response.GrossTotal, response.CashTendered ?? response.AmountPaid)
            : new CardPayment(response.GrossTotal);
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

    // ---------- recompute ----------

    private void Recalculate()
    {
        var summary = PricingService.Summarize(_cart);
        GrossTotalText = MoneyText.Format(summary.GrossTotal);
        NetTotalText = MoneyText.Format(summary.NetTotal);
        VatTotalText = MoneyText.Format(summary.VatTotal);
        ItemCountText = _cart.ItemCount.ToString("0.###", CultureInfo.InvariantCulture);

        VatBreakdown.Clear();
        foreach (var g in summary.VatBreakdown)
            VatBreakdown.Add(new VatLineViewModel(g));

        OpenCashCommand.NotifyCanExecuteChanged();
        OpenCardCommand.NotifyCanExecuteChanged();
        UpdateChange();
    }

    private static bool TryParse(string? s, out decimal value) =>
        decimal.TryParse((s ?? string.Empty).Replace(',', '.'), NumberStyles.Any,
            CultureInfo.InvariantCulture, out value);

    private static decimal ParseOrThrow(string s) =>
        TryParse(s, out var v) ? v : throw new SupermarketPos.Domain.Common.DomainException("Invalid amount.");
}

public sealed class VatLineViewModel
{
    public VatLineViewModel(VatGroup g)
    {
        RateText = $"%{g.Rate * 100:0.#}";
        NetText = MoneyText.Format(g.Net);
        VatText = MoneyText.Format(g.Vat);
    }

    public string RateText { get; }
    public string NetText { get; }
    public string VatText { get; }
}

public sealed class CategoryTileViewModel
{
    public Category Category { get; }
    public System.Windows.Media.Brush Color { get; }

    public CategoryTileViewModel(Category category, int index)
    {
        Category = category;
        Color = SupermarketPos.Wpf.Common.CategoryColorConverter.Brush(index);
    }

    public string Name => Category.Name;
}
