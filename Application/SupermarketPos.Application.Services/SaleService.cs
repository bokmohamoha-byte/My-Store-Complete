using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Domain.Pricing;

namespace SupermarketPos.Application.Services;

public sealed class SaleService : ISaleService
{
	private readonly IProductRepository _products;

	private readonly ISaleRepository _sales;

	private readonly IReceiptNumberGenerator _receiptNumbers;

	private readonly IUnitOfWork _uow;

	private readonly Func<DateTime> _clock;

	public SaleService(IProductRepository products, ISaleRepository sales, IReceiptNumberGenerator receiptNumbers, IUnitOfWork uow, Func<DateTime>? clock = null)
	{
		_products = products;
		_sales = sales;
		_receiptNumbers = receiptNumbers;
		_uow = uow;
		_clock = clock ?? ((Func<DateTime>)(() => DateTime.Now));
	}

	public Task<Sale> CheckoutAsync(Cart cart, Payment payment, User cashier, CancellationToken ct = default(CancellationToken))
	{
		if (cart == null || cart.IsEmpty)
		{
			throw new DomainException("Cannot check out an empty cart.");
		}
		if (payment == null)
		{
			throw new DomainException("A payment is required.");
		}
		if (cashier == null)
		{
			throw new DomainException("A cashier is required.");
		}
		SaleSummary summary = PricingService.Summarize(cart);
		if (payment.Amount != summary.GrossTotal)
		{
			throw new DomainException("Payment amount does not match the sale total.");
		}
		return _uow.ExecuteInTransactionAsync(async delegate(CancellationToken token)
		{
			DateTime now = _clock();
			List<SaleLine> saleLines = new List<SaleLine>();
			foreach (LineCharge charge in summary.LineCharges)
			{
				Product product = (await _products.GetByIdAsync(charge.Line.Product.Id, token)) ?? throw new DomainException("Product '" + charge.Line.Product.Name + "' no longer exists.");
				if (!await _products.TryDeductStockAsync(product.Id, charge.Line.Quantity, token))
				{
					throw new InsufficientStockException(product.Name, product.StockQuantity, charge.Line.Quantity);
				}
				saleLines.Add(new SaleLine(product.Id, product.Barcode, product.Name, charge.Line.GrossUnitPrice, charge.Line.VatRate, charge.Line.Quantity, charge.Line.LineDiscount?.Describe(), charge.FinalGross));
			}
			Sale sale = new Sale(await _receiptNumbers.NextAsync(now, token), cashier.Id, cashier.DisplayName, saleLines, summary.GrossTotal, summary.NetTotal, summary.VatTotal, payment, now);
			await _sales.AddAsync(sale, token);
			await _uow.SaveChangesAsync(token);
			return sale;
		}, ct);
	}
}
