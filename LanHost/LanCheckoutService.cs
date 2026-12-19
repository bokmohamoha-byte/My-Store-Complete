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
	private readonly IProductRepository _products;
	private readonly IReceiptNumberGenerator _receiptNumbers;
	private readonly IReceiptService _receipts;
	private readonly Func<CancellationToken, Task> _afterStockDeducted;

	public LanCheckoutService(
		PosDbContext db,
		IProductRepository products,
		IReceiptNumberGenerator receiptNumbers,
		IReceiptService receipts,
		Func<CancellationToken, Task> afterStockDeducted = null)
	{
		_db = db;
		_products = products;
		_receiptNumbers = receiptNumbers;
		_receipts = receipts;
		_afterStockDeducted = afterStockDeducted ?? (_ => Task.CompletedTask);
	}

	public async Task<LanSaleResponse> CheckoutAsync(LanSaleRequest request, CancellationToken ct)
	{
		ValidateRequest(request);
		await CheckoutGate.WaitAsync(ct);
		try
		{
			await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
			Sale sale = await _db.Sales
				.Include(existing => existing.Lines)
				.SingleOrDefaultAsync(existing => existing.ClientSaleId == request.ClientSaleId, ct);

			if (sale is null)
			{
				sale = await CreateSaleAsync(request, ct);
				await _db.SaveChangesAsync(ct);
				await transaction.CommitAsync(ct);
			}
			else
			{
				await transaction.RollbackAsync(ct);
			}

			string? receiptPdf = request.IncludeReceipt
				? Convert.ToBase64String(await _receipts.RenderPdfAsync(sale, ct))
				: null;
			return ToResponse(sale, receiptPdf);
		}
		catch (InsufficientStockException exception)
		{
			throw new LanCheckoutException(StatusCodes.Status409Conflict, exception.Message);
		}
		finally
		{
			CheckoutGate.Release();
		}
	}

	private async Task<Sale> CreateSaleAsync(LanSaleRequest request, CancellationToken ct)
	{
		Cart cart = new();
		HashSet<string> barcodes = new(StringComparer.Ordinal);

		foreach (LanSaleLineRequest requestedLine in request.Lines)
		{
			if (!barcodes.Add(requestedLine.Barcode))
			{
				throw new LanCheckoutException(StatusCodes.Status400BadRequest, "A product may appear only once in a sale.");
			}

			Product? product = await _db.Products
				.AsNoTracking()
				.Include(candidate => candidate.Category)
				.SingleOrDefaultAsync(candidate => candidate.Barcode == requestedLine.Barcode, ct);
			if (product is null)
			{
				throw new LanCheckoutException(StatusCodes.Status409Conflict, "A product in this sale no longer exists.");
			}

			CartLine line;
			try
			{
				line = cart.AddOrIncrement(product, requestedLine.Quantity);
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
			CashPayment payment = new(summary.GrossTotal, request.Tendered);

			foreach (CartLine line in cart.Lines)
			{
				if (!await _products.TryDeductStockAsync(line.Product.Id, line.Quantity, ct))
				{
					throw new InsufficientStockException(line.Product.Name, 0m, line.Quantity);
				}
			}
			await _afterStockDeducted(ct);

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

			Sale sale = new(
				await _receiptNumbers.NextAsync(DateTime.Now, ct),
				0,
				request.CashierName.Trim(),
				lines,
				summary.GrossTotal,
				summary.NetTotal,
				summary.VatTotal,
				payment,
				DateTime.Now,
				request.ClientSaleId);
			await _db.Sales.AddAsync(sale, ct);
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

		if (request.Lines.Any(line => line is null || string.IsNullOrWhiteSpace(line.Barcode) || line.Barcode.Length > 64 || line.Quantity <= 0m))
		{
			throw new LanCheckoutException(StatusCodes.Status400BadRequest, "Every sale line needs a valid barcode and positive quantity.");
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

	private static LanSaleResponse ToResponse(Sale sale, string? receiptPdfBase64)
	{
		return new LanSaleResponse(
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
}

public sealed class LanCheckoutException : Exception
{
	public int StatusCode { get; }

	public LanCheckoutException(int statusCode, string message) : base(message)
	{
		StatusCode = statusCode;
	}
}
