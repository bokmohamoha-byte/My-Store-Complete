using SupermarketPos.Domain.Common;

namespace SupermarketPos.Application.Abstractions;

public sealed record LanCategoryDto(int Id, string Name);

public sealed record LanProductDto(
    int Id,
    string Barcode,
    string Name,
    decimal UnitPrice,
    decimal VatRate,
    Unit Unit,
    decimal StockQuantity,
    int CategoryId,
    string CategoryName);

public sealed record LanCatalogDto(IReadOnlyList<LanCategoryDto> Categories, IReadOnlyList<LanProductDto> Products);

public sealed record LanDiscountDto(string Type, decimal Value);

public sealed record LanSaleLineRequest(string Barcode, decimal Quantity, LanDiscountDto? Discount);

public sealed record LanSaleRequest(
    Guid ClientSaleId,
    string CashierName,
    decimal Tendered,
    bool IsCash,
    IReadOnlyList<LanSaleLineRequest> Lines,
    LanDiscountDto? CartDiscount,
    bool IncludeReceipt);

public sealed record LanSaleLineDto(
    int ProductId,
    string Barcode,
    string Name,
    decimal UnitPrice,
    decimal VatRate,
    decimal Quantity,
    string? DiscountDescription,
    decimal LineGross);

public sealed record LanSaleResponse(
    Guid ClientSaleId,
    string ReceiptNo,
    DateTime CreatedAt,
    int CashierId,
    string CashierName,
    decimal GrossTotal,
    decimal NetTotal,
    decimal VatTotal,
    string PaymentMethod,
    decimal AmountPaid,
    decimal? CashTendered,
    decimal? ChangeGiven,
    IReadOnlyList<LanSaleLineDto> Lines,
    string? ReceiptPdfBase64);

public sealed record LanCheckoutResult(LanSaleResponse Sale, byte[]? ReceiptPdf);

public interface ILanPosClient
{
    Task<LanCatalogDto> GetCatalogAsync(CancellationToken ct = default);
    Task<LanCheckoutResult> CheckoutAsync(LanSaleRequest request, CancellationToken ct = default);
    Task DownloadSnapshotAsync(string destinationPath, CancellationToken ct = default);
}
