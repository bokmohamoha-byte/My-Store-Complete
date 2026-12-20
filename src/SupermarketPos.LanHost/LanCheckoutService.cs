using System.Data;
using Microsoft.EntityFrameworkCore;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Domain.Pricing;
using SupermarketPos.Infrastructure.Persistence;

namespace SupermarketPos.LanHost;

public sealed class LanCheckoutService
{
    private static readonly SemaphoreSlim CheckoutGate = new(1, 1);
    private readonly PosDbContext _db;
    private readonly IReceiptNumberGenerator _receiptNumbers;
    private readonly IReceiptService _receipts;

    public LanCheckoutService(PosDbContext db, IReceiptNumberGenerator receiptNumbers, IReceiptService receipts)
    {
        _db = db;
        _receiptNumbers = receiptNumbers;
        _receipts = receipts;
    }

    public async Task<LanSaleResponse> CheckoutAsync(LanSaleRequest request, CancellationToken cancellationToken)
    {
        ValidateRequest(request);
        await CheckoutGate.WaitAsync(cancellationToken);
        try
        {
            await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            Sale? sale = await _db.Sales
                .Include(existing => existing.Lines)
                .SingleOrDefaultAsync(existing => existing.ClientSaleId == request.ClientSaleId, cancellationToken);

            if (sale is null)
            {
                sale = await CreateSaleAsync(request, cancellationToken);
                await _db.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            else
            {
                await transaction.RollbackAsync(cancellationToken);
            }

            string? receiptPdf = request.IncludeReceipt
                ? Convert.ToBase64String(await _receipts.RenderPdfAsync(sale, cancellationToken))
                : null;
            return ToResponse(sale, receiptPdf);
        }
        catch (InsufficientStockException exception)
        {
            throw new LanCheckoutException(StatusCodes.Status409Conflict, exception.Message);
        }
        catch (DbUpdateException exception) when (exception.InnerException is not null)
        {
            throw new LanCheckoutException(StatusCodes.Status409Conflict, "The sale conflicted with another checkout. Retry with the same sale ID.");
        }
        finally
        {
            CheckoutGate.Release();
        }
    }

    private async Task<Sale> CreateSaleAsync(LanSaleRequest request, CancellationToken cancellationToken)
    {
        var cart = new Cart();
        var barcodes = new HashSet<string>(StringComparer.Ordinal);

        foreach (LanSaleLineRequest requestedLine in request.Lines)
        {
            if (!barcodes.Add(requestedLine.Barcode))
            {
                throw new LanCheckoutException(StatusCodes.Status400BadRequest, "A product may appear only once in a sale.");
            }

            Product? product = await _db.Products
                .Include(candidate => candidate.Category)
                .SingleOrDefaultAsync(candidate => candidate.Barcode == requestedLine.Barcode, cancellationToken);
            if (product is null)
            {
                throw new LanCheckoutException(StatusCodes.Status409Conflict, "A product in this sale no longer exists.");
            }

            try
            {
                CartLine line = cart.AddOrIncrement(product, requestedLine.Quantity);
                line.ApplyDiscount(CreateDiscount(requestedLine.Discount));
            }
            catch (DomainException exception)
            {
                throw new LanCheckoutException(StatusCodes.Status400BadRequest, exception.Message);
            }
        }

        try
        {
            cart.ApplyCartDiscount(CreateDiscount(request.CartDiscount));
            SaleSummary summary = PricingService.Summarize(cart);
            Payment payment = request.IsCash
                ? new CashPayment(summary.GrossTotal, request.Tendered)
                : new CardPayment(summary.GrossTotal);

            foreach (CartLine line in cart.Lines)
            {
                Product trackedProduct = await _db.Products.SingleAsync(
                    candidate => candidate.Id == line.Product.Id,
                    cancellationToken);
                trackedProduct.DecreaseStock(line.Quantity);
            }

            List<SaleLine> lines = summary.LineCharges
                .Select(charge => new SaleLine(
                    charge.Line.Product.Id,
                    charge.Line.Product.Barcode,
                    charge.Line.Product.Name,
                    charge.Line.GrossUnitPrice,
                    charge.Line.VatRate,
                    charge.Line.Quantity,
                    charge.Line.LineDiscount?.Describe(),
                    charge.FinalGross))
                .ToList();

            var sale = new Sale(
                await _receiptNumbers.NextAsync(DateTime.Now, cancellationToken),
                0,
                request.CashierName.Trim(),
                lines,
                summary.GrossTotal,
                summary.NetTotal,
                summary.VatTotal,
                payment,
                DateTime.Now,
                request.ClientSaleId);
            await _db.Sales.AddAsync(sale, cancellationToken);
            return sale;
        }
        catch (InsufficientStockException)
        {
            throw;
        }
        catch (DomainException exception)
        {
            throw new LanCheckoutException(StatusCodes.Status400BadRequest, exception.Message);
        }
    }

    private static void ValidateRequest(LanSaleRequest request)
    {
        if (request is null || request.ClientSaleId == Guid.Empty)
        {
            throw new LanCheckoutException(StatusCodes.Status400BadRequest, "ClientSaleId must be a non-empty GUID.");
        }

        if (string.IsNullOrWhiteSpace(request.CashierName) || request.CashierName.Length > 100)
        {
            throw new LanCheckoutException(StatusCodes.Status400BadRequest, "A cashier name of at most 100 characters is required.");
        }

        if (request.Lines is null || request.Lines.Count is < 1 or > 100)
        {
            throw new LanCheckoutException(StatusCodes.Status400BadRequest, "A sale must contain between 1 and 100 lines.");
        }

        if (request.Lines.Any(line => line is null || string.IsNullOrWhiteSpace(line.Barcode) ||
                                      line.Barcode.Length > 64 || line.Quantity <= 0m))
        {
            throw new LanCheckoutException(StatusCodes.Status400BadRequest, "Every sale line needs a valid barcode and positive quantity.");
        }

        if (request.IsCash && request.Tendered < 0m)
        {
            throw new LanCheckoutException(StatusCodes.Status400BadRequest, "Tendered cash cannot be negative.");
        }
    }

    private static Discount? CreateDiscount(LanDiscountDto? discount)
    {
        if (discount is null)
        {
            return null;
        }

        return discount.Type switch
        {
            "percentage" => new PercentageDiscount(discount.Value),
            "fixed" => new FixedAmountDiscount(discount.Value),
            _ => throw new LanCheckoutException(StatusCodes.Status400BadRequest, "Unknown discount type.")
        };
    }

    private static LanSaleResponse ToResponse(Sale sale, string? receiptPdfBase64) =>
        new(
            sale.ClientSaleId ?? Guid.Empty,
            sale.ReceiptNo,
            sale.CreatedAt,
            sale.CashierId,
            sale.CashierName,
            sale.GrossTotal,
            sale.NetTotal,
            sale.VatTotal,
            sale.PaymentMethod,
            sale.AmountPaid,
            sale.CashTendered,
            sale.ChangeGiven,
            sale.Lines.Select(line => new LanSaleLineDto(
                line.ProductId,
                line.Barcode,
                line.Name,
                line.UnitPrice,
                line.VatRate,
                line.Quantity,
                line.DiscountDescription,
                line.LineGross)).ToArray(),
            receiptPdfBase64);
}

public sealed class LanCheckoutException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
